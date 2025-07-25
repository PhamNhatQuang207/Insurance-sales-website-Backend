#!/bin/bash

# Stop script on error
set -e

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
BLUE='\033[0;34m'
YELLOW='\033[0;33m'
NC='\033[0m' # No Color

echo -e "${BLUE}Setting up local production environment test...${NC}"

# Set production environment
export ASPNETCORE_ENVIRONMENT=Production

# Define database parameters - for SQL Server in Docker
DB_SERVER="localhost"
DB_PORT="1433"  # Default SQL Server port, adjust if yours is different
DB_NAME="BIC-database"
DB_USER="SA"
DB_PASSWORD="Quang2005"
SQL_CONTAINER_NAME="sqlserver"  # Change this to match your SQL Server container name

# Set secure values for production testing (these would come from a secure vault in real production)
export ConnectionStrings__DefaultConnection="Server=${DB_SERVER},${DB_PORT};Database=${DB_NAME};User ID=${DB_USER};Password=${DB_PASSWORD};TrustServerCertificate=True;MultipleActiveResultSets=true;"

# Prompt for token type
echo -e "${BLUE}Do you want to use the development token (d) or generate a new random token (r)? ${NC}"
read tokenType

if [ "$tokenType" = "d" ]; then
    # Use the same token from development for testing consistency
    export AppSettings__Token="myBICsupersecretkeyyyyyyyyyyysuperlonggggggggggg!!!!!!!!!!!!!!!!!!!!!!"
    echo -e "${GREEN}Using development token for consistent testing${NC}"
else
    # Generate a secure random token - at least 64 bytes (512 bits) for HMAC-SHA512
    export AppSettings__Token="$(openssl rand -base64 64)"
    echo -e "${GREEN}Random secure token generated for JWT (minimum 512 bits for HMAC-SHA512)${NC}"
fi

# Display environment
echo -e "${GREEN}Environment set to: ${ASPNETCORE_ENVIRONMENT}${NC}"
echo -e "${GREEN}Connection string configured (DB: ${DB_NAME})${NC}"

# Check if Docker is running
echo -e "${BLUE}Checking Docker status...${NC}"
if ! command -v docker &> /dev/null; then
    echo -e "${YELLOW}Docker not found. Cannot verify SQL Server container status.${NC}"
else
    # Check if SQL Server container is running
    if sudo docker ps | grep -q "${SQL_CONTAINER_NAME}"; then
        echo -e "${GREEN}SQL Server container '${SQL_CONTAINER_NAME}' is running${NC}"
        
        # Try to check database using docker exec
        echo -e "${BLUE}Verifying database connection and existence...${NC}"
        if sudo docker exec -it "${SQL_CONTAINER_NAME}" /opt/mssql-tools/bin/sqlcmd -S localhost -U "${DB_USER}" -P "${DB_PASSWORD}" -Q "SELECT 1" &> /dev/null; then
            echo -e "${GREEN}SQL Server connection inside container successful${NC}"
            
            # Check if database exists
            if ! docker exec -it "${SQL_CONTAINER_NAME}" /opt/mssql-tools/bin/sqlcmd -S localhost -U "${DB_USER}" -P "${DB_PASSWORD}" -Q "SELECT DB_ID('${DB_NAME}')" | grep -q "NULL"; then
                echo -e "${GREEN}Database '${DB_NAME}' exists in container${NC}"
            else
                echo -e "${YELLOW}Database '${DB_NAME}' does not exist. It will be created when running migrations.${NC}"
            fi
        else
            echo -e "${YELLOW}Cannot execute SQL commands in the container. Will try connecting directly.${NC}"
            # Fallback to direct connection check
            if command -v sqlcmd &> /dev/null; then
                if sqlcmd -S ${DB_SERVER},${DB_PORT} -U ${DB_USER} -P ${DB_PASSWORD} -Q "SELECT 1" &> /dev/null; then
                    echo -e "${GREEN}SQL Server connection successful${NC}"
                else
                    echo -e "${YELLOW}Cannot connect to SQL Server on ${DB_SERVER},${DB_PORT}${NC}"
                fi
            else
                echo -e "${YELLOW}SQL Server command line tools not found. Can't verify database connection.${NC}"
            fi
        fi
    else
        echo -e "${RED}SQL Server container '${SQL_CONTAINER_NAME}' is not running.${NC}"
        echo -e "${YELLOW}Do you want to start the container? (y/n)${NC}"
        read startContainer
        if [ "$startContainer" = "y" ]; then
            echo -e "${BLUE}Starting SQL Server container...${NC}"
            docker start "${SQL_CONTAINER_NAME}"
            sleep 5  # Give it time to start up
            echo -e "${GREEN}Container started. Proceeding with script.${NC}"
        else
            echo -e "${YELLOW}Continue anyway? (y/n)${NC}"
            read continueAnyway
            if [ "$continueAnyway" != "y" ]; then
                echo -e "${RED}Exiting${NC}"
                exit 1
            fi
        fi
    fi
fi

# Build app in Release mode
echo -e "${BLUE}Building app in Release mode...${NC}"
dotnet build -c Release

# Run EF migrations if needed
echo -e "${BLUE}Do you want to run migrations on the production test database? (y/n)${NC}"
read runMigrations
if [ "$runMigrations" = "y" ]; then
    echo -e "${BLUE}Running migrations...${NC}"
    
    # Backup existing migrations
    if [ -d "./Migrations" ] && [ "$(ls -A ./Migrations)" ]; then
        echo -e "${YELLOW}Creating backup of existing migrations...${NC}"
        timestamp=$(date +%Y%m%d%H%M%S)
        mkdir -p "./Migrations-backup-${timestamp}"
        cp -r ./Migrations/* "./Migrations-backup-${timestamp}"
    fi
    
    # Run migrations
    dotnet ef database update
    
    if [ $? -eq 0 ]; then
        echo -e "${GREEN}Migrations completed successfully${NC}"
    else
        echo -e "${RED}Migration failed. Check the error message above.${NC}"
        echo -e "${YELLOW}Continue with application start? (y/n)${NC}"
        read continueAfterMigrationFailure
        if [ "$continueAfterMigrationFailure" != "y" ]; then
            echo -e "${RED}Exiting${NC}"
            exit 1
        fi
    fi
fi

# Run the app
echo -e "${BLUE}Starting application in Production mode...${NC}"
echo -e "${YELLOW}Press Ctrl+C to stop the application${NC}"
dotnet run --no-build -c Release

# Note: The script doesn't terminate here as the app is running
