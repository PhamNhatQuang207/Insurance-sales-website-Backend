#!/bin/bash
# Build and run the Docker containers

echo "Building and starting the containers..."
docker compose up -d --build

echo "Waiting for SQL Server to start and be ready..."
# Wait for SQL Server to be ready
for i in {1..30}; do
    echo "Attempt $i: Checking if SQL Server is ready..."
    if docker compose exec db /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P Quang2005 -Q "SELECT 1" &> /dev/null; then
        echo "SQL Server is ready!"
        break
    fi
    echo "SQL Server not ready yet. Waiting..."
    sleep 5
    if [ $i -eq 30 ]; then
        echo "Timed out waiting for SQL Server to start"
        exit 1
    fi
done

echo "Creating database if it doesn't exist..."
docker compose exec db /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P Quang2005 -Q "IF NOT EXISTS(SELECT * FROM sys.databases WHERE name = 'BIC-database') CREATE DATABASE [BIC-database]"

echo "Running Entity Framework migrations..."
# Run migrations using a temporary container with the source code
docker compose run --rm --entrypoint "dotnet ef database update" backend

echo "Your application is running at http://localhost:8080"
