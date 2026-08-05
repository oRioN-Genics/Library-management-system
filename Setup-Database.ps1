[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'

$localDbExe = Join-Path $env:ProgramFiles 'Microsoft SQL Server\160\Tools\Binn\SqlLocalDB.exe'
if (-not (Test-Path -LiteralPath $localDbExe)) {
    throw 'SQL Server 2022 Express LocalDB is not installed. Install it, then run this script again.'
}

& $localDbExe info MSSQLLocalDB *> $null
if ($LASTEXITCODE -ne 0) {
    & $localDbExe create MSSQLLocalDB
    if ($LASTEXITCODE -ne 0) {
        throw 'Could not create the MSSQLLocalDB instance.'
    }
}

& $localDbExe start MSSQLLocalDB *> $null
if ($LASTEXITCODE -ne 0) {
    throw 'Could not start the MSSQLLocalDB instance.'
}

$connectionString = 'Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30'

foreach ($scriptName in @('schema.sql', 'seed.sql')) {
    $scriptPath = Join-Path $PSScriptRoot $scriptName
    $script = Get-Content -LiteralPath $scriptPath -Raw
    $batches = [regex]::Split($script, '(?im)^\s*GO\s*(?:--.*)?$')
    $connection = [System.Data.SqlClient.SqlConnection]::new($connectionString)
    $connection.Open()

    try {
        foreach ($batch in $batches) {
            if ([string]::IsNullOrWhiteSpace($batch)) {
                continue
            }

            $command = $connection.CreateCommand()
            try {
                $command.CommandTimeout = 60
                $command.CommandText = $batch
                [void]$command.ExecuteNonQuery()
            }
            finally {
                $command.Dispose()
            }
        }
    }
    finally {
        $connection.Dispose()
    }

    Write-Host "Executed $scriptName"
}

Write-Host 'SarasaviLibrary database created and seeded successfully.' -ForegroundColor Green
