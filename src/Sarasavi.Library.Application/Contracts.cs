using Sarasavi.Library.Domain;

namespace Sarasavi.Library.Application;

public sealed record ValidationError(string Code, string Message);
public sealed record Result(bool IsSuccess, IReadOnlyList<ValidationError> Errors, string? Message = null)
{
    public static Result Success(string? message = null) => new(true, [], message);
    public static Result Failure(string code, string message) => new(false, [new(code, message)]);
}
public sealed record Result<T>(bool IsSuccess, T? Value, IReadOnlyList<ValidationError> Errors, string? Message = null)
{
    public static Result<T> Success(T value, string? message = null) => new(true, value, [], message);
    public static Result<T> Failure(string code, string message) => new(false, default, [new(code, message)]);
}

public sealed record MemberInput(string UserNumber, string Name, Sex Sex, string Nic, string Address);
public sealed record MemberRow(int Id, string UserNumber, string Name, Sex Sex, string Nic, string Address, bool IsActive);
public sealed record BookInput(string Classification, string Title, IReadOnlyList<string> Authors, string Publisher, string? Isbn, int CopyCount, LendingType LendingType);
public sealed record BookRow(int Id, string BookNumber, string Title, string Authors, string Publisher, int CopyCount);
public sealed record CopyRow(int Id, string AccessionNumber, string Title, LendingType LendingType, BookCondition Condition, BookCopyStatus Status, string? CurrentBorrower = null, DateTime? DueAtUtc = null, string? ReservationMember = null);
public sealed record MemberLoanStatus(int Id, string UserNumber, string Name, bool IsActive, int ActiveLoanCount, bool HasOverdueLoans);
public sealed record LoanReceipt(DateTime LoanedAtUtc, DateTime DueAtUtc, IReadOnlyList<string> AccessionNumbers);
public sealed record ReturnDetails(int LoanId, string Member, string UserNumber, string Title, string AccessionNumber, DateTime LoanedAtUtc, DateTime DueAtUtc, bool IsOverdue);
public sealed record ReturnReceipt(string Message, string? NotifyUserNumber, string? NotifyMemberName);
public sealed record ReservationRow(int Id, string UserNumber, string MemberName, string BookNumber, string Title, DateTime ReservedAtUtc, ReservationStatus Status, string? AccessionNumber);
public sealed record CatalogueTitle(int Id, string BookNumber, string Title, string Authors, string Publisher, int TotalCopies, int BorrowableCopies, int ReferenceCopies, int AvailableBorrowableCopies, bool CanBorrow, IReadOnlyList<CopyRow> Copies);
public sealed record DashboardStats(int ActiveMembers, int BookTitles, int PhysicalCopies, int AvailableBorrowableCopies, int ActiveLoans, int OverdueLoans, int PendingReservations, int ReadyReservations);

public interface ILibraryService
{
    Task<IReadOnlyList<MemberRow>> SearchMembersAsync(string? search, CancellationToken cancellationToken = default);
    Task<Result<MemberRow>> SaveMemberAsync(int? id, MemberInput input, CancellationToken cancellationToken = default);
    Task<Result> SetMemberActiveAsync(int id, bool active, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BookRow>> SearchBooksAsync(string? search, CancellationToken cancellationToken = default);
    Task<Result<BookRow>> RegisterBookAsync(BookInput input, CancellationToken cancellationToken = default);
    Task<Result> UpdateBookAsync(int id, string title, IReadOnlyList<string> authors, string publisher, string? isbn, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<CopyRow>>> AddCopiesAsync(int bookTitleId, int count, LendingType lendingType, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CopyRow>> GetCopiesAsync(int bookTitleId, CancellationToken cancellationToken = default);
    Task<Result<MemberLoanStatus>> GetMemberLoanStatusAsync(string userNumber, CancellationToken cancellationToken = default);
    Task<Result<CopyRow>> GetLoanCandidateAsync(string accessionNumber, CancellationToken cancellationToken = default);
    Task<Result<LoanReceipt>> ConfirmLoansAsync(int memberId, IReadOnlyList<string> accessionNumbers, CancellationToken cancellationToken = default);
    Task<Result<ReturnDetails>> FindActiveLoanAsync(string accessionNumber, CancellationToken cancellationToken = default);
    Task<Result<ReturnReceipt>> ReturnAsync(int loanId, BookCondition condition, string? notes, CancellationToken cancellationToken = default);
    Task<Result<ReservationRow>> CreateReservationAsync(string userNumber, string bookNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReservationRow>> GetReservationsAsync(ReservationStatus? status = null, int? bookTitleId = null, CancellationToken cancellationToken = default);
    Task<Result> CancelReservationAsync(int id, CancellationToken cancellationToken = default);
    Task<Result> FulfillReservationAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CatalogueTitle>> SearchCatalogueAsync(string? search, CancellationToken cancellationToken = default);
    Task<DashboardStats> GetDashboardAsync(CancellationToken cancellationToken = default);
}
