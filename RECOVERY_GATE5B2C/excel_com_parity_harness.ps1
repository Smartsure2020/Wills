# Gate 5B2C -- Excel COM parity harness.
#
# Copies the authoritative workbook to a temp path, opens the temp copy via Excel COM (never the
# source file), injects a set of synthetic input scenarios into the visible Calculator sheet,
# forces a recalculation, reads every visible output cell back, and compares it against the
# server engine's output for the identical input (computed offline via
# WillApp.Server.CalculatorParityCli, the same EstateCalculatorEngine.Calculate the API uses).
# The temp copy is closed without saving and deleted in a finally block -- the source workbook is
# never modified.
#
# Tolerance: the trust admin fee path (Calculator!F50, Data!I53) and everything that sums it
# (F63, J5, J6) may differ by up to R0.01 because of the double intermediate inside Excel's PV
# and the engine's ExcelPv.cs boundary. Every other visible output must match exactly.

$ErrorActionPreference = "Stop"

$repoRoot = "C:\Users\renault\Documents\AI\WILLAPP\.claude\worktrees\gate-5b2c-calculator-workbook-parity"
$workbookSource = "C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\management-requirements\Estate Fees Calculator - Presenting Tool.xlsx"
$cliProject = Join-Path $repoRoot "Will-Server-master\WillApp.Server.CalculatorParityCli\WillApp.Server.CalculatorParityCli.csproj"
$cliDll = Join-Path $repoRoot "Will-Server-master\WillApp.Server.CalculatorParityCli\bin\Debug\net8.0\WillApp.Server.CalculatorParityCli.dll"
$resultsPath = Join-Path $repoRoot "RECOVERY_GATE5B2C\_run\parity_results.json"
$logPath = Join-Path $repoRoot "RECOVERY_GATE5B2C\_run\parity_log.txt"

if (-not (Test-Path $workbookSource)) {
    throw "Authoritative workbook not found at $workbookSource -- stop, do not proceed."
}

# Build the CLI once up front so each scenario invocation is just `dotnet <dll>` (fast).
Write-Output "Building parity CLI..."
& dotnet build $cliProject -c Debug 2>&1 | Out-Null
if (-not (Test-Path $cliDll)) {
    throw "Parity CLI build did not produce $cliDll"
}

# ------------------------------------------------------------------
# Default (fully blank) input, matching the workbook's blank-input = zero/not-selected semantics.
# ------------------------------------------------------------------
function New-BlankInput {
    [ordered]@{
        Plan = "Coreplan"
        CreditorGazetteAdvert = $false; CreditorNewspaperAdvert = $false
        LdGazetteAdvert = $false; LdNewspaperAdvert = $false
        MasterFeeMiddleBand = $false; EstateValue = 0
        VehicleCount = 0; LicenceDiskRenewals = $false; NatisDuplicate = $false; VehicleValuations = $false
        RunFirearmReport = $false; FirearmStorageMonths = 0
        PropertyCount = 0; TotalPropertyValue = 0; TotalOutstandingBond = 0
        Conveyancing = $false; AttorneyDisbursements = $false; RatesAndTaxClearances = $false
        LevyClearances = $false; PropertyValuation = $false; BondCancellationFees = $false
        BusinessCount = 0; BusinessValuation = $false
        ProvisionalTaxPractitioner = $false; CellphoneProvision = $false; MultichoiceProvision = $false
        ProvisionalIncomeTax = $false; MedicalAidProvision = $false; BespokeExecutorServices = $false; OtherProvisions = $false
        TrustCapital = 0; TrustTermYears = 0; TrustSelected = $false
        HomeLoans = 0; CarFinancing = 0; ShortTermLoans = 0; CreditCard = 0; ClothingAccounts = 0
        EstateDuty = 0; CapitalGainsTax = 0
        EopLight = $false; EopClassic = $false; EopPremium = $false
        ExistingLifeCover = 0
    }
}

function Merge-Input($overrides) {
    $result = New-BlankInput
    foreach ($key in $overrides.Keys) { $result[$key] = $overrides[$key] }
    return $result
}

