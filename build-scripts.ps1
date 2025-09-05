#!/usr/bin/env pwsh
# PowerShell Build Scripts for xUnit Traits Demo

Write-Host "xUnit Traits Demo - Build and Test Scripts" -ForegroundColor Green
Write-Host "=======================================" -ForegroundColor Green

function Run-AllTests {
    Write-Host "`nRunning all tests..." -ForegroundColor Yellow
    dotnet test --verbosity normal
}

function Run-UnitTests {
    Write-Host "`nRunning Unit tests only..." -ForegroundColor Yellow
    dotnet test --filter "Category=Unit" --verbosity normal
}

function Run-IntegrationTests {
    Write-Host "`nRunning Integration tests only..." -ForegroundColor Yellow
    dotnet test --filter "Category=Integration" --verbosity normal
}

function Run-CriticalTests {
    Write-Host "`nRunning Critical priority tests..." -ForegroundColor Yellow
    dotnet test --filter "Priority=Critical" --verbosity normal
}

function Run-HighPriorityTests {
    Write-Host "`nRunning High priority tests..." -ForegroundColor Yellow
    dotnet test --filter "Priority=High" --verbosity normal
}

function Run-FeatureTests {
    param([string]$Feature)
    Write-Host "`nRunning tests for feature: $Feature..." -ForegroundColor Yellow
    dotnet test --filter "Feature=$Feature" --verbosity normal
}

function Run-OwnerTests {
    param([string]$Owner)
    Write-Host "`nRunning tests owned by: $Owner..." -ForegroundColor Yellow
    dotnet test --filter "Owner=$Owner" --verbosity normal
}

function Run-ExceptionTests {
    Write-Host "`nRunning Exception handling tests..." -ForegroundColor Yellow
    dotnet test --filter "Type=Exception" --verbosity normal
}

function Run-PerformanceTests {
    Write-Host "`nRunning Performance tests..." -ForegroundColor Yellow
    dotnet test --filter "Category=Performance" --verbosity normal
}

function Show-TestSummary {
    Write-Host "`nTest Summary by Categories:" -ForegroundColor Cyan
    Write-Host "Unit Tests:" -ForegroundColor White
    dotnet test --filter "Category=Unit" --verbosity quiet | Select-String "Passed|Failed|Skipped"
    
    Write-Host "`nIntegration Tests:" -ForegroundColor White
    dotnet test --filter "Category=Integration" --verbosity quiet | Select-String "Passed|Failed|Skipped"
    
    Write-Host "`nCritical Tests:" -ForegroundColor White
    dotnet test --filter "Priority=Critical" --verbosity quiet | Select-String "Passed|Failed|Skipped"
}

# Menu system
function Show-Menu {
    Write-Host "`nAvailable Commands:" -ForegroundColor Cyan
    Write-Host "1. Run-AllTests" -ForegroundColor White
    Write-Host "2. Run-UnitTests" -ForegroundColor White
    Write-Host "3. Run-IntegrationTests" -ForegroundColor White
    Write-Host "4. Run-CriticalTests" -ForegroundColor White
    Write-Host "5. Run-HighPriorityTests" -ForegroundColor White
    Write-Host "6. Run-ExceptionTests" -ForegroundColor White
    Write-Host "7. Run-PerformanceTests" -ForegroundColor White
    Write-Host "8. Run-FeatureTests -Feature 'UserManagement'" -ForegroundColor White
    Write-Host "9. Run-OwnerTests -Owner 'john.doe'" -ForegroundColor White
    Write-Host "10. Show-TestSummary" -ForegroundColor White
    Write-Host "`nExample: Run-FeatureTests -Feature 'FileOperations'" -ForegroundColor Gray
    Write-Host "Example: Run-OwnerTests -Owner 'jane.smith'" -ForegroundColor Gray
}

# Run menu
Show-Menu