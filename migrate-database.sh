#!/bin/bash

# Enterprise Backend - Database Migration Scripts
# Make sure you have PostgreSQL running and connection string configured

echo "🗄️ Enterprise Backend Database Migration"
echo "========================================"

# Check if .NET EF tools are installed
if ! dotnet tool list -g | grep -q dotnet-ef; then
    echo "📦 Installing Entity Framework Core tools..."
    dotnet tool install --global dotnet-ef
fi

echo ""
echo "🔍 Checking current migration status..."
dotnet ef migrations list --project src/Infrastructure --startup-project src/WebAPI

echo ""
echo "➕ Creating initial migration..."
dotnet ef migrations add InitialCreate --project src/Infrastructure --startup-project src/WebAPI

echo ""
echo "🚀 Applying migration to database..."
dotnet ef database update --project src/Infrastructure --startup-project src/WebAPI

echo ""
echo "✅ Migration completed successfully!"
echo ""
echo "📊 Database should now contain the following tables:"
echo "   - Todos (with soft delete and audit fields)"
echo "   - AuditLogs (for change tracking)"
echo "   - __EFMigrationsHistory (EF Core tracking)"
echo ""
echo "🔧 Next steps:"
echo "   1. Update your PostgreSQL connection string in appsettings.json"
echo "   2. Configure your JWT authentication settings"
echo "   3. Run 'dotnet run --project src/WebAPI' to start the API"
echo "   4. Visit https://localhost:5001/swagger to test endpoints"