# ?? ClubManager - Quick Start Guide

## Get Started in 5 Minutes

### Prerequisites
- ? Visual Studio 2022 or later
- ? .NET 8.0 SDK
- ? SQL Server LocalDB (included with Visual Studio)

---

## Step 1: Open the Project (30 seconds)

1. Open **ClubAdmin.sln** in Visual Studio
2. Wait for the solution to load
3. Build the project: **Build ? Build Solution**

```
? Build Successful - No errors
```

---

## Step 2: Create the Database (1 minute)

### Using Package Manager Console (Recommended)

1. Open: **Tools ? NuGet Package Manager ? Package Manager Console**

2. Copy & paste these commands one at a time:

```powershell
Add-Migration InitialCreate
```

Wait for it to complete, then run:

```powershell
Update-Database
```

### Result:
? Database created: `ClubManagerDB` in LocalDB
? 4 tables created: Membres, Paiements, Factures, Ressources

---

## Step 3: Run the Application (30 seconds)

1. Press **F5** or click **Debug ? Start Debugging**

2. A browser will open to:
   - `https://localhost:7000` (or similar)
   - You'll see the **ClubManager Dashboard**

---

## Step 4: Explore the Application (2 minutes)

### Dashboard
- Displays 4 key statistics
- See: Members, Unpaid Payments, Resources, Overdue Items

### Create a Test Member
1. Click **Membres** in navigation
2. Click **Ajouter un membre** (Add Member)
3. Fill in the form:
   - Nom: "Dupont"
   - Prénom: "Jean"
   - Email: "jean.dupont@email.com"
   - Téléphone: "0123456789"
4. Click **Créer** (Create)

### View Member Details
1. Click **Voir fiche** (View Details) button
2. See member profile with empty payments and resources

### Create a Payment
1. Click **Paiements** in navigation
2. Click **Ajouter un paiement** (Add Payment)
3. Fill in the form:
   - Member: Select "Dupont Jean"
   - Montant: "50"
   - Date: Today
   - Statut: "Payé"
   - Description: "Cotisation annuelle"
4. Click **Créer**
? **Invoice automatically created!**

### Create a Resource
1. Click **Ressources** in navigation
2. Click **Ajouter une ressource** (Add Resource)
3. Fill in:
   - Nom: "Équipement Club"
   - Description: "Matériel à disposition"
4. Click **Créer**

### Loan a Resource
1. Find your resource in the list
2. Click **Prêter** (Loan) button
3. Select member: "Dupont Jean"
4. Set return date: 14 days from now
5. Click **Confirmer le prêt**

### View Invoices
1. Click **Factures** in navigation
2. See invoice: "FAC-00001"
3. Click **Voir détail** (View Details)
4. Click **Imprimer** (Print) button

---

## ?? Key Features to Try

### 1. Dashboard
- Shows live statistics
- Updates as you add data
- Quick links to all sections

### 2. Members
- ? Create members
- ? View details with payments & loans
- ? Edit member info
- ? Archive members
- ? Search by name/email

### 3. Payments
- ? Record payments
- ? Invoices auto-generate
- ? View unpaid list
- ? Cancel payments

### 4. Invoices
- ? Professional layout
- ? Print to PDF
- ? Search invoices
- ? View details

### 5. Resources
- ? Create resources
- ? Loan to members
- ? Track returns
- ? See overdue items
- ? View loan history

---

## ?? Pro Tips

### Tip 1: Printable Invoices
When viewing an invoice (Factures ? Details):
- Click **Imprimer** (Print)
- Use browser's print dialog
- Can print to PDF
- All buttons hide automatically

### Tip 2: Search & Filter
Most pages have search boxes:
- Search members by name/email
- Search invoices by number
- Filter members by status

### Tip 3: Status Tracking
Color-coded badges show status:
- ?? Green = Active/Available/Paid
- ?? Red = Urgent/Unpaid/Overdue
- ?? Yellow = In Progress/Borrowed
- ? Gray = Archived/Cancelled