$scenarios = @(
    @{ Name = "AllBlank"; Trust = $false; Input = (Merge-Input @{}) }

    @{ Name = "BronzePlanBasicAdverts"; Trust = $false; Input = (Merge-Input @{
        Plan = "Bronze"; CreditorGazetteAdvert = $true; CreditorNewspaperAdvert = $true
        LdGazetteAdvert = $true; EstateValue = 350000
    }) }

    @{ Name = "MasterFeeCapAndHighEstate"; Trust = $false; Input = (Merge-Input @{
        Plan = "Silver"; MasterFeeMiddleBand = $true; EstateValue = 5000000
    }) }

    @{ Name = "ConveyancingLowFlat"; Trust = $false; Input = (Merge-Input @{
        Plan = "Gold"; Conveyancing = $true; TotalPropertyValue = 50000; PropertyCount = 1
    }) }

    @{ Name = "ConveyancingMidBandWithPropertyExtras"; Trust = $false; Input = (Merge-Input @{
        Plan = "Gold"; Conveyancing = $true; TotalPropertyValue = 600000; PropertyCount = 2
        TotalOutstandingBond = 200000; AttorneyDisbursements = $true; RatesAndTaxClearances = $true
        LevyClearances = $true; PropertyValuation = $true; BondCancellationFees = $true
    }) }

    @{ Name = "ConveyancingHighBand"; Trust = $false; Input = (Merge-Input @{
        Plan = "Platinum"; Conveyancing = $true; TotalPropertyValue = 6000000; PropertyCount = 1
    }) }

    @{ Name = "TrustRepresentative"; Trust = $true; Input = (Merge-Input @{
        Plan = "Diamond"; TrustSelected = $true; TrustCapital = 1000000; TrustTermYears = 10
    }) }

    @{ Name = "TrustFractionalTermAndCapital"; Trust = $true; Input = (Merge-Input @{
        Plan = "Diamond"; TrustSelected = $true; TrustCapital = 2500000.55; TrustTermYears = 7.5
    }) }

    @{ Name = "FeeplanClassicDynamicMib"; Trust = $false; Input = (Merge-Input @{
        Plan = "FeeplanClassic"; EstateValue = 3000000; Conveyancing = $true; TotalPropertyValue = 800000
        PropertyCount = 1; AttorneyDisbursements = $true
    }) }

    @{ Name = "UnlimitedPlanKitchenSink"; Trust = $true; Input = (Merge-Input @{
        Plan = "Unlimited"
        CreditorGazetteAdvert = $true; CreditorNewspaperAdvert = $true; LdGazetteAdvert = $true; LdNewspaperAdvert = $true
        MasterFeeMiddleBand = $true; EstateValue = 4200000
        VehicleCount = 2; LicenceDiskRenewals = $true; NatisDuplicate = $true; VehicleValuations = $true
        RunFirearmReport = $true; FirearmStorageMonths = 4
        PropertyCount = 2; TotalPropertyValue = 1200000; TotalOutstandingBond = 400000
        Conveyancing = $true; AttorneyDisbursements = $true; RatesAndTaxClearances = $true
        LevyClearances = $true; PropertyValuation = $true; BondCancellationFees = $true
        BusinessCount = 1; BusinessValuation = $true
        ProvisionalTaxPractitioner = $true; CellphoneProvision = $true; MultichoiceProvision = $true
        ProvisionalIncomeTax = $true; MedicalAidProvision = $true; BespokeExecutorServices = $true; OtherProvisions = $true
        TrustCapital = 5000000; TrustTermYears = 15; TrustSelected = $true
        HomeLoans = 600000; CarFinancing = 150000; ShortTermLoans = 20000; CreditCard = 15000; ClothingAccounts = 5000
        EstateDuty = 250000; CapitalGainsTax = 180000
        EopLight = $true; EopClassic = $true; EopPremium = $true
        ExistingLifeCover = 3000000
    }) }

    @{ Name = "MedicalAidExclusionCheck"; Trust = $false; Input = (Merge-Input @{
        Plan = "Bronze"; CellphoneProvision = $true; MultichoiceProvision = $true; ProvisionalIncomeTax = $true
        MedicalAidProvision = $true; HomeLoans = 100000; EstateDuty = 30000; CapitalGainsTax = 10000
        ExistingLifeCover = 500000
    }) }

    @{ Name = "EopExtendersAndLifeCover"; Trust = $false; Input = (Merge-Input @{
        Plan = "Silver"; EopLight = $true; EopClassic = $true; EopPremium = $true
        HomeLoans = 250000; CarFinancing = 80000; ShortTermLoans = 12000; CreditCard = 9000; ClothingAccounts = 3000
        EstateDuty = 40000; CapitalGainsTax = 25000; ExistingLifeCover = 1500000
    }) }
)

