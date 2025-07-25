# Testing in a "Production" Environment (Local)

This guide explains how to set up and test your application in a production-like environment locally without Docker.

## Prerequisites

- .NET 8.0 SDK
- SQL Server (running in Docker container)
- Docker installed and configured
- OpenSSL (for generating random secure tokens)

## Testing in "Production" Mode

You can use the provided script to simulate a production environment:

```bash
./test-production.sh
```

## What the Production Test Does:

1. **Sets Environment Variables**:
   - Sets `ASPNETCORE_ENVIRONMENT` to `Production`
   - Sets a secure connection string with a separate database
   - Generates a random secure token for JWT authentication

2. **Builds in Release Mode**:
   - Optimizes code for performance
   - Removes debug symbols
   - Applies production-specific configurations

3. **Database Verification**:
   - Checks SQL Server connection
   - Verifies if the production test database exists
   - Provides clear feedback about database status

4. **Database Migration**:
   - Optionally runs migrations on the production test database
   - Creates a separate database to avoid affecting development data
   - Creates backups of existing migrations for safety

5. **Runs with Production Settings**:
   - Uses appsettings.Production.json
   - Uses environment variables for secrets

## Configuration Files Structure:

- **appsettings.json**: Base settings (no secrets)
- **appsettings.Development.json**: Development-specific settings
- **appsettings.Production.json**: Production-specific settings (no secrets)
- **Environment variables**: For secrets and connection strings

## Production Best Practices

1. **Never commit secrets to source control**
   - Store secrets in environment variables
   - Use a secure vault in actual production

2. **Use proper error handling and logging**
   - Production mode reduces log verbosity
   - Errors should not reveal sensitive information

3. **Set up HTTPS**
   - Production should always use HTTPS
   - The test script configures HTTPS on port 5001

4. **Database security**
   - Use minimum-privilege database accounts
   - Consider using a separate database for testing production

## What's Different in Production

- **Logging**: Less verbose (Error level only)
- **Performance**: Optimized build with no debug info
- **Security**: Secrets managed via environment variables
- **Error Pages**: Generic error pages instead of detailed exceptions
- **Caching**: More aggressive caching
- **Connection Pooling**: Optimized for multiple concurrent users

## Manual Testing in Production Mode

To manually test in production mode:

```bash
export ASPNETCORE_ENVIRONMENT=Production
export ConnectionStrings__DefaultConnection="your_connection_string"
# For HMAC-SHA512, token must be at least 64 bytes (512 bits)
export AppSettings__Token="$(openssl rand -base64 64)"
dotnet run --configuration Release
```

> **Important**: Your JWT token must be at least 512 bits (64 bytes) long when using HMAC-SHA512 algorithm. If you get an `ArgumentOutOfRangeException` with message `IDX10720`, your key is too short.

## Troubleshooting Database Connection Issues

If you encounter database connection issues:

### For SQL Server in Docker Container:

1. **Verify the SQL Server container is running**:
   ```bash
   docker ps | grep sql1
   ```

2. **Start the SQL Server container if it's stopped**:
   ```bash
   docker start sql1
   ```

3. **Check container logs for errors**:
   ```bash
   docker logs sql1
   ```

4. **Test connection from within the container**:
   ```bash
   docker exec -it sql1 /opt/mssql-tools/bin/sqlcmd -S localhost -U SA -P 'your_password' -Q "SELECT 1"
   ```

5. **Create database manually if needed**:
   ```bash
   docker exec -it sql1 /opt/mssql-tools/bin/sqlcmd -S localhost -U SA -P 'your_password' -Q "CREATE DATABASE [BIC-database-prod]"
   ```

6. **Verify port mapping**:
   ```bash
   docker port sql1
   ```

### For Native SQL Server:

1. **Verify SQL Server is running**:
   ```bash
   # For Linux/macOS
   systemctl status mssql-server
   
   # For Windows
   sc query MSSQLSERVER
   ```

2. **Test connection with sqlcmd**:
   ```bash
   sqlcmd -S localhost -U SA -P 'your_password' -Q "SELECT 1"
   ```

3. **Create database manually if needed**:
   ```bash
   sqlcmd -S localhost -U SA -P 'your_password' -Q "CREATE DATABASE [BIC-database-prod]"
   ```

### General Troubleshooting:

1. **Check for firewall issues**:
   ```bash
   telnet localhost 1433
   ```

2. **Verify connection string format**:
   - For containerized SQL Server, use `Server=localhost,1433` (note the comma)
   - Check for special characters that may need escaping
   - Verify the correct quotes are used when exporting variables
   
3. **Inspect container networking**:
   ```bash
   docker network inspect bridge
   ```
