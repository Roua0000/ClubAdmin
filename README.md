# ClubManager - Complete ASP.NET Core MVC Application

A professional-grade web application for managing club operations including members, payments, invoices, and resources.

## ?? Project Overview

ClubManager is a full-featured ASP.NET Core MVC application built with .NET 8.0 that helps clubs manage:
- **Members** - Track active and archived members
- **Payments** - Record and monitor member payments
- **Invoices** - Automatically generate professional invoices
- **Resources** - Manage club resources and track loans

## ??? Technology Stack

- **.NET 8.0** - Latest Microsoft framework
- **ASP.NET Core MVC** - Web framework
- **Entity Framework Core 8.0** - Object-Relational Mapping
- **SQL Server LocalDB** - Local database
- **Bootstrap 5** - Responsive UI framework
- **Razor Views** - Server-side templating

## ?? Requirements

- Visual Studio 2022 or Visual Studio Code
- .NET 8.0 SDK or later
- SQL Server LocalDB (installed with Visual Studio)

## ? Quick Start

### 1. Open the Project
```
Open ClubAdmin.sln in Visual Studio
```

### 2. Restore Dependencies
```
dotnet restore
```

### 3. Create Database
Open Package Manager Console (Tools ? NuGet Package Manager ? Package Manager Console)
```powershell
Add-Migration InitialCreate
Update-Database
```

### 4. Run the Application
Press F5 or run:
```
dotnet run
```

### 5. Access the Application
Navigate to: `https://localhost:7000` (or the port shown in console)

---

## ?? Documentation

Several documentation files are included to help you understand and use the application:

### **SETUP_GUIDE.md**
Complete setup instructions including:
- Project structure overview
- Database configuration
- Connection string details
- Feature descriptions

### **DATABASE_SETUP.md**
Detailed database migration instructions:
- Creating initial migration
- Updating database
- Troubleshooting
- Recreating database if needed

### **FEATURES.md**
Comprehensive feature overview:
- Dashboard capabilities
- Members management
- Payments tracking
- Invoice generation
- Resources management
- User interface details

### **IMPLEMENTATION_CHECKLIST.md**
Complete implementation checklist showing:
- All 4 models implemented
- All controllers with actions
- All views created
- Bootstrap 5 integration
- All business logic

---

## ??? Project Structure

```
ClubAdmin/
??? Models/
?   ??? Membre.cs
?   ??? Paiement.cs
?   ??? Facture.cs
?   ??? Ressource.cs
??? Controllers/
?   ??? HomeController.cs
?   ??? MembresController.cs
?   ??? PaiementsController.cs
?   ??? FacturesController.cs
?   ??? RessourcesController.cs
??? Views/
?   ??? Home/
?   ??? Membres/
?   ??? Paiements/
?   ??? Factures/
?   ??? Ressources/
?   ??? Shared/
?       ??? _Layout.cshtml
??? Data/
?   ??? AppDbContext.cs
??? Program.cs
??? appsettings.json
??? ClubAdmin.csproj
```

---

## ?? Key Features

### ?? Dashboard
- Real-time statistics
- 4 key metrics with visual cards
- Quick links to all sections

### ?? Member Management
- Create and manage club members
- Archive members (soft delete)
- View member profiles with payment and loan history
- Search and filter capabilities

### ?? Payment Tracking
- Record member payments
- Automatic invoice generation
- Track payment status (Paid/Unpaid/Cancelled)
- View unpaid payments separately

### ?? Invoice Management
- Automatic invoice numbering (FAC-00001, etc.)
- Professional invoice layout
- Searchable invoice database
- Printable invoices (PDF-ready)

### ?? Resource Management
- Track club resources
- Loan resources to members with return dates
- Automatic status tracking
- Overdue resource alerts
- Complete loan history

---

## ?? Database Schema

### Tables
- **Membres** - Club members
- **Paiements** - Payment records
- **Factures** - Generated invoices
- **Ressources** - Club resources

### Relationships
- One-to-Many: Membre ? Paiements
- One-to-Many: Membre ? Ressources
- One-to-One: Paiement ? Facture

---

## ?? Security & Validation

- ModelState validation on all forms
- Required field validation with French messages
- Email format validation
- SQL injection prevention via EF Core
- Cross-Site Request Forgery (CSRF) token on all forms

---

## ?? Localization

All user-facing text is in French:
- Navigation menu
- Form labels and placeholders
- Status messages
- Validation messages
- Error messages

---

## ?? Responsive Design

- Mobile-friendly Bootstrap 5 layout
- Responsive tables and cards
- Touch-friendly buttons
- Works on desktop, tablet, and mobile devices

---

## ?? Production Considerations

For deploying to production:

1. **Update Connection String** - Change from LocalDB to production SQL Server
2. **Configure HTTPS** - Ensure SSL certificates are set up
3. **Set Environment** - Change from Development to Production
4. **Database Backups** - Implement regular backup strategy
5. **Logging** - Configure application logging
6. **Error Pages** - Customize error pages

Update `appsettings.json` with production connection string:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=ClubManagerDB;User Id=sa;Password=YourPassword;"
}
```

---

## ?? Troubleshooting

### Build Fails
- Ensure .NET 8.0 SDK is installed: `dotnet --version`
- Run: `dotnet restore`

### Database Not Creating
- Check connection string in `appsettings.json`
- Ensure SQL Server LocalDB is running
- Delete existing migration if error occurs and run `Add-Migration InitialCreate` again

### Port Already in Use
- The application uses a random port or configured port
- Check console output for the actual port number

### Missing Dependencies
- Run: `dotnet restore`
- Restore NuGet packages in Visual Studio: Tools ? NuGet Package Manager ? Package Manager Console ? `Update-Package`

---

## ?? Additional Resources

### Microsoft Documentation
- [ASP.NET Core MVC](https://learn.microsoft.com/aspnet/core/mvc)
- [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- [Razor View Engine](https://learn.microsoft.com/aspnet/core/mvc/views/razor)

### Bootstrap 5
- [Official Documentation](https://getbootstrap.com/docs/5.0/)
- [Bootstrap Icons](https://icons.getbootstrap.com/)

---

## ?? License

This project is provided as-is for educational and development purposes.

---

## ?? Support

For issues or questions:
1. Check the included documentation files
2. Review the implementation checklist
3. Check your connection string and database setup
4. Ensure all migrations have been applied

---

## ? Testing the Application

### Test Users
No authentication system - application is open-access

### Test Data
Add test data through the UI:
1. Go to Dashboard
2. Create a test member (Membres ? Create)
3. Create a payment (Paiements ? Create)
4. Create a resource (Ressources ? Create)
5. Loan the resource (Ressources ? Pret)

### Verification
- Check dashboard for updated statistics
- Verify invoice was auto-generated
- Check overdue resources (return date needs to be in past)
- Verify loan history

---

## ?? Learning Objectives

This project demonstrates:
- ? ASP.NET Core MVC architecture
- ? Entity Framework Core Code-First approach
- ? LINQ queries and data filtering
- ? Razor view templating
- ? Bootstrap integration
- ? Form validation and error handling
- ? Database relationships and foreign keys
- ? RESTful controller patterns
- ? Tag helpers in Razor
- ? Async/await patterns

---

## ?? You're Ready!

Your ClubManager application is now fully set up and ready to use. Start by creating some members, recording payments, and managing resources.

Enjoy managing your club! ??
