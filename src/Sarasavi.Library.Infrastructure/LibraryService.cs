using Microsoft.EntityFrameworkCore;
using Sarasavi.Library.Application;
using Sarasavi.Library.Domain;

namespace Sarasavi.Library.Infrastructure;

public sealed class LibraryService(IDbContextFactory<LibraryDbContext> contextFactory, TimeProvider timeProvider) : ILibraryService
{
    private DateTime UtcNow => timeProvider.GetUtcNow().UtcDateTime;

    public async Task<IReadOnlyList<MemberRow>> SearchMembersAsync(string? search, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var query = db.Members.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => EF.Functions.Like(x.UserNumber, $"%{term}%") || EF.Functions.Like(x.Name, $"%{term}%") || EF.Functions.Like(x.NationalIdentityCardNumber, $"%{term}%"));
        }
        return await query.OrderBy(x => x.UserNumber).Select(x => new MemberRow(x.Id, x.UserNumber, x.Name, x.Sex, x.NationalIdentityCardNumber, x.Address, x.IsActive)).ToListAsync(cancellationToken);
    }

    public async Task<Result<MemberRow>> SaveMemberAsync(int? id, MemberInput input, CancellationToken cancellationToken = default)
    {
        var userNumber = input.UserNumber.Trim();
        var name = input.Name.Trim();
        var nic = input.Nic.Trim();
        var address = input.Address.Trim();
        if (userNumber.Length == 0 || name.Length == 0 || nic.Length == 0 || address.Length == 0)
            return Result<MemberRow>.Failure("required", "User number, name, NIC and address are required.");
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        if (await db.Members.AnyAsync(x => x.UserNumber == userNumber && x.Id != id, cancellationToken))
            return Result<MemberRow>.Failure("duplicate_user_number", "The user number is already registered.");
        if (await db.Members.AnyAsync(x => x.NationalIdentityCardNumber == nic && x.Id != id, cancellationToken))
            return Result<MemberRow>.Failure("duplicate_nic", "The NIC is already registered.");
        Member member;
        if (id is null)
        {
            member = new Member { CreatedAtUtc = UtcNow, IsActive = true };
            db.Members.Add(member);
        }
        else
        {
            member = await db.Members.FindAsync([id.Value], cancellationToken) ?? throw new InvalidOperationException("Member no longer exists.");
        }
        member.UserNumber = userNumber;
        member.Name = name;
        member.Sex = input.Sex;
        member.NationalIdentityCardNumber = nic;
        member.Address = address;
        await db.SaveChangesAsync(cancellationToken);
        return Result<MemberRow>.Success(new(member.Id, member.UserNumber, member.Name, member.Sex, member.NationalIdentityCardNumber, member.Address, member.IsActive), "Member saved.");
    }

    public async Task<Result> SetMemberActiveAsync(int id, bool active, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var member = await db.Members.FindAsync([id], cancellationToken);
        if (member is null) return Result.Failure("not_found", "Member not found.");
        member.IsActive = active;
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success(active ? "Member activated." : "Member deactivated.");
    }

    public async Task<IReadOnlyList<BookRow>> SearchBooksAsync(string? search, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var query = db.BookTitles.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => EF.Functions.Like(x.BookNumber, $"%{term}%") || EF.Functions.Like(x.Title, $"%{term}%") || x.BookAuthors.Any(a => EF.Functions.Like(a.Author.Name, $"%{term}%")));
        }
        var rows = await query.OrderBy(x => x.BookNumber).Select(x => new
        {
            x.Id,
            x.BookNumber,
            x.Title,
            x.Publisher,
            Authors = x.BookAuthors.OrderBy(a => a.Author.Name).Select(a => a.Author.Name).ToList(),
            CopyCount = x.Copies.Count
        }).ToListAsync(cancellationToken);
        return rows.Select(x => new BookRow(x.Id, x.BookNumber, x.Title, string.Join(", ", x.Authors), x.Publisher, x.CopyCount)).ToList();
    }

    public async Task<Result<BookRow>> RegisterBookAsync(BookInput input, CancellationToken cancellationToken = default)
    {
        var classification = input.Classification.Trim().ToUpperInvariant();
        var title = input.Title.Trim();
        var publisher = input.Publisher.Trim();
        var authors = input.Authors.Select(x => x.Trim()).Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (classification.Length != 1 || classification[0] is < 'A' or > 'Z')
            return Result<BookRow>.Failure("classification", "Classification must be one uppercase letter.");
        if (title.Length == 0 || publisher.Length == 0 || authors.Count == 0)
            return Result<BookRow>.Failure("required", "Title, publisher and at least one author are required.");
        if (input.CopyCount is < 1 or > 10)
            return Result<BookRow>.Failure("copy_limit", "A title must have between 1 and 10 copies.");

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancellationToken);
        var counter = await db.ClassificationCounters.SingleOrDefaultAsync(x => x.ClassificationCode == classification, cancellationToken);
        if (counter is null)
        {
            counter = new ClassificationCounter { ClassificationCode = classification };
            db.ClassificationCounters.Add(counter);
        }
        counter.LastSequenceNumber++;
        var bookNumber = $"{classification}{counter.LastSequenceNumber:0000}";
        var book = new BookTitle
        {
            BookNumber = bookNumber,
            ClassificationCode = classification,
            SequenceNumber = counter.LastSequenceNumber,
            Title = title,
            Publisher = publisher,
            Isbn = NullIfEmpty(input.Isbn),
            CreatedAtUtc = UtcNow
        };
        db.BookTitles.Add(book);
        foreach (var authorName in authors)
        {
            var author = await db.Authors.SingleOrDefaultAsync(x => x.Name == authorName, cancellationToken) ?? new Author { Name = authorName };
            book.BookAuthors.Add(new BookAuthor { Author = author });
        }
        for (var copyNumber = 1; copyNumber <= input.CopyCount; copyNumber++)
            book.Copies.Add(NewCopy(bookNumber, copyNumber, input.LendingType));
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Result<BookRow>.Success(new(book.Id, book.BookNumber, book.Title, string.Join(", ", authors), book.Publisher, book.Copies.Count), "Book title registered.");
    }

    public async Task<Result> UpdateBookAsync(int id, string title, IReadOnlyList<string> authors, string publisher, string? isbn, CancellationToken cancellationToken = default)
    {
        title = title.Trim();
        publisher = publisher.Trim();
        var names = authors.Select(x => x.Trim()).Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (title.Length == 0 || publisher.Length == 0 || names.Count == 0) return Result.Failure("required", "Title, publisher and at least one author are required.");
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var book = await db.BookTitles.Include(x => x.BookAuthors).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (book is null) return Result.Failure("not_found", "Book title not found.");
        book.Title = title; book.Publisher = publisher; book.Isbn = NullIfEmpty(isbn);
        db.BookAuthors.RemoveRange(book.BookAuthors);
        foreach (var name in names)
        {
            var author = await db.Authors.SingleOrDefaultAsync(x => x.Name == name, cancellationToken) ?? new Author { Name = name };
            book.BookAuthors.Add(new BookAuthor { Author = author });
        }
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success("Book details updated.");
    }

    public async Task<Result<IReadOnlyList<CopyRow>>> AddCopiesAsync(int bookTitleId, int count, LendingType lendingType, CancellationToken cancellationToken = default)
    {
        if (count < 1) return Result<IReadOnlyList<CopyRow>>.Failure("copy_count", "Enter at least one copy.");
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancellationToken);
        var book = await db.BookTitles.Include(x => x.Copies).SingleOrDefaultAsync(x => x.Id == bookTitleId, cancellationToken);
        if (book is null) return Result<IReadOnlyList<CopyRow>>.Failure("not_found", "Book title not found.");
        if (book.Copies.Count + count > 10) return Result<IReadOnlyList<CopyRow>>.Failure("copy_limit", "A title cannot have more than 10 copies.");
        var added = new List<BookCopy>();
        var next = book.Copies.Select(x => x.CopyNumber).DefaultIfEmpty().Max() + 1;
        for (var number = next; number < next + count; number++) { var copy = NewCopy(book.BookNumber, number, lendingType); book.Copies.Add(copy); added.Add(copy); }
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Result<IReadOnlyList<CopyRow>>.Success(added.Select(x => ToCopyRow(x, book.Title)).ToList(), "Copies added.");
    }

    public async Task<IReadOnlyList<CopyRow>> GetCopiesAsync(int bookTitleId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.BookCopies.AsNoTracking().Where(x => x.BookTitleId == bookTitleId).OrderBy(x => x.CopyNumber)
            .Select(x => new CopyRow(x.Id, x.AccessionNumber, x.BookTitle.Title, x.LendingType, x.Condition, x.Status, null, null, null)).ToListAsync(cancellationToken);
    }

    public async Task<Result<MemberLoanStatus>> GetMemberLoanStatusAsync(string userNumber, CancellationToken cancellationToken = default)
    {
        var now = UtcNow;
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var member = await db.Members.AsNoTracking().Where(x => x.UserNumber == userNumber.Trim()).Select(x => new MemberLoanStatus(
            x.Id, x.UserNumber, x.Name, x.IsActive, x.Loans.Count(l => l.Status == LoanStatus.Active), x.Loans.Any(l => l.Status == LoanStatus.Active && l.DueAtUtc < now))).SingleOrDefaultAsync(cancellationToken);
        return member is null ? Result<MemberLoanStatus>.Failure("not_found", "Member not found.") : Result<MemberLoanStatus>.Success(member);
    }

    public async Task<Result<CopyRow>> GetLoanCandidateAsync(string accessionNumber, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var copy = await db.BookCopies.AsNoTracking().Where(x => x.AccessionNumber == accessionNumber.Trim()).Select(x =>
            new CopyRow(x.Id, x.AccessionNumber, x.BookTitle.Title, x.LendingType, x.Condition, x.Status, null, null, null)).SingleOrDefaultAsync(cancellationToken);
        if (copy is null) return Result<CopyRow>.Failure("not_found", "Accession number not found.");
        if (copy.LendingType == LendingType.ReferenceOnly) return Result<CopyRow>.Failure("reference_only", "Reference Only copies cannot be borrowed.");
        if (copy.Status != BookCopyStatus.Available) return Result<CopyRow>.Failure("unavailable", "The copy is not available.");
        return Result<CopyRow>.Success(copy);
    }

    public async Task<Result<LoanReceipt>> ConfirmLoansAsync(int memberId, IReadOnlyList<string> accessionNumbers, CancellationToken cancellationToken = default)
    {
        var numbers = accessionNumbers.Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
        if (numbers.Count == 0) return Result<LoanReceipt>.Failure("empty", "Select at least one copy.");
        if (numbers.Distinct(StringComparer.OrdinalIgnoreCase).Count() != numbers.Count) return Result<LoanReceipt>.Failure("duplicate_copy", "The same copy cannot be selected twice.");
        var now = UtcNow;
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancellationToken);
        var member = await db.Members.Include(x => x.Loans.Where(l => l.Status == LoanStatus.Active)).SingleOrDefaultAsync(x => x.Id == memberId, cancellationToken);
        if (member is null) return Result<LoanReceipt>.Failure("not_found", "Member not found.");
        if (!member.IsActive) return Result<LoanReceipt>.Failure("inactive", "Inactive members cannot borrow.");
        if (member.Loans.Any(x => x.DueAtUtc < now)) return Result<LoanReceipt>.Failure("overdue", "Members with overdue loans cannot borrow.");
        if (member.Loans.Count + numbers.Count > 5) return Result<LoanReceipt>.Failure("loan_limit", "A member may have no more than five active loans.");
        var copies = await db.BookCopies.Where(x => numbers.Contains(x.AccessionNumber)).ToListAsync(cancellationToken);
        if (copies.Count != numbers.Count) return Result<LoanReceipt>.Failure("not_found", "One or more accession numbers were not found.");
        if (copies.Any(x => x.LendingType == LendingType.ReferenceOnly)) return Result<LoanReceipt>.Failure("reference_only", "Reference Only copies cannot be borrowed.");
        if (copies.Any(x => x.Status != BookCopyStatus.Available)) return Result<LoanReceipt>.Failure("unavailable", "One or more copies are no longer available.");
        var due = now.AddDays(14);
        foreach (var copy in copies)
        {
            copy.Status = BookCopyStatus.OnLoan;
            db.Loans.Add(new Loan { MemberId = memberId, BookCopyId = copy.Id, LoanedAtUtc = now, DueAtUtc = due, Status = LoanStatus.Active });
        }
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Result<LoanReceipt>.Success(new(now, due, numbers), $"Loan confirmed. Due {due.ToLocalTime():d}.");
    }

    public async Task<Result<ReturnDetails>> FindActiveLoanAsync(string accessionNumber, CancellationToken cancellationToken = default)
    {
        var now = UtcNow;
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var loan = await db.Loans.AsNoTracking().Where(x => x.BookCopy.AccessionNumber == accessionNumber.Trim() && x.Status == LoanStatus.Active)
            .Select(x => new ReturnDetails(x.Id, x.Member.Name, x.Member.UserNumber, x.BookCopy.BookTitle.Title, x.BookCopy.AccessionNumber, x.LoanedAtUtc, x.DueAtUtc, x.DueAtUtc < now)).SingleOrDefaultAsync(cancellationToken);
        return loan is null ? Result<ReturnDetails>.Failure("not_found", "No active loan was found for that accession number.") : Result<ReturnDetails>.Success(loan);
    }

    public async Task<Result<ReturnReceipt>> ReturnAsync(int loanId, BookCondition condition, string? notes, CancellationToken cancellationToken = default)
    {
        var now = UtcNow;
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancellationToken);
        var loan = await db.Loans.Include(x => x.BookCopy).SingleOrDefaultAsync(x => x.Id == loanId && x.Status == LoanStatus.Active, cancellationToken);
        if (loan is null) return Result<ReturnReceipt>.Failure("stale", "The active loan no longer exists.");
        loan.Status = LoanStatus.Returned; loan.ReturnedAtUtc = now;
        loan.BookCopy.Condition = condition; loan.BookCopy.ConditionNotes = NullIfEmpty(notes);
        string? userNumber = null, memberName = null;
        if (condition is BookCondition.Damaged or BookCondition.Lost)
            loan.BookCopy.Status = condition == BookCondition.Lost ? BookCopyStatus.Lost : BookCopyStatus.Maintenance;
        else
        {
            var reservation = await db.Reservations.Include(x => x.Member).Where(x => x.BookTitleId == loan.BookCopy.BookTitleId && x.Status == ReservationStatus.Pending)
                .OrderBy(x => x.ReservedAtUtc).ThenBy(x => x.Id).FirstOrDefaultAsync(cancellationToken);
            if (reservation is null) loan.BookCopy.Status = BookCopyStatus.Available;
            else
            {
                reservation.Status = ReservationStatus.ReadyForPickup; reservation.ReadyAtUtc = now; reservation.FulfilledCopyId = loan.BookCopyId;
                loan.BookCopy.Status = BookCopyStatus.HeldForReservation; userNumber = reservation.Member.UserNumber; memberName = reservation.Member.Name;
            }
        }
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        var message = userNumber is null ? "Return completed." : $"Return completed. Notify {userNumber} — {memberName}; the reservation is ready for pickup.";
        return Result<ReturnReceipt>.Success(new(message, userNumber, memberName), message);
    }

    public async Task<Result<ReservationRow>> CreateReservationAsync(string userNumber, string bookNumber, CancellationToken cancellationToken = default)
    {
        var now = UtcNow;
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var member = await db.Members.SingleOrDefaultAsync(x => x.UserNumber == userNumber.Trim(), cancellationToken);
        if (member is null) return Result<ReservationRow>.Failure("member_not_found", "Member not found.");
        if (!member.IsActive) return Result<ReservationRow>.Failure("inactive", "Inactive members cannot reserve books.");
        var book = await db.BookTitles.SingleOrDefaultAsync(x => x.BookNumber == bookNumber.Trim(), cancellationToken);
        if (book is null) return Result<ReservationRow>.Failure("book_not_found", "Book title not found.");
        if (await db.Reservations.AnyAsync(x => x.MemberId == member.Id && x.BookTitleId == book.Id && (x.Status == ReservationStatus.Pending || x.Status == ReservationStatus.ReadyForPickup), cancellationToken))
            return Result<ReservationRow>.Failure("duplicate", "This member already has an active reservation for the title.");
        var reservation = new Reservation { MemberId = member.Id, BookTitleId = book.Id, ReservedAtUtc = now, Status = ReservationStatus.Pending };
        db.Reservations.Add(reservation);
        await db.SaveChangesAsync(cancellationToken);
        return Result<ReservationRow>.Success(new(reservation.Id, member.UserNumber, member.Name, book.BookNumber, book.Title, now, reservation.Status, null), "Reservation added to the queue.");
    }

    public async Task<IReadOnlyList<ReservationRow>> GetReservationsAsync(ReservationStatus? status = null, int? bookTitleId = null, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var query = db.Reservations.AsNoTracking();
        if (status is not null) query = query.Where(x => x.Status == status);
        if (bookTitleId is not null) query = query.Where(x => x.BookTitleId == bookTitleId);
        return await query.OrderBy(x => x.ReservedAtUtc).Select(x => new ReservationRow(x.Id, x.Member.UserNumber, x.Member.Name, x.BookTitle.BookNumber, x.BookTitle.Title, x.ReservedAtUtc, x.Status, x.FulfilledCopy != null ? x.FulfilledCopy.AccessionNumber : null)).ToListAsync(cancellationToken);
    }

    public async Task<Result> CancelReservationAsync(int id, CancellationToken cancellationToken = default)
    {
        var now = UtcNow;
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, cancellationToken);
        var reservation = await db.Reservations.Include(x => x.FulfilledCopy).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (reservation is null || reservation.Status is ReservationStatus.Cancelled or ReservationStatus.Fulfilled) return Result.Failure("not_active", "Reservation is not active.");
        var heldCopy = reservation.Status == ReservationStatus.ReadyForPickup ? reservation.FulfilledCopy : null;
        reservation.Status = ReservationStatus.Cancelled;
        if (heldCopy is not null)
        {
            reservation.FulfilledCopyId = null;
            var next = await db.Reservations.Include(x => x.Member).Where(x => x.BookTitleId == reservation.BookTitleId && x.Status == ReservationStatus.Pending && x.Id != id).OrderBy(x => x.ReservedAtUtc).ThenBy(x => x.Id).FirstOrDefaultAsync(cancellationToken);
            if (next is null) heldCopy.Status = BookCopyStatus.Available;
            else { next.Status = ReservationStatus.ReadyForPickup; next.ReadyAtUtc = now; next.FulfilledCopyId = heldCopy.Id; heldCopy.Status = BookCopyStatus.HeldForReservation; }
        }
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Result.Success("Reservation cancelled.");
    }

    public async Task<Result> FulfillReservationAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var reservation = await db.Reservations.Include(x => x.FulfilledCopy).SingleOrDefaultAsync(x => x.Id == id && x.Status == ReservationStatus.ReadyForPickup, cancellationToken);
        if (reservation?.FulfilledCopy is null) return Result.Failure("not_ready", "Reservation is not ready for pickup.");
        reservation.Status = ReservationStatus.Fulfilled; reservation.FulfilledAtUtc = UtcNow;
        reservation.FulfilledCopy.Status = BookCopyStatus.Available;
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Result.Success("Reservation marked fulfilled.");
    }

    public async Task<IReadOnlyList<CatalogueTitle>> SearchCatalogueAsync(string? search, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var query = db.BookTitles.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.BookNumber == term || x.Copies.Any(c => c.AccessionNumber == term) || EF.Functions.Like(x.Title, $"%{term}%") || x.BookAuthors.Any(a => EF.Functions.Like(a.Author.Name, $"%{term}%")));
        }
        var books = await query.OrderBy(x => x.BookNumber).Include(x => x.BookAuthors).ThenInclude(x => x.Author).Include(x => x.Copies).ThenInclude(x => x.Loans).ThenInclude(x => x.Member)
            .Include(x => x.Reservations).ThenInclude(x => x.Member).ToListAsync(cancellationToken);
        return books.Select(book =>
        {
            var copies = book.Copies.OrderBy(x => x.CopyNumber).Select(copy =>
            {
                var loan = copy.Loans.SingleOrDefault(x => x.Status == LoanStatus.Active);
                var held = book.Reservations.SingleOrDefault(x => x.Status == ReservationStatus.ReadyForPickup && x.FulfilledCopyId == copy.Id);
                return new CopyRow(copy.Id, copy.AccessionNumber, book.Title, copy.LendingType, copy.Condition, copy.Status, loan?.Member.Name, loan?.DueAtUtc, held?.Member.Name);
            }).ToList();
            var borrowable = copies.Count(x => x.LendingType == LendingType.Borrowable);
            var available = copies.Count(x => x.LendingType == LendingType.Borrowable && x.Status == BookCopyStatus.Available);
            return new CatalogueTitle(book.Id, book.BookNumber, book.Title, string.Join(", ", book.BookAuthors.Select(x => x.Author.Name).Order()), book.Publisher, copies.Count, borrowable, copies.Count - borrowable, available, available > 0, copies);
        }).ToList();
    }

    public async Task<DashboardStats> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var now = UtcNow;
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return new(
            await db.Members.CountAsync(x => x.IsActive, cancellationToken),
            await db.BookTitles.CountAsync(cancellationToken),
            await db.BookCopies.CountAsync(cancellationToken),
            await db.BookCopies.CountAsync(x => x.LendingType == LendingType.Borrowable && x.Status == BookCopyStatus.Available, cancellationToken),
            await db.Loans.CountAsync(x => x.Status == LoanStatus.Active, cancellationToken),
            await db.Loans.CountAsync(x => x.Status == LoanStatus.Active && x.DueAtUtc < now, cancellationToken),
            await db.Reservations.CountAsync(x => x.Status == ReservationStatus.Pending, cancellationToken),
            await db.Reservations.CountAsync(x => x.Status == ReservationStatus.ReadyForPickup, cancellationToken));
    }

    private BookCopy NewCopy(string bookNumber, int number, LendingType lendingType) => new()
    {
        AccessionNumber = $"{bookNumber}-{number:00}",
        CopyNumber = number,
        LendingType = lendingType,
        Status = BookCopyStatus.Available,
        Condition = BookCondition.Good,
        CreatedAtUtc = UtcNow
    };
    private static CopyRow ToCopyRow(BookCopy copy, string title) => new(copy.Id, copy.AccessionNumber, title, copy.LendingType, copy.Condition, copy.Status);
    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