### Tip 4: Overdue Resources
After you loan a resource with a past return date:
1. Go to **Ressources ? Retards**
2. See resources showing days overdue
3. Quick return button to mark as returned

### Tip 5: Loan History
View complete lending history:
1. Go to **Ressources ? Historique**
2. See all loaned items with dates
3. Shows actual return dates
4. Sorted by newest first

---

## ?? Navigation Quick Reference

| Section | URL | Purpose |
|---------|-----|---------|
| Dashboard | / | View statistics |
| Members | /Membres | Manage members |
| Payments | /Paiements | Record payments |
| Unpaid | /Paiements/Impayes | View unpaid only |
| Invoices | /Factures | View invoices |
| Resources | /Ressources | Manage resources |
| Overdue | /Ressources/Retards | View late returns |
| History | /Ressources/Historique | View loan history |

---

## ?? Configuration

### Change Default Port
Edit `Properties\launchSettings.json`:
```json
"https": {
  "applicationUrl": "https://localhost:7000"
}
```

### Change Database
Edit `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=ClubManagerDB;..."
}
```

---

## ?? Common Issues

### Issue: Database Not Creating

**Solution:**
```powershell
Update-Package Entity.Framework.Core
```

Then try migration again:
```powershell
Add-Migration InitialCreate
Update-Database
```

### Issue: Port Already in Use

**Solution:**
Visual Studio uses dynamic ports. Check console output for actual port.

### Issue: SSL Certificate Error

**Solution:**
Click **Continue anyway** or accept the self-signed certificate.

### Issue: Connection String Error

**Check:**
1. SQL Server LocalDB is running
2. Connection string in `appsettings.json`
3. Database doesn't have permissions issues

---

## ?? Documentation Files

In the project root, find these helpful guides:

- **README.md** - Full project overview
- **SETUP_GUIDE.md** - Detailed setup
- **DATABASE_SETUP.md** - Database commands
- **FEATURES.md** - Feature descriptions
- **IMPLEMENTATION_CHECKLIST.md** - What's included
- **VERIFICATION_REPORT.md** - Build status

---

## ?? What You Can Learn

This application demonstrates:
- ? ASP.NET Core MVC architecture
- ? Entity Framework Core
- ? SQL database design
- ? Bootstrap 5 responsive design
- ? Form validation
- ? Data filtering & searching
- ? LINQ queries
- ? Razor view templating
- ? CRUD operations

---

## ?? Next Steps After Quick Start

1. **Add More Test Data** - Create multiple members and payments
2. **Test Workflows** - Try all features
3. **Customize** - Modify colors, text, fields
4. **Explore Code** - Read controller and view code
5. **Expand Features** - Add new functionality
6. **Deploy** - Move to production server

---

## ?? Getting Help

### Check Documentation
- See included .md files
- Read inline comments in code

### Troubleshoot
1. Check the error message carefully
2. Review DATABASE_SETUP.md for DB issues
3. Review SETUP_GUIDE.md for config issues
4. Check build output for compilation errors

### Debug
1. Set breakpoints in controllers
2. Use F10 to step through code
3. Use Debug window to inspect variables
4. Use Output window to see SQL queries

---

## ?? You're Ready!

Your ClubManager application is now running!

Start by:
1. Creating a few test members
2. Recording some payments
3. Creating resources
4. Loaning items to members

Explore the interface and get familiar with all the features.

**Happy coding! ??**

---

## ?? Quick Checklist

- [ ] Opened ClubAdmin.sln
- [ ] Ran `Add-Migration InitialCreate`
- [ ] Ran `Update-Database`
- [ ] Pressed F5 to run
- [ ] Created a test member
- [ ] Created a test payment
- [ ] Viewed the auto-generated invoice
- [ ] Created a test resource
- [ ] Loaned the resource to member
- [ ] Viewed dashboard statistics

**Congratulations! You've successfully completed the quick start! ??**
