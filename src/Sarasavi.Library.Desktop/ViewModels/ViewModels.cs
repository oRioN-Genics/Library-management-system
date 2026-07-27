using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Sarasavi.Library.Application;
using Sarasavi.Library.Domain;

namespace Sarasavi.Library.Desktop.ViewModels;

public abstract partial class PageViewModel : ObservableObject
{
    [ObservableProperty] private string message = "";
    public virtual Task LoadAsync() => Task.CompletedTask;
    protected void Show(Result result) => Message = result.IsSuccess ? result.Message ?? "Completed." : string.Join(Environment.NewLine, result.Errors.Select(x => x.Message));
    protected void Show<T>(Result<T> result) => Message = result.IsSuccess ? result.Message ?? "Completed." : string.Join(Environment.NewLine, result.Errors.Select(x => x.Message));
}

public sealed partial class MainViewModel : ObservableObject
{
    private readonly IServiceProvider services;
    [ObservableProperty] private PageViewModel? currentViewModel;

    public MainViewModel(IServiceProvider services)
    {
        this.services = services;
        Navigate("Dashboard");
    }

    [RelayCommand]
    private void Navigate(string destination)
    {
        CurrentViewModel = destination switch
        {
            "Catalogue" => services.GetRequiredService<CatalogueViewModel>(),
            "Books" => services.GetRequiredService<BooksViewModel>(),
            "Members" => services.GetRequiredService<MembersViewModel>(),
            "Loans" => services.GetRequiredService<LoansViewModel>(),
            "Returns" => services.GetRequiredService<ReturnsViewModel>(),
            "Reservations" => services.GetRequiredService<ReservationsViewModel>(),
            _ => services.GetRequiredService<DashboardViewModel>()
        };
        _ = CurrentViewModel.LoadAsync();
    }
}

public sealed partial class DashboardViewModel(ILibraryService service) : PageViewModel
{
    [ObservableProperty] private DashboardStats stats = new(0, 0, 0, 0, 0, 0, 0, 0);
    public override async Task LoadAsync() => Stats = await service.GetDashboardAsync();
    [RelayCommand] private Task RefreshAsync() => LoadAsync();
}

