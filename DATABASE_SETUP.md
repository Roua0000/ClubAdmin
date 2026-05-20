# Database Migration Commands

## First Time Setup

After opening the project in Visual Studio, follow these steps to create the database:

### Using Package Manager Console (GUI)

1. Open Visual Studio
2. Go to: **Tools** ? **NuGet Package Manager** ? **Package Manager Console**
3. Run these commands in order:

```powershell
Add-Migration InitialCreate
Update-Database
```

### Using .NET CLI (Command Line)

Open a terminal in the project directory and run:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Database will be created at:
`C:\Users\[YourUsername]\AppData\Local\Microsoft\VisualStudio\[Version]\ComponentModelCache\ClubManagerDB.mdf`

Or check the connection string in `appsettings.json` for the exact location.

## Tables Created

The following tables will be automatically created:

1. **Membres** - Club members
2. **Paiements** - Payments
3. **Factures** - Invoices
4. **Ressources** - Resources/Items

## Verify Database Creation

You can verify the database was created successfully:

1. Open SQL Server Management Studio (or Visual Studio's SQL Server Object Explorer)
2. Connect to `(localdb)\MSSQLLocalDB`
3. Look for database named `ClubManagerDB`
4. Expand and verify all 4 tables are present

## If You Need to Recreate the Database

To drop and recreate the database from scratch:

### Using Package Manager Console:
```powershell
Update-Database -Migration 0
Remove-Migration -Force
Add-Migration InitialCreate
Update-Database
```

### Using .NET CLI:
```bash
dotnet ef database drop --force
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Adding Test Data

After the database is created, you can manually add test data through the application UI at:
- `/Membres/Create` - Add members
- `/Paiements/Create` - Add payments
- `/Ressources/Create` - Add resources

Or connect to the database directly using SQL Server Management Studio to insert data manually.
