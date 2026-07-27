namespace Sarasavi.Library.Domain;

public enum Sex { Male, Female, Other }
public enum LendingType { Borrowable, ReferenceOnly }
public enum BookCopyStatus { Available, OnLoan, HeldForReservation, Maintenance, Lost, Inactive }
public enum BookCondition { Good, Worn, Damaged, Lost }
public enum LoanStatus { Active, Returned }
public enum ReservationStatus { Pending, ReadyForPickup, Fulfilled, Cancelled }

public sealed class Member
{
    public int Id { get; set; }
    public string UserNumber { get; set; } = "";
    public string Name { get; set; } = "";
    public Sex Sex { get; set; }
    public string NationalIdentityCardNumber { get; set; } = "";
    public string Address { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public ICollection<Loan> Loans { get; set; } = [];
    public ICollection<Reservation> Reservations { get; set; } = [];
}

public sealed class BookTitle
{
    public int Id { get; set; }
    public string BookNumber { get; set; } = "";
    public string ClassificationCode { get; set; } = "";
    public int SequenceNumber { get; set; }
    public string Title { get; set; } = "";
    public string Publisher { get; set; } = "";
    public string? Isbn { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public ICollection<BookAuthor> BookAuthors { get; set; } = [];
    public ICollection<BookCopy> Copies { get; set; } = [];
    public ICollection<Reservation> Reservations { get; set; } = [];
}

public sealed class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public ICollection<BookAuthor> BookAuthors { get; set; } = [];
}

public sealed class BookAuthor
{
    public int BookTitleId { get; set; }
    public BookTitle BookTitle { get; set; } = null!;
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}

public sealed class BookCopy
{
    public int Id { get; set; }
    public int BookTitleId { get; set; }
    public BookTitle BookTitle { get; set; } = null!;
    public string AccessionNumber { get; set; } = "";
    public int CopyNumber { get; set; }
    public LendingType LendingType { get; set; }
    public BookCopyStatus Status { get; set; } = BookCopyStatus.Available;
    public BookCondition Condition { get; set; } = BookCondition.Good;
    public string? ConditionNotes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public ICollection<Loan> Loans { get; set; } = [];
}

public sealed class Loan
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public int BookCopyId { get; set; }
    public BookCopy BookCopy { get; set; } = null!;
    public DateTime LoanedAtUtc { get; set; }
    public DateTime DueAtUtc { get; set; }
    public DateTime? ReturnedAtUtc { get; set; }
    public LoanStatus Status { get; set; } = LoanStatus.Active;
}

public sealed class Reservation
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public int BookTitleId { get; set; }
    public BookTitle BookTitle { get; set; } = null!;
    public DateTime ReservedAtUtc { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    public DateTime? ReadyAtUtc { get; set; }
    public DateTime? FulfilledAtUtc { get; set; }
    public int? FulfilledCopyId { get; set; }
    public BookCopy? FulfilledCopy { get; set; }
}

public sealed class ClassificationCounter
{
    public string ClassificationCode { get; set; } = "";
    public int LastSequenceNumber { get; set; }
}