public sealed partial class MembersViewModel(ILibraryService service) : PageViewModel
{
    public ObservableCollection<MemberRow> Members { get; } = [];
    public IReadOnlyList<Sex> Sexes { get; } = Enum.GetValues<Sex>();
    [ObservableProperty] private string search = "";
    [ObservableProperty] private MemberRow? selectedMember;
    [ObservableProperty] private string userNumber = "";
    [ObservableProperty] private string name = "";
    [ObservableProperty] private Sex selectedSex;
    [ObservableProperty] private string nic = "";
    [ObservableProperty] private string address = "";
    public override Task LoadAsync() => SearchAsync();
    partial void OnSelectedMemberChanged(MemberRow? value)
    {
        if (value is null) return;
        UserNumber = value.UserNumber; Name = value.Name; SelectedSex = value.Sex; Nic = value.Nic; Address = value.Address;
    }
    [RelayCommand]
    private async Task SearchAsync()
    {
        Members.Clear();
        foreach (var row in await service.SearchMembersAsync(Search)) Members.Add(row);
    }
    [RelayCommand] private void NewMember() { SelectedMember = null; UserNumber = Name = Nic = Address = Message = ""; SelectedSex = Sex.Male; }
    [RelayCommand]
    private async Task SaveAsync()
    {
        var result = await service.SaveMemberAsync(SelectedMember?.Id, new(UserNumber, Name, SelectedSex, Nic, Address));
        Show(result); if (result.IsSuccess) { await SearchAsync(); SelectedMember = result.Value; }
    }
    [RelayCommand]
    private async Task ToggleActiveAsync()
    {
        if (SelectedMember is null) return;
        var action = SelectedMember.IsActive ? "deactivate" : "activate";
        if (MessageBox.Show($"Confirm {action} for {SelectedMember.Name}?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        var result = await service.SetMemberActiveAsync(SelectedMember.Id, !SelectedMember.IsActive);
        Show(result); await SearchAsync();
    }
}

public sealed partial class BooksViewModel(ILibraryService service) : PageViewModel
{
    public ObservableCollection<BookRow> Books { get; } = [];
    public ObservableCollection<CopyRow> Copies { get; } = [];
    public IReadOnlyList<LendingType> LendingTypes { get; } = Enum.GetValues<LendingType>();
    [ObservableProperty] private string search = "";
    [ObservableProperty] private BookRow? selectedBook;
    [ObservableProperty] private string classification = "";
    [ObservableProperty] private string title = "";
    [ObservableProperty] private string authors = "";
    [ObservableProperty] private string publisher = "";
    [ObservableProperty] private string isbn = "";
    [ObservableProperty] private int copyCount = 1;
    [ObservableProperty] private LendingType selectedLendingType;
    [ObservableProperty] private int additionalCopies = 1;
    public override Task LoadAsync() => SearchAsync();
    partial void OnSelectedBookChanged(BookRow? value)
    {
        if (value is null) return;
        Title = value.Title; Authors = value.Authors; Publisher = value.Publisher; _ = LoadCopiesAsync();
    }
    [RelayCommand] private async Task SearchAsync() { Books.Clear(); foreach (var row in await service.SearchBooksAsync(Search)) Books.Add(row); }
    [RelayCommand] private void NewBook() { SelectedBook = null; Classification = Title = Authors = Publisher = Isbn = Message = ""; CopyCount = 1; Copies.Clear(); }
    [RelayCommand]
    private async Task SaveAsync()
    {
        var names = Authors.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (SelectedBook is null)
        {
            var result = await service.RegisterBookAsync(new(Classification, Title, names, Publisher, Isbn, CopyCount, SelectedLendingType));
            Show(result); if (result.IsSuccess) { await SearchAsync(); SelectedBook = result.Value; }
        }
        else
        {
            var result = await service.UpdateBookAsync(SelectedBook.Id, Title, names, Publisher, Isbn);
            Show(result); if (result.IsSuccess) await SearchAsync();
        }
    }
    [RelayCommand]
    private async Task AddCopiesAsync()
    {
        if (SelectedBook is null) { Message = "Select a registered title first."; return; }
        var result = await service.AddCopiesAsync(SelectedBook.Id, AdditionalCopies, SelectedLendingType);
        Show(result); if (result.IsSuccess) { await SearchAsync(); await LoadCopiesAsync(); }
    }
    [RelayCommand]
    private async Task LoadCopiesAsync()
    {
        Copies.Clear(); if (SelectedBook is null) return;
        foreach (var row in await service.GetCopiesAsync(SelectedBook.Id)) Copies.Add(row);
    }
}

public sealed partial class LoansViewModel(ILibraryService service) : PageViewModel
{
    public ObservableCollection<CopyRow> SelectedCopies { get; } = [];
    [ObservableProperty] private string userNumber = "";
    [ObservableProperty] private MemberLoanStatus? member;
    [ObservableProperty] private string accessionNumber = "";
    [ObservableProperty] private CopyRow? selectedCopy;
    public DateTime? DueDate => Member is null ? null : DateTime.Now.AddDays(14);
    [RelayCommand]
    private async Task FindMemberAsync()
    {
        var result = await service.GetMemberLoanStatusAsync(UserNumber); Show(result); Member = result.Value; OnPropertyChanged(nameof(DueDate));
    }
    [RelayCommand]
    private async Task AddCopyAsync()
    {
        if (Member is null) { Message = "Find a member first."; return; }
        if (SelectedCopies.Any(x => x.AccessionNumber.Equals(AccessionNumber.Trim(), StringComparison.OrdinalIgnoreCase))) { Message = "The same copy cannot be selected twice."; return; }
        if (Member.ActiveLoanCount + SelectedCopies.Count >= 5) { Message = "The five-copy loan limit would be exceeded."; return; }
        var result = await service.GetLoanCandidateAsync(AccessionNumber); Show(result);
        if (result.IsSuccess && result.Value is not null) { SelectedCopies.Add(result.Value); AccessionNumber = ""; }
    }
    [RelayCommand] private void RemoveCopy() { if (SelectedCopy is not null) SelectedCopies.Remove(SelectedCopy); }
    [RelayCommand] private void Cancel() { SelectedCopies.Clear(); Message = "Pending loan cancelled."; }
    [RelayCommand]
    private async Task ConfirmAsync()
    {
        if (Member is null) { Message = "Find a member first."; return; }
        if (MessageBox.Show("Confirm this loan transaction?", "Confirm loan", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        var result = await service.ConfirmLoansAsync(Member.Id, SelectedCopies.Select(x => x.AccessionNumber).ToList());
        Show(result); if (result.IsSuccess) { SelectedCopies.Clear(); await FindMemberAsync(); }
    }
}

public sealed partial class ReturnsViewModel(ILibraryService service) : PageViewModel
{
    public IReadOnlyList<BookCondition> Conditions { get; } = Enum.GetValues<BookCondition>();
    [ObservableProperty] private string accessionNumber = "";
    [ObservableProperty] private ReturnDetails? details;
    [ObservableProperty] private BookCondition selectedCondition;
    [ObservableProperty] private string conditionNotes = "";
    [RelayCommand] private async Task FindAsync() { var result = await service.FindActiveLoanAsync(AccessionNumber); Show(result); Details = result.Value; }
    [RelayCommand] private void Cancel() { Details = null; AccessionNumber = ConditionNotes = ""; Message = "Return cancelled."; }
    [RelayCommand]
    private async Task ConfirmAsync()
    {
        if (Details is null) { Message = "Find an active loan first."; return; }
        if (MessageBox.Show("Confirm this return?", "Confirm return", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        var result = await service.ReturnAsync(Details.LoanId, SelectedCondition, ConditionNotes); Show(result);
        if (result.IsSuccess) Details = null;
    }
}

public sealed partial class ReservationsViewModel(ILibraryService service) : PageViewModel
{
    public ObservableCollection<ReservationRow> Reservations { get; } = [];
    public IReadOnlyList<ReservationStatus> Statuses { get; } = Enum.GetValues<ReservationStatus>();
    [ObservableProperty] private string userNumber = "";
    [ObservableProperty] private string bookNumber = "";
    [ObservableProperty] private ReservationStatus? filterStatus;
    [ObservableProperty] private ReservationRow? selectedReservation;
    public override Task LoadAsync() => RefreshAsync();
    [RelayCommand]
    private async Task CreateAsync()
    {
        var result = await service.CreateReservationAsync(UserNumber, BookNumber); Show(result);
        if (result.IsSuccess) { UserNumber = BookNumber = ""; await RefreshAsync(); }
    }
    [RelayCommand] private async Task RefreshAsync() { Reservations.Clear(); foreach (var row in await service.GetReservationsAsync(FilterStatus)) Reservations.Add(row); }
    [RelayCommand]
    private async Task CancelAsync()
    {
        if (SelectedReservation is null) return;
        if (MessageBox.Show("Cancel this reservation?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        var result = await service.CancelReservationAsync(SelectedReservation.Id); Show(result); await RefreshAsync();
    }
    [RelayCommand]
    private async Task FulfillAsync()
    {
        if (SelectedReservation is null) return;
        var result = await service.FulfillReservationAsync(SelectedReservation.Id); Show(result); await RefreshAsync();
    }
}

public sealed partial class CatalogueViewModel(ILibraryService service) : PageViewModel
{
    public ObservableCollection<CatalogueTitle> Results { get; } = [];
    public ObservableCollection<CopyRow> Copies { get; } = [];
    [ObservableProperty] private string search = "";
    [ObservableProperty] private CatalogueTitle? selectedTitle;
    public override Task LoadAsync() => SearchAsync();
    partial void OnSelectedTitleChanged(CatalogueTitle? value) { Copies.Clear(); if (value is not null) foreach (var copy in value.Copies) Copies.Add(copy); }
    [RelayCommand]
    private async Task SearchAsync()
    {
        Results.Clear(); Copies.Clear();
        foreach (var row in await service.SearchCatalogueAsync(Search)) Results.Add(row);
        Message = $"{Results.Count} title(s) found.";
    }
}
