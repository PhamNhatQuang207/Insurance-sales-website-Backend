#!/bin/bash

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
BLUE='\033[0;34m'
YELLOW='\033[0;33m'
NC='\033[0m' # No Color

echo -e "${BLUE}Docker Management Script for BIC Backend${NC}"
echo -e "${BLUE}==========================================${NC}"

# Check if docker-compose is available
if command -v docker-compose &> /dev/null; then
    DOCKER_COMPOSE_CMD="docker-compose"
elif command -v docker &> /dev/null && docker compose version &> /dev/null; then
    DOCKER_COMPOSE_CMD="docker compose"
else
    echo -e "${RED}Error: docker-compose not found. Please install it first.${NC}"
    echo "Install with: sudo apt install docker-compose"
    exit 1
fi

echo -e "${GREEN}Using: ${DOCKER_COMPOSE_CMD}${NC}"
echo

# Show current containers
echo -e "${BLUE}Current Docker containers:${NC}"
sudo docker ps -a

echo
echo -e "${BLUE}What would you like to do?${NC}"
echo "1) Start containers (build if needed)"
echo "2) Stop containers"
echo "3) View logs"
echo "4) Remove containers and data"
echo "5) Check container status"
echo "6) Access database in container"
echo "7) Exit"

read -p "Enter your choice (1-7): " choice

case $choice in
    1)
        echo -e "${BLUE}Starting containers...${NC}"
        sudo $DOCKER_COMPOSE_CMD up --build -d
        echo -e "${GREEN}Containers started! Backend available at: http://localhost:8080${NC}"
        echo -e "${GREEN}SQL Server available at: localhost:1434${NC}"
        ;;
    2)
        echo -e "${BLUE}Stopping containers...${NC}"
        sudo $DOCKER_COMPOSE_CMD down
        echo -e "${GREEN}Containers stopped.${NC}"
        ;;
    3)
        echo -e "${BLUE}Container logs:${NC}"
        sudo $DOCKER_COMPOSE_CMD logs -f
        ;;
    4)
        echo -e "${YELLOW}This will remove all containers and data. Are you sure? (y/N)${NC}"
        read confirm
        if [ "$confirm" = "y" ] || [ "$confirm" = "Y" ]; then
            sudo $DOCKER_COMPOSE_CMD down -v
            sudo docker system prune -f
            echo -e "${GREEN}Containers and data removed.${NC}"
        else
            echo -e "${BLUE}Operation cancelled.${NC}"
        fi
        ;;
    5)
        echo -e "${BLUE}Container status:${NC}"
        sudo docker ps
        echo
        echo -e "${BLUE}Resource usage:${NC}"
        sudo docker stats --no-stream
        ;;
    6)
        echo -e "${BLUE}Accessing SQL Server in container...${NC}"
        echo -e "${YELLOW}Note: Use 'exit' to return to this script${NC}"
        sudo docker exec -it my_sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U SA -P "Quang2005" -C
        ;;
    7)
        echo -e "${GREEN}Goodbye!${NC}"
        exit 0
        ;;
    *)
        echo -e "${RED}Invalid choice. Please run the script again.${NC}"
        exit 1
        ;;
esac