# ------------------------------------------------------------------
# Excel COM cell-mapping helpers
# ------------------------------------------------------------------
function YN($b) { if ($b) { "Yes" } else { "No" } }

# Scenario Plan values use the C# PlanCode enum member names (no spaces, e.g. "FeeplanClassic")
# so the same JSON blob can be deserialized by both PowerShell (for Excel) and the parity CLI
# (JsonStringEnumConverter, which matches enum member names exactly). Only Feeplan Classic's
# workbook dropdown text differs from its enum name (Data!C6 = "Feeplan Classic", with a space).
$planDisplayText = @{
    "Coreplan" = "Coreplan"
    "FeeplanClassic" = "Feeplan Classic"
    "Bronze" = "Bronze"
    "Silver" = "Silver"
    "Gold" = "Gold"
    "Platinum" = "Platinum"
    "Diamond" = "Diamond"
    "Unlimited" = "Unlimited"
}

function Set-CalculatorInputs($calc, $inputData) {
    $calc.Range("C4").Value2 = $planDisplayText[$inputData.Plan]
    $calc.Range("E6").Value2 = YN $inputData.CreditorGazetteAdvert
    $calc.Range("E7").Value2 = YN $inputData.CreditorNewspaperAdvert
    $calc.Range("E9").Value2 = YN $inputData.LdGazetteAdvert
    $calc.Range("E10").Value2 = YN $inputData.LdNewspaperAdvert
    $calc.Range("E13").Value2 = YN $inputData.MasterFeeMiddleBand
    $calc.Range("E14").Value2 = [double]$inputData.EstateValue
    $calc.Range("E18").Value2 = [double]$inputData.VehicleCount
    $calc.Range("E19").Value2 = YN $inputData.LicenceDiskRenewals
    $calc.Range("E20").Value2 = YN $inputData.NatisDuplicate
    $calc.Range("E21").Value2 = YN $inputData.VehicleValuations
    $calc.Range("E24").Value2 = YN $inputData.RunFirearmReport
    $calc.Range("E25").Value2 = [double]$inputData.FirearmStorageMonths
    $calc.Range("E27").Value2 = [double]$inputData.PropertyCount
    $calc.Range("E28").Value2 = [double]$inputData.TotalPropertyValue
    $calc.Range("E29").Value2 = [double]$inputData.TotalOutstandingBond
    $calc.Range("E30").Value2 = YN $inputData.Conveyancing
    $calc.Range("E31").Value2 = YN $inputData.AttorneyDisbursements
    $calc.Range("E32").Value2 = YN $inputData.RatesAndTaxClearances
    $calc.Range("E33").Value2 = YN $inputData.LevyClearances
    $calc.Range("E34").Value2 = YN $inputData.PropertyValuation
    $calc.Range("E35").Value2 = YN $inputData.BondCancellationFees
    $calc.Range("E37").Value2 = [double]$inputData.BusinessCount
    $calc.Range("E38").Value2 = YN $inputData.BusinessValuation
    $calc.Range("E40").Value2 = YN $inputData.ProvisionalTaxPractitioner
    $calc.Range("E41").Value2 = YN $inputData.CellphoneProvision
    $calc.Range("E42").Value2 = YN $inputData.MultichoiceProvision
    $calc.Range("E43").Value2 = YN $inputData.ProvisionalIncomeTax
    $calc.Range("E44").Value2 = YN $inputData.MedicalAidProvision
    $calc.Range("E45").Value2 = YN $inputData.BespokeExecutorServices
    $calc.Range("E46").Value2 = YN $inputData.OtherProvisions
    $calc.Range("E48").Value2 = [double]$inputData.TrustCapital
    $calc.Range("E49").Value2 = [double]$inputData.TrustTermYears
    $calc.Range("E50").Value2 = YN $inputData.TrustSelected
    $calc.Range("E53").Value2 = [double]$inputData.HomeLoans
    $calc.Range("E54").Value2 = [double]$inputData.CarFinancing
    $calc.Range("E55").Value2 = [double]$inputData.ShortTermLoans
    $calc.Range("E56").Value2 = [double]$inputData.CreditCard
    $calc.Range("E57").Value2 = [double]$inputData.ClothingAccounts
    $calc.Range("E59").Value2 = [double]$inputData.EstateDuty
    $calc.Range("E60").Value2 = [double]$inputData.CapitalGainsTax
    $calc.Range("J7").Value2 = YN $inputData.EopLight
    $calc.Range("J8").Value2 = YN $inputData.EopClassic
    $calc.Range("J9").Value2 = YN $inputData.EopPremium
    $calc.Range("J18").Value2 = [double]$inputData.ExistingLifeCover
}

