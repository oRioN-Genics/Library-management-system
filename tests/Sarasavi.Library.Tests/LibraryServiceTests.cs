using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Sarasavi.Library.Application;
using Sarasavi.Library.Domain;
using Sarasavi.Library.Infrastructure;

namespace Sarasavi.Library.Tests;

public sealed class LibraryServiceTests : IAsyncLifetime
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    private readonly TestTimeProvider clock = new(new DateTimeOffset(2026, 1, 15, 8, 0, 0, TimeSpan.Zero));
    private LibraryDbContext db = null!;
    private LibraryService service = null!;

    public async Task InitializeAsync()
    {
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<LibraryDbContext>().UseSqlite(connection).Options;
        db = new LibraryDbContext(options);
        await db.Database.EnsureCreatedAsync();
        service = new LibraryService(new TestContextFactory(options), clock);
    }

    public async Task DisposeAsync()
    {
        await db.DisposeAsync();
        await connection.DisposeAsync();
    }

    [Fact] public async Task First_book_in_A_is_A0001() => Assert.Equal("A0001", (await AddBook("A", "One")).Value!.BookNumber);
    [Fact] public async Task Next_book_in_A_is_A0002() { await AddBook("A", "One"); Assert.Equal("A0002", (await AddBook("A", "Two")).Value!.BookNumber); }
    [Fact] public async Task First_book_in_B_is_B0001() => Assert.Equal("B0001", (await AddBook("B", "One")).Value!.BookNumber);
    [Fact] public async Task Classification_sequences_are_independent() { await AddBook("A", "One"); await AddBook("A", "Two"); Assert.Equal("B0001", (await AddBook("B", "Three")).Value!.BookNumber); }
    [Fact] public async Task Accession_numbers_are_generated() { var book = (await AddBook("A", "One", 2)).Value!; Assert.Equal(["A0001-01", "A0001-02"], (await service.GetCopiesAsync(book.Id)).Select(x => x.AccessionNumber)); }
    [Fact] public async Task More_than_ten_copies_is_rejected() => Assert.False((await AddBook("A", "One", 11)).IsSuccess);
    [Fact] public async Task Duplicate_book_number_is_constrained() { db.BookTitles.AddRange(NewTitle("A0001", 1), NewTitle("A0001", 2)); await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync()); }

    [Fact] public async Task Valid_member_registration_succeeds() => Assert.True((await AddMember()).IsSuccess);
    [Fact] public async Task Duplicate_user_number_is_rejected() { await AddMember(); Assert.Equal("duplicate_user_number", (await service.SaveMemberAsync(null, new("U001", "Other", Sex.Female, "NIC2", "Road"))).Errors[0].Code); }
    [Fact] public async Task Duplicate_nic_is_rejected() { await AddMember(); Assert.Equal("duplicate_nic", (await service.SaveMemberAsync(null, new("U002", "Other", Sex.Female, "NIC1", "Road"))).Errors[0].Code); }
    [Fact] public async Task Required_member_values_are_validated() => Assert.Equal("required", (await service.SaveMemberAsync(null, new(" ", "", Sex.Other, "", ""))).Errors[0].Code);
    [Fact] public async Task Inactive_member_cannot_borrow() { var member = (await AddMember()).Value!; await service.SetMemberActiveAsync(member.Id, false); var copy = await AddCopy(); Assert.Equal("inactive", (await service.ConfirmLoansAsync(member.Id, [copy.AccessionNumber])).Errors[0].Code); }
    [Fact] public async Task Inactive_member_cannot_reserve() { var member = (await AddMember()).Value!; var book = (await AddBook()).Value!; await service.SetMemberActiveAsync(member.Id, false); Assert.Equal("inactive", (await service.CreateReservationAsync(member.UserNumber, book.BookNumber)).Errors[0].Code); }

    [Fact] public async Task Available_borrowable_copy_can_be_loaned() { var (member, copy) = await MemberAndCopy(); Assert.True((await service.ConfirmLoansAsync(member.Id, [copy.AccessionNumber])).IsSuccess); }
    [Fact] public async Task Due_date_is_exactly_fourteen_days() { var (member, copy) = await MemberAndCopy(); var result = await service.ConfirmLoansAsync(member.Id, [copy.AccessionNumber]); Assert.Equal(clock.GetUtcNow().UtcDateTime.AddDays(14), result.Value!.DueAtUtc); }
    [Fact] public async Task Reference_copy_is_rejected() { var member = (await AddMember()).Value!; var copy = await AddCopy(LendingType.ReferenceOnly); Assert.Equal("reference_only", (await service.ConfirmLoansAsync(member.Id, [copy.AccessionNumber])).Errors[0].Code); }
    [Fact] public async Task Unavailable_copy_is_rejected() { var (member, copy) = await MemberAndCopy(); var entity = await db.BookCopies.FindAsync(copy.Id); entity!.Status = BookCopyStatus.Maintenance; await db.SaveChangesAsync(); Assert.Equal("unavailable", (await service.ConfirmLoansAsync(member.Id, [copy.AccessionNumber])).Errors[0].Code); }
    [Fact] public async Task Sixth_active_loan_is_rejected() { var member = (await AddMember()).Value!; var book = (await AddBook("A", "Many", 6)).Value!; var copies = await service.GetCopiesAsync(book.Id); Assert.True((await service.ConfirmLoansAsync(member.Id, copies.Take(5).Select(x => x.AccessionNumber).ToList())).IsSuccess); Assert.Equal("loan_limit", (await service.ConfirmLoansAsync(member.Id, [copies[5].AccessionNumber])).Errors[0].Code); }
    [Fact] public async Task Overdue_borrower_is_rejected() { var member = (await AddMember()).Value!; var book = (await AddBook("A", "Many", 2)).Value!; var copies = await service.GetCopiesAsync(book.Id); await service.ConfirmLoansAsync(member.Id, [copies[0].AccessionNumber]); clock.Advance(TimeSpan.FromDays(15)); Assert.Equal("overdue", (await service.ConfirmLoansAsync(member.Id, [copies[1].AccessionNumber])).Errors[0].Code); }
    [Fact] public async Task Duplicate_copy_in_transaction_is_rejected() { var (member, copy) = await MemberAndCopy(); Assert.Equal("duplicate_copy", (await service.ConfirmLoansAsync(member.Id, [copy.AccessionNumber, copy.AccessionNumber])).Errors[0].Code); }
    [Fact] public async Task Multi_copy_loan_is_atomic_on_success() { var member = (await AddMember()).Value!; var book = (await AddBook("A", "Many", 2)).Value!; var copies = await service.GetCopiesAsync(book.Id); Assert.True((await service.ConfirmLoansAsync(member.Id, copies.Select(x => x.AccessionNumber).ToList())).IsSuccess); Assert.Equal(2, await db.Loans.CountAsync()); }
    [Fact] public async Task Multi_copy_loan_has_no_partial_records_on_failure() { var member = (await AddMember()).Value!; var copy = await AddCopy(); Assert.False((await service.ConfirmLoansAsync(member.Id, [copy.AccessionNumber, "MISSING"])).IsSuccess); Assert.Empty(await db.Loans.ToListAsync()); }

    [Fact] public async Task Ordinary_return_closes_loan() { var loan = await CreateLoan(); Assert.True((await service.ReturnAsync(loan.Id, BookCondition.Good, null)).IsSuccess); await db.Entry(loan).ReloadAsync(); Assert.Equal(LoanStatus.Returned, loan.Status); }
    [Fact] public async Task Usable_return_makes_copy_available() { var loan = await CreateLoan(); await service.ReturnAsync(loan.Id, BookCondition.Worn, null); Assert.Equal(BookCopyStatus.Available, (await db.BookCopies.FindAsync(loan.BookCopyId))!.Status); }
    [Theory]
    [InlineData(BookCondition.Damaged, BookCopyStatus.Maintenance)]
    [InlineData(BookCondition.Lost, BookCopyStatus.Lost)]
    public async Task Unusable_return_is_unavailable(BookCondition condition, BookCopyStatus expected) { var loan = await CreateLoan(); await service.ReturnAsync(loan.Id, condition, null); Assert.Equal(expected, (await db.BookCopies.FindAsync(loan.BookCopyId))!.Status); }
    [Fact] public async Task Oldest_reservation_receives_returned_copy() { var loan = await CreateLoan(); var book = await db.BookCopies.Where(x => x.Id == loan.BookCopyId).Select(x => x.BookTitle).SingleAsync(); var first = (await AddMember("U002", "NIC2")).Value!; var second = (await AddMember("U003", "NIC3")).Value!; await service.CreateReservationAsync(first.UserNumber, book.BookNumber); clock.Advance(TimeSpan.FromMinutes(1)); await service.CreateReservationAsync(second.UserNumber, book.BookNumber); await service.ReturnAsync(loan.Id, BookCondition.Good, null); var ready = await service.GetReservationsAsync(ReservationStatus.ReadyForPickup); Assert.Equal(first.UserNumber, ready.Single().UserNumber); Assert.Equal(BookCopyStatus.HeldForReservation, (await db.BookCopies.FindAsync(loan.BookCopyId))!.Status); }

    [Fact] public async Task Valid_reservation_succeeds() { var member = (await AddMember()).Value!; var book = (await AddBook()).Value!; Assert.True((await service.CreateReservationAsync(member.UserNumber, book.BookNumber)).IsSuccess); }
    [Fact] public async Task Duplicate_active_reservation_is_rejected() { var member = (await AddMember()).Value!; var book = (await AddBook()).Value!; await service.CreateReservationAsync(member.UserNumber, book.BookNumber); Assert.Equal("duplicate", (await service.CreateReservationAsync(member.UserNumber, book.BookNumber)).Errors[0].Code); }
    [Fact] public async Task Reservation_queue_is_fifo() { var book = (await AddBook()).Value!; var first = (await AddMember()).Value!; var second = (await AddMember("U002", "NIC2")).Value!; await service.CreateReservationAsync(first.UserNumber, book.BookNumber); clock.Advance(TimeSpan.FromSeconds(1)); await service.CreateReservationAsync(second.UserNumber, book.BookNumber); Assert.Equal([first.UserNumber, second.UserNumber], (await service.GetReservationsAsync(ReservationStatus.Pending)).Select(x => x.UserNumber)); }
    [Fact] public async Task Pending_reservation_can_be_cancelled() { var member = (await AddMember()).Value!; var book = (await AddBook()).Value!; var reservation = (await service.CreateReservationAsync(member.UserNumber, book.BookNumber)).Value!; Assert.True((await service.CancelReservationAsync(reservation.Id)).IsSuccess); }
    [Fact] public async Task Cancelling_held_reservation_reallocates_copy() { var loan = await CreateLoan(); var book = await db.BookCopies.Where(x => x.Id == loan.BookCopyId).Select(x => x.BookTitle).SingleAsync(); var first = (await AddMember("U002", "NIC2")).Value!; var second = (await AddMember("U003", "NIC3")).Value!; var r1 = (await service.CreateReservationAsync(first.UserNumber, book.BookNumber)).Value!; await service.CreateReservationAsync(second.UserNumber, book.BookNumber); await service.ReturnAsync(loan.Id, BookCondition.Good, null); await service.CancelReservationAsync(r1.Id); Assert.Equal(second.UserNumber, (await service.GetReservationsAsync(ReservationStatus.ReadyForPickup)).Single().UserNumber); }
    [Fact] public async Task Fulfilled_reservation_remains_in_history() { var loan = await CreateLoan(); var book = await db.BookCopies.Where(x => x.Id == loan.BookCopyId).Select(x => x.BookTitle).SingleAsync(); var waiting = (await AddMember("U002", "NIC2")).Value!; var reservation = (await service.CreateReservationAsync(waiting.UserNumber, book.BookNumber)).Value!; await service.ReturnAsync(loan.Id, BookCondition.Good, null); await service.FulfillReservationAsync(reservation.Id); Assert.Contains(await service.GetReservationsAsync(), x => x.Id == reservation.Id && x.Status == ReservationStatus.Fulfilled); }

    [Theory]
    [InlineData("A0001")]
    [InlineData("A0001-01")]
    [InlineData("Guide")]
    [InlineData("Writer")]
    public async Task Catalogue_search_finds_book(string term) { await AddBook("A", "Library Guide"); Assert.Single(await service.SearchCatalogueAsync(term)); }
    [Fact] public async Task Catalogue_copy_status_is_accurate() { var (member, copy) = await MemberAndCopy(); await service.ConfirmLoansAsync(member.Id, [copy.AccessionNumber]); var result = (await service.SearchCatalogueAsync(copy.AccessionNumber)).Single(); Assert.Equal(BookCopyStatus.OnLoan, result.Copies.Single().Status); Assert.Equal(member.Name, result.Copies.Single().CurrentBorrower); }

    private Task<Result<BookRow>> AddBook(string classification = "A", string title = "Guide", int copies = 1) => service.RegisterBookAsync(new(classification, title, ["Writer"], "Publisher", null, copies, LendingType.Borrowable));
    private Task<Result<MemberRow>> AddMember(string user = "U001", string nic = "NIC1") => service.SaveMemberAsync(null, new(user, $"Member {user}", Sex.Other, nic, "Main Road"));
    private async Task<CopyRow> AddCopy(LendingType type = LendingType.Borrowable) { var result = await service.RegisterBookAsync(new("A", $"Book {Guid.NewGuid():N}", ["Writer"], "Publisher", null, 1, type)); return (await service.GetCopiesAsync(result.Value!.Id)).Single(); }
    private async Task<(MemberRow Member, CopyRow Copy)> MemberAndCopy() => ((await AddMember()).Value!, await AddCopy());
    private async Task<Loan> CreateLoan() { var (member, copy) = await MemberAndCopy(); await service.ConfirmLoansAsync(member.Id, [copy.AccessionNumber]); return await db.Loans.SingleAsync(); }
    private static BookTitle NewTitle(string number, int sequence) => new() { BookNumber = number, ClassificationCode = "A", SequenceNumber = sequence, Title = $"Title {sequence}", Publisher = "P", CreatedAtUtc = DateTime.UtcNow };

    private sealed class TestContextFactory(DbContextOptions<LibraryDbContext> options) : IDbContextFactory<LibraryDbContext>
    {
        public LibraryDbContext CreateDbContext() => new(options);
        public Task<LibraryDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) => Task.FromResult(CreateDbContext());
    }
    private sealed class TestTimeProvider(DateTimeOffset now) : TimeProvider
    {
        private DateTimeOffset current = now;
        public override DateTimeOffset GetUtcNow() => current;
        public void Advance(TimeSpan duration) => current += duration;
    }
}
