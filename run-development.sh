#!/bin/bash

# Colors for output
GREEN='\033[0;32m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

echo -e "${BLUE}Starting application in Development mode...${NC}"

# Explicitly set development environment
export ASPNETCORE_ENVIRONMENT=Development

# Display environment
echo -e "${GREEN}Environment set to: ${ASPNETCORE_ENVIRONMENT}${NC}"

# Run the app in development mode (with hot reload)
dotnet watch run --environment Development

# Note: The script doesn't terminate here as the app is running
