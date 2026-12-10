$ErrorActionPreference = "Stop"
Write-Host "=== Vérification de compilation ===" -ForegroundColor Cyan
dotnet restore
dotnet build
if ($LASTEXITCODE -ne 0) { throw "La compilation a échoué." }
Write-Host "=== Scénario automatique des API ===" -ForegroundColor Cyan
dotnet run -- --demo
if ($LASTEXITCODE -ne 0) { throw "Le scénario de test API a échoué." }
Write-Host "Toutes les vérifications ont réussi." -ForegroundColor Green
