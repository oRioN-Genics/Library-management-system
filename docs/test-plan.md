# Test plan

## Automated scope

`Sarasavi.Library.Tests` creates a fresh in-memory SQLite database for every test. It uses the real EF Core model and constraints, a fake `TimeProvider`, and the production service implementation. Coverage includes classification sequences, copy numbering, member validation, all loan restrictions and atomicity, return conditions, FIFO allocation, reservation cancellation/reassignment/fulfilment, and catalogue filtering/status.

Run:

```powershell
dotnet test Sarasavi.Library.sln --configuration Release
```

## Manual scenarios

1. Launch with no local database and confirm migrations create the file under `%LocalAppData%\SarasaviLibrary`.
2. Register a member; verify whitespace validation, duplicate user number/NIC messages, editing, and deactivation confirmation.
3. Register A and B titles with authors and copies; verify book/accession formats and the ten-copy message.
4. Search the catalogue by exact book/accession number and partial title/author; inspect every copy.
5. Loan several borrowable copies; verify member details, pending removal/cancel, due date, and changed catalogue status.
6. Attempt reference-only, unavailable, sixth, inactive-member, duplicate, and overdue loans.
7. Place two reservations for a loaned title, return the copy as usable, and confirm the first member appears Ready for Pickup.
8. Cancel that ready reservation and confirm reassignment to the next member.
9. Return damaged and lost copies and confirm they do not become available.
10. Fulfil a ready reservation and verify its historical status.
11. Refresh the dashboard after each workflow and compare counts.

## Demonstration checklist

- [ ] Solution restores and builds in Visual Studio.
- [ ] Desktop project starts under the debugger at 1280×720 or larger.
- [ ] All seven navigation buttons display working screens.
- [ ] Validation and success messages are readable and no stack traces reach users.
- [ ] Significant changes request confirmation.
- [ ] Database is outside the repository and migrations are recorded.
- [ ] Release build and all automated tests pass.
- [ ] No database, `bin`, `obj`, `.vs`, or test-results files are tracked.
