param(
    [switch]$SkipVulnerabilityReport
)

$ErrorActionPreference = "Stop"

$root = Resolve-Path (Join-Path $PSScriptRoot "..")
$clientRoot = Join-Path $root "willapp-client-master"
$clientProject = Join-Path $clientRoot "WillApp.Client"
$serverRoot = Join-Path $root "Will-Server-master"

$env:DOTNET_CLI_HOME = Join-Path $root ".dotnet-home"
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = "1"
$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"

$summary = [ordered]@{}

function Invoke-Logged {
    param(
        [string]$Name,
        [string]$WorkingDirectory,
        [string]$FilePath,
        [string[]]$Arguments
    )

    Write-Host ""
    Write-Host "==> $Name"
    Write-Host "Working directory: $WorkingDirectory"
    Write-Host "Command: $FilePath $($Arguments -join ' ')"

    $previousErrorActionPreference = $ErrorActionPreference
    Push-Location $WorkingDirectory
    $ErrorActionPreference = "Continue"
    try {
        $output = & $FilePath @Arguments 2>&1
        $exitCode = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $previousErrorActionPreference
        Pop-Location
    }
    $output | ForEach-Object { Write-Host $_ }

    $warningCount = ($output | Select-String -Pattern "warning|vulnerab" -CaseSensitive:$false).Count
    $summary[$Name] = "exit=$exitCode; warning-lines=$warningCount"

    if ($exitCode -ne 0) {
        throw "$Name failed with exit code $exitCode"
    }
}

function Get-DotNetSdkVersion {
    param([string]$WorkingDirectory)

    Push-Location $WorkingDirectory
    try {
        $version = (& dotnet --version).Trim()
        if ($LASTEXITCODE -ne 0) {
            throw "dotnet --version failed in $WorkingDirectory"
        }
        return $version
    }
    finally {
        Pop-Location
    }
}

Write-Host "Elevate Wills Gate 1 recovery build"
Write-Host "Repository root: $root"

$clientSdk = Get-DotNetSdkVersion $clientRoot
$serverSdk = Get-DotNetSdkVersion $serverRoot
Write-Host "Client selected .NET SDK: $clientSdk"
Write-Host "Server selected .NET SDK: $serverSdk"

if ($clientSdk -notmatch "^8\.") {
    throw "Client solution selected SDK $clientSdk; expected 8.x"
}

if ($serverSdk -notmatch "^8\.") {
    throw "Server solution selected SDK $serverSdk; expected 8.x"
}

$nodeVersion = (& node --version).Trim()
$npmCommand = if ($IsWindows -or $env:OS -eq "Windows_NT") { "npm.cmd" } else { "npm" }
$npmVersion = (& $npmCommand --version).Trim()
Write-Host "Node version: $nodeVersion"
Write-Host "npm version: $npmVersion"

Invoke-Logged "Restore client" $clientRoot "dotnet" @("restore", ".\WillApp.Client.sln", "--locked-mode")
Invoke-Logged "Restore server" $serverRoot "dotnet" @("restore", ".\WillApp.Server.sln", "--locked-mode")
Invoke-Logged "npm ci frontend" $clientProject $npmCommand @("ci", "--cache", ".\.npm-cache")
Invoke-Logged "Build frontend CSS release" $clientProject $npmCommand @("run", "buildcss:release")
Invoke-Logged "Build client Release" $clientRoot "dotnet" @("build", ".\WillApp.Client.sln", "-c", "Release", "--no-restore")
Invoke-Logged "Build server Release" $serverRoot "dotnet" @("build", ".\WillApp.Server.sln", "-c", "Release", "--no-restore")

$clientTests = Get-ChildItem -Path $clientRoot -Recurse -Filter "*.csproj" | Where-Object { $_.FullName -match "(?i)(test|tests)" }
$serverTests = Get-ChildItem -Path $serverRoot -Recurse -Filter "*.csproj" | Where-Object { $_.FullName -match "(?i)(test|tests)" }
Write-Host ""
Write-Host "Test project discovery:"
Write-Host "Client test projects: $($clientTests.Count)"
Write-Host "Server test projects: $($serverTests.Count)"

Invoke-Logged "Test client solution" $clientRoot "dotnet" @("test", ".\WillApp.Client.sln", "--no-restore")
Invoke-Logged "Test server solution" $serverRoot "dotnet" @("test", ".\WillApp.Server.sln", "--no-restore")

if (-not $SkipVulnerabilityReport) {
    Write-Host ""
    Write-Host "==> Vulnerability reports (non-mutating)"
    Push-Location $clientRoot
    try { dotnet list .\WillApp.Client.sln package --vulnerable --include-transitive }
    finally { Pop-Location }

    Push-Location $serverRoot
    try { dotnet list .\WillApp.Server.sln package --vulnerable --include-transitive }
    finally { Pop-Location }

    Push-Location $clientProject
    try { & $npmCommand audit --audit-level=low }
    catch { Write-Host "npm audit reported vulnerabilities; dependencies were not changed." }
    finally { Pop-Location }
}

Write-Host ""
Write-Host "Gate 1 build summary"
foreach ($item in $summary.GetEnumerator()) {
    Write-Host "- $($item.Key): $($item.Value)"
}
Write-Host "SUCCESS: Gate 1 recovery build completed with .NET SDK 8.x."
