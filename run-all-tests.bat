@echo off
echo "Starting Docker container..."
docker compose -f test\docker\sql-server\docker-compose.yml up -d
echo "Waiting for SQL Server to start..."
timeout /t 15 /nobreak > NUL
echo "Running tests..."
dotnet test App\EPAPI.sln
echo "Stopping Docker container..."
docker-compose -f test\docker\sql-server\docker-compose.yml down
