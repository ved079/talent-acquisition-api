Write-Host "Installing .NET 9 SDK..."
winget install Microsoft.DotNet.SDK.9 --silent --accept-package-agreements --accept-source-agreements
$env:PATH = [System.Environment]::GetEnvironmentVariable("PATH","Machine") + ";" + [System.Environment]::GetEnvironmentVariable("PATH","User")
Write-Host "Running EF Core migrations..."
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project TalentAcquisition.Api.csproj
dotnet ef database update
Write-Host "Starting API..."
dotnet run
