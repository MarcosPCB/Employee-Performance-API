@echo off
echo "Applying migrations..."
dotnet ef database update --project App\EPAPI.csproj