# Visible output cell -> engine output field name, in workbook reading order.
$outputMap = [ordered]@{
    "F16" = "executorRemuneration_F16"; "F30" = "conveyancing_F30"; "F50" = "trustAdminFees_F50"; "F63" = "totalFees_F63"
    "G6" = "creditorGazetteAdvert_G6"; "G7" = "creditorNewspaperAdvert_G7"; "G9" = "ldGazetteAdvert_G9"; "G10" = "ldNewspaperAdvert_G10"
    "G13" = "masterFeeMiddleBand_G13"; "G14" = "masterFeeHighBand_G14"
    "G19" = "licenceDiskRenewals_G19"; "G20" = "natisDuplicate_G20"; "G21" = "vehicleValuations_G21"
    "G24" = "firearmReport_G24"; "G25" = "firearmStorage_G25"
    "G31" = "attorneyDisbursements_G31"; "G32" = "ratesAndTaxClearances_G32"; "G33" = "levyClearances_G33"
    "G34" = "propertyValuation_G34"; "G35" = "bondCancellationFees_G35"
    "G38" = "businessValuation_G38"; "G40" = "provisionalTaxPractitioner_G40"
    "G45" = "bespokeExecutorServices_G45"; "G46" = "otherProvisions_G46"; "G63" = "totalDisbursements_G63"
    "H41" = "cellphoneProvision_H41"; "H42" = "multichoiceProvision_H42"; "H43" = "provisionalIncomeTax_H43"
    "H44" = "medicalAidProvision_H44"
    "H52" = "outstandingBond_H52"; "H53" = "homeLoans_H53"; "H54" = "carFinancing_H54"; "H55" = "shortTermLoans_H55"
    "H56" = "creditCard_H56"; "H57" = "clothingAccounts_H57"; "H59" = "estateDuty_H59"; "H60" = "capitalGainsTax_H60"
    "H63" = "totalCashLiability_H63"
    "J4" = "planMib_J4"; "K4" = "planEop_K4"; "L4" = "planGap_L4"
    "J5" = "whatINeedFees_J5"; "K5" = "whatINeedDisbursements_K5"; "J6" = "mibDifference_J6"; "K6" = "eopDifference_K6"
    "K7" = "eopLightValue_K7"; "K8" = "eopClassicValue_K8"; "K9" = "eopPremiumValue_K9"; "K10" = "eopExtendersTotal_K10"
    "K11" = "whatINeedEop_K11"; "K12" = "totalEopCapacity_K12"; "K13" = "eopSurplusShortfall_K13"
    "J17" = "lifeCoverNeed_J17"; "J19" = "lifeCoverDifference_J19"
}

