# RestaurantOS database diagnostic collector
# Run from PowerShell. This script does not modify or delete the database.

$ErrorActionPreference = "Continue"
$Root = $PSScriptRoot
$Report = Join-Path $Root "RestaurantOS-Database-Diagnostic.txt"
$LogCandidates = @(
    (Join-Path $Root "bin\Debug\net10.0-windows\database-error.log"),
    (Join-Path $Root "database-error.log")
)

function Add-Section {
    param([string]$Title)
    Add-Content -Path $Report -Value "`r`n============================================================"
    Add-Content -Path $Report -Value $Title
    Add-Content -Path $Report -Value "============================================================"
}

function Add-CommandOutput {
    param([string]$Title, [scriptblock]$Command)
    Add-Section $Title
    try {
        $output = & $Command 2>&1 | Out-String
        if ([string]::IsNullOrWhiteSpace($output)) { $output = "(No output returned.)" }
        Add-Content -Path $Report -Value $output
    }
    catch {
        Add-Content -Path $Report -Value ("ERROR: " + $_.Exception.ToString())
    }
}

Set-Content -Path $Report -Value "RestaurantOS Database Diagnostic Report"
Add-Content -Path $Report -Value ("Generated: " + (Get-Date -Format "yyyy-MM-dd HH:mm:ss"))
Add-Content -Path $Report -Value ("Project folder: " + $Root)

Add-CommandOutput "1. SQL SERVER LOCALDB INSTANCE" {
    if (Get-Command sqllocaldb.exe -ErrorAction SilentlyContinue) {
        sqllocaldb info MSSQLLocalDB
        "`r`n--- All LocalDB instances ---"
        sqllocaldb info
    } else {
        "sqllocaldb.exe was not found. SQL Server LocalDB tools may not be installed or are not on PATH."
    }
}

Add-CommandOutput "2. SQL SERVER CONNECTION TEST" {
    if (Get-Command sqlcmd.exe -ErrorAction SilentlyContinue) {
        sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "SET NOCOUNT ON; SELECT @@VERSION AS sql_server_version; SELECT DB_NAME() AS current_database;" -b
        "sqlcmd exit code: $LASTEXITCODE"
    } else {
        "sqlcmd.exe was not found. The command-line SQL connection test could not be run."
        "If LocalDB is installed, install SQL Server command-line utilities or use the application's connection test."
    }
}

Add-CommandOutput "3. RestaurantDbContext.cs" {
    $file = Join-Path $Root "Data\RestaurantDbContext.cs"
    if (Test-Path $file) { Get-Content $file -Raw } else { "File not found: $file" }
}

Add-CommandOutput "4. App.xaml.cs" {
    $file = Join-Path $Root "App.xaml.cs"
    if (Test-Path $file) { Get-Content $file -Raw } else { "File not found: $file" }
}

Add-Section "5. REPRODUCE ERROR AND COLLECT database-error.log"
Add-Content -Path $Report -Value "The script will try to launch the built RestaurantOS desktop executable."
Add-Content -Path $Report -Value "When the startup error dialog appears, click OK and wait for the application to close."

$exe = Get-ChildItem (Join-Path $Root "bin") -Filter "*.exe" -Recurse -ErrorAction SilentlyContinue |
    Where-Object { $_.Name -like "*RestaurantOS*" -and $_.FullName -notmatch "\\(ref|obj)\\" } |
    Select-Object -First 1

if ($exe) {
    Add-Content -Path $Report -Value ("Executable found: " + $exe.FullName)
    try {
        Write-Host "Launching $($exe.FullName)" -ForegroundColor Cyan
        Write-Host "When the database error dialog appears, click OK. The script will then collect the log." -ForegroundColor Yellow
        $process = Start-Process -FilePath $exe.FullName -WorkingDirectory $exe.DirectoryName -PassThru -Wait
        Add-Content -Path $Report -Value ("Application process exit code: " + $process.ExitCode)
    }
    catch {
        Add-Content -Path $Report -Value ("Could not launch application: " + $_.Exception.ToString())
    }
} else {
    Add-Content -Path $Report -Value "No RestaurantOS*.exe was found under the project's bin folder."
    Add-Content -Path $Report -Value "Build the project and run the application manually, then run this script again."
    Write-Host "No built RestaurantOS executable found. The script will still collect any existing log." -ForegroundColor Yellow
}

$foundLog = $false
foreach ($log in $LogCandidates) {
    if (Test-Path $log) {
        Add-Content -Path $Report -Value ("`r`n--- Log found: " + $log + " ---")
        Add-Content -Path $Report -Value (Get-Content $log -Raw)
        $foundLog = $true
    }
}

if (-not $foundLog) {
    Add-Content -Path $Report -Value "database-error.log was not found in the expected locations."
    Add-Content -Path $Report -Value "Expected location is usually the same folder as RestaurantOS.exe:"
    Add-Content -Path $Report -Value (Join-Path $Root "bin\Debug\net10.0-windows\database-error.log")
}

Add-Section "END OF REPORT"
Add-Content -Path $Report -Value ("Completed: " + (Get-Date -Format "yyyy-MM-dd HH:mm:ss"))

Write-Host ""
Write-Host "Diagnostic collection completed." -ForegroundColor Green
Write-Host "Report: $Report" -ForegroundColor Green
Write-Host "Upload RestaurantOS-Database-Diagnostic.txt here."
Start-Process notepad.exe -ArgumentList "`"$Report`""
