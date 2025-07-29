#!/bin/bash

echo "=== BIC Backend Seeding Test Script ==="

cd "/home/quang/VSCODE/BIC web-app/BIC be"

echo ""
echo "🔧 Step 1: Building the project..."
dotnet build

if [ $? -ne 0 ]; then
    echo "❌ Build failed. Please fix compilation errors first."
    exit 1
fi

echo ""
echo "✅ Build successful!"

echo ""
echo "🔍 Step 2: Checking CSV files..."
echo "Categories CSV:"
if [ -f "Seed/mybic_categories.csv" ]; then
    echo "✅ Found - $(wc -l < Seed/mybic_categories.csv) lines"
    echo "   Header: $(head -1 Seed/mybic_categories.csv)"
else
    echo "❌ Categories CSV not found"
fi

echo ""
echo "Users CSV:"
if [ -f "Seed/mybic_user.csv" ]; then
    echo "✅ Found - $(wc -l < Seed/mybic_user.csv) lines"
    echo "   Header: $(head -1 Seed/mybic_user.csv)"
else
    echo "❌ Users CSV not found"
fi

echo ""
echo "Products CSV:"
if [ -f "Seed/mybic_products.csv" ]; then
    echo "✅ Found - $(wc -l < Seed/mybic_products.csv) lines"
    echo "   Header: $(head -1 Seed/mybic_products.csv | cut -c1-100)..."
else
    echo "❌ Products CSV not found"
fi

echo ""
echo "📦 Step 3: Checking installed packages..."
dotnet list package | grep -i csv && echo "✅ CsvHelper installed" || echo "❌ CsvHelper not found"

echo ""
echo "🚀 Step 4: Running the application..."
echo "The application will start and attempt to seed the database."
echo "Check the logs for seeding messages like:"
echo "  - 'Starting database seeding process...'"
echo "  - 'Seeded X categories'"
echo "  - 'Seeded X users'"
echo "  - 'Seeded X products'"
echo "  - 'Database seeding completed successfully!'"
echo ""
echo "Press Ctrl+C to stop when you've verified the seeding."
echo ""

dotnet run