$trustAffectedCells = @("F50", "F63", "J5", "J6")
$tolerance = 0.01

# ------------------------------------------------------------------
# Main run
# ------------------------------------------------------------------
$tmp = Join-Path $env:TEMP ("gate5b2c_parity_" + [Guid]::NewGuid().ToString("N") + ".xlsx")
Copy-Item -LiteralPath $workbookSource -Destination $tmp -Force

$excel = New-Object -ComObject Excel.Application
$excel.Visible = $false
$excel.DisplayAlerts = $false

$allResults = @()
$passCount = 0
$failCount = 0
$skipCount = 0
$log = @()

try {
    $wb = $excel.Workbooks.Open($tmp, $false, $false)  # UpdateLinks=false, ReadOnly=false (temp copy, never saved)
    $excel.Calculation = -4105  # xlCalculationAutomatic
    $calc = $wb.Worksheets.Item("Calculator")

    foreach ($scenario in $scenarios) {
        $name = $scenario.Name
        $log += "=== Scenario: $name ==="

        Set-CalculatorInputs -calc $calc -inputData $scenario.Input
        $excel.CalculateFullRebuild()
        Start-Sleep -Milliseconds 200

        # Run the same input through the C# engine offline.
        $inputJson = $scenario.Input | ConvertTo-Json -Depth 5 -Compress
        $engineJson = $inputJson | dotnet $cliDll
        $engineOutput = $engineJson | ConvertFrom-Json

        foreach ($cell in $outputMap.Keys) {
            $field = $outputMap[$cell]
            $excelValue = [decimal]$calc.Range($cell).Value2
            $engineValue = [decimal]$engineOutput.$field

            $isTrustAffected = $trustAffectedCells -contains $cell
            $delta = [Math]::Abs($excelValue - $engineValue)
            $withinTolerance = if ($isTrustAffected) { $delta -le $tolerance } else { $delta -eq 0 }

            $status = if ($withinTolerance) { "PASS" } else { "FAIL" }
            if ($status -eq "PASS") { $passCount++ } else { $failCount++ }

            $allResults += [ordered]@{
                Scenario = $name
                Cell = $cell
                Field = $field
                ExcelValue = $excelValue
                EngineValue = $engineValue
                Delta = $delta
                ToleranceApplied = $isTrustAffected
                Status = $status
            }

            $line = "  {0,-4} {1,-32} excel={2,20} engine={3,20} delta={4,10} [{5}]" -f $cell, $field, $excelValue, $engineValue, $delta, $status
            $log += $line
            if ($status -eq "FAIL") { Write-Output $line }
        }
    }

    $wb.Close($false)  # SaveChanges = false -- never write back to the temp copy or the source.
}
finally {
    $excel.Quit()
    [System.Runtime.InteropServices.Marshal]::ReleaseComObject($excel) | Out-Null
    [GC]::Collect()
    [GC]::WaitForPendingFinalizers()
    Remove-Item -LiteralPath $tmp -Force -ErrorAction SilentlyContinue
}

$summary = [ordered]@{
    TotalScenarios = $scenarios.Count
    TotalComparisons = $allResults.Count
    Passed = $passCount
    Failed = $failCount
    Skipped = $skipCount
    ToleranceAppliedCells = $trustAffectedCells
    ToleranceValue = $tolerance
    GeneratedAtUtc = (Get-Date).ToUniversalTime().ToString("o")
}

$log | Set-Content -LiteralPath $logPath
([ordered]@{ Summary = $summary; Results = $allResults }) | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $resultsPath

Write-Output ""
Write-Output "=== Parity Summary ==="
Write-Output ("Scenarios: {0}  Comparisons: {1}  Passed: {2}  Failed: {3}  Skipped: {4}" -f $summary.TotalScenarios, $summary.TotalComparisons, $summary.Passed, $summary.Failed, $summary.Skipped)
Write-Output "Full results: $resultsPath"
Write-Output "Full log: $logPath"

if ($failCount -gt 0) {
    exit 1
} else {
    exit 0
}
