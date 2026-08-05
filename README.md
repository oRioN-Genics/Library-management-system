# Sarasavi Library Management System

A Windows Forms desktop application for registering library users and books, issuing and returning loans, managing reservations, and searching the catalogue.

This `dev` branch contains the .NET Framework/WinForms implementation. The separate .NET 8 WPF implementation remains on `main`.

## Requirements

- Windows 10 or Windows 11
- Visual Studio 2022 with the **.NET desktop development** workload
- .NET Framework 4.8 targeting pack (included with the workload when selected)
- [Microsoft SQL Server 2022 Express LocalDB](https://www.microsoft.com/en-us/download/details.aspx?id=104781)

## Set up a fresh computer

Clone this branch and enter the project directory:

```powershell
git clone --branch dev https://github.com/oRioN-Genics/Library-management-system.git
cd Library-management-system
```

Install the requirements listed above. Then initialize the local database from PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File .\Setup-Database.ps1
```

The setup script starts the `MSSQLLocalDB` instance, recreates the `SarasaviLibrary` database from `schema.sql`, and loads the demonstration data from `seed.sql`.

> Running the setup script again deletes and recreates the local `SarasaviLibrary` database. Any data entered through the application will be lost.

## Run with Visual Studio

1. Open `SarasaviLibrary.csproj` in Visual Studio.
2. Allow Visual Studio to load the .NET Framework 4.8 project.
3. Select **Debug** and **Any CPU**.
4. Press **F5**.

The built application is placed at:

```text
bin\Debug\SarasaviLibrary.exe
```

## Build from a developer command prompt

From a Visual Studio Developer PowerShell or Developer Command Prompt:

```powershell
msbuild SarasaviLibrary.csproj /t:Rebuild /p:Configuration=Debug
.\bin\Debug\SarasaviLibrary.exe
```

## Demonstration logins

```text
Username: admin
Password: admin123
```

or:

```text
Username: nimal
Password: lib456
```

These are demonstration credentials stored by `seed.sql`; do not use them for a production system.

## Troubleshooting

If the application reports that it cannot connect to the database:

1. Confirm SQL Server 2022 Express LocalDB is installed.
2. Run `Setup-Database.ps1` again from the repository root.
3. Confirm `App.config` contains `Data Source=(LocalDB)\MSSQLLocalDB`.
4. Rebuild the project so Visual Studio copies the updated configuration beside the executable.

Do not run an old executable copied without its matching `SarasaviLibrary.exe.config`. Building from the project generates both required files.
