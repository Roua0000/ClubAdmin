# ClubManager - ASP.NET Core MVC Application Setup Guide

## Overview
ClubManager is a complete ASP.NET Core MVC web application for managing club members, payments, invoices, and resources. Built with .NET 8.0, Entity Framework Core, and SQL Server LocalDB.

## Project Structure

### Models
- **Membre.cs** - Club members with fields: MembreId, Nom, Prenom, Email, Telephone, DateInscription, Archive
- **Paiement.cs** - Payment records with statuses: Payé, Impayé, Annulé
- **Facture.cs** - Invoices generated from payments
- **Ressource.cs** - Club resources that can be loaned to members

### Controllers
- **HomeController** - Dashboard with statistics
- **MembresController** - Full CRUD operations for members with archiving
- **PaiementsController** - Payment management with status tracking
- **FacturesController** - Invoice generation and viewing
- **RessourcesController** - Resource management, lending, and return tracking

### Views
- Clean Bootstrap 5 styling with responsive design
- All CRUD operations have dedicated views
- Dashboard with stat cards
- Filterable lists with search functionality
- Printable invoice layout

## Database Setup Instructions

### Step 1: Open Package Manager Console
In Visual Studio: Tools ? NuGet Package Manager ? Package Manager Console

### Step 2: Create Initial Migration
Run the following command:
```
Add-Migration InitialCreate
```

### Step 3: Update Database
Run the following command to create the database and all tables:
```
Update-Database
```

The database will be created automatically at:
`C:\Users\[YourUsername]\AppData\Local\Microsoft\VisualStudio\[Version]\ComponentModelCache\ClubManagerDB.mdf`

### Alternatively: Use .NET CLI
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Features

### Dashboard
- Total active members count
- Count of unpaid payments
- Total resources
- Resources overdue for return

### Members Management
- Create new members
- Edit member details
- View member profile with payment and lending history
- Archive members (soft delete)
- Search by name, email, or first name
- Filter by archive status

### Payments Management
- Record payments with amounts and dates
- Automatic invoice generation
- Track payment status (Paid, Unpaid, Cancelled)
- View list of unpaid payments
- Edit or cancel payments
- Filter and search capabilities

### Invoices
- Automatically generated from payments
- Invoice numbering: FAC-[PaiementId formatted to 5 digits]
- Printable invoice layout with club information
- Search by invoice number or member name
- Full invoice details page

### Resources Management
- Create and manage club resources
- Loan resources to members with return date tracking
- Track overdue resources
- View complete lending history
- Return resources and record actual return date
- Resources availability status

## Key Technologies

- **Framework**: .NET 8.0
- **ORM**: Entity Framework Core 8.0
- **Database**: SQL Server LocalDB
- **UI Framework**: Bootstrap 5 CDN
- **Icons**: Bootstrap Icons
- **Pattern**: MVC with Razor Views

## Connection String
Located in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ClubManagerDB;Trusted_Connection=True;"
}
```

## Important Notes

1. **No Local Bootstrap Library**: The application uses Bootstrap 5 from CDN, so internet connection is required for styling
2. **Soft Delete**: Members are archived rather than deleted
3. **Automatic Invoice Generation**: Invoices are created automatically when payments are recorded
4. **Data Integrity**: All foreign key relationships are properly configured
5. **Validation**: All required fields have validation rules with French error messages

## Running the Application

1. Restore NuGet packages: `dotnet restore`
2. Create and update database (see Database Setup Instructions above)
3. Run the application: `dotnet run`
4. Navigate to `https://localhost:[port]`

## Navigation
The main navigation bar provides quick access to:
- Dashboard (Home)
- Members
- Payments
- Invoices
- Resources

## Default Routes
- Dashboard: `/Home/Index`
- Members: `/Membres/Index`
- Payments: `/Paiements/Index`
- Invoices: `/Factures/Index`
- Resources: `/Ressources/Index`

## NuGet Packages Used
- Microsoft.EntityFrameworkCore.SqlServer 8.0.0
- Microsoft.EntityFrameworkCore.Tools 8.0.0

These are automatically installed via `dotnet restore`.
