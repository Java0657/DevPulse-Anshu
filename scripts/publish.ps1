# DevPulse — unified production publish (Angular + ASP.NET Core)
# Usage: .\scripts\publish.ps1 [-OutputDir publish]

param(
    [string]$OutputDir = "publish"
)

$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $PSScriptRoot
$WebProject = Join-Path $Root "src\DevPulse.Web"
$ApiProject = Join-Path $Root "src\DevPulse.API"
$WwwRoot = Join-Path $ApiProject "wwwroot"
$AngularOut = Join-Path $WebProject "dist\dev-pulse.web\browser"

Write-Host "==> Building Angular (production)..." -ForegroundColor Cyan
Push-Location $WebProject

if (-not (Test-Path "node_modules")) {
    npm install
} else {
    Write-Host "    Using existing node_modules (skip npm ci to avoid file locks)." -ForegroundColor DarkGray
}

npm run build -- --configuration production
if ($LASTEXITCODE -ne 0) { throw "Angular build failed." }
Pop-Location

if (-not (Test-Path $AngularOut)) {
    throw "Angular build output not found at $AngularOut"
}

Write-Host "==> Copying Angular build to wwwroot..." -ForegroundColor Cyan
if (Test-Path $WwwRoot) { Remove-Item $WwwRoot -Recurse -Force }
New-Item -ItemType Directory -Path $WwwRoot | Out-Null
Copy-Item -Path "$AngularOut\*" -Destination $WwwRoot -Recurse

Write-Host "==> Publishing ASP.NET Core API..." -ForegroundColor Cyan
$PublishPath = Join-Path $Root $OutputDir
dotnet publish $ApiProject -c Release -o $PublishPath
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed." }

Write-Host ""
Write-Host "Publish complete: $PublishPath" -ForegroundColor Green
Write-Host "Run locally:" -ForegroundColor Yellow
Write-Host "  `$env:ASPNETCORE_ENVIRONMENT = 'Production'"
Write-Host "  `$env:ConnectionStrings__DefaultConnection = '<your-sql-connection>'"
Write-Host "  `$env:JwtSettings__SecretKey = '<your-secret>'"
Write-Host "  `$env:AdminSettings__Password = '<your-admin-password>'"
Write-Host "  dotnet $PublishPath\DevPulse.API.dll"
