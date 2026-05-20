# ClubManager - Implementation Checklist

## ? PROJECT SETUP
- [x] Framework: .NET 8.0
- [x] Pattern: MVC (Model - View - Controller)
- [x] ORM: Entity Framework Core (Code First)
- [x] Database: SQL Server LocalDB (ClubManagerDB)
- [x] NuGet: Microsoft.EntityFrameworkCore.SqlServer
- [x] NuGet: Microsoft.EntityFrameworkCore.Tools

---

## ? MODELS

### Membre.cs
- [x] MembreId (Key)
- [x] Nom (Required)
- [x] Prenom (Required)
- [x] Email (Required, EmailAddress)
- [x] Telephone
- [x] DateInscription (Default: DateTime.Now)
- [x] Archive (Default: false)
- [x] ICollection<Paiement>
- [x] ICollection<Ressource>
- [x] [Display(Name = "...")] annotations in French

### Paiement.cs
- [x] PaiementId (Key)
- [x] Montant (Required)
- [x] DatePaiement (Default: DateTime.Now)
- [x] StatutPaiement enum (Payé, Impayé, Annulé)
- [x] Description
- [x] MembreId (ForeignKey)
- [x] Membre (Navigation property)
- [x] Facture (Navigation property)
- [x] [Display(Name = "...")] annotations in French

### Facture.cs
- [x] FactureId (Key)
- [x] NumeroFacture
- [x] DateGeneration (Default: DateTime.Now)
- [x] Montant
- [x] PaiementId (ForeignKey)
- [x] Paiement (Navigation property)
- [x] [Display(Name = "...")] annotations in French

### Ressource.cs
- [x] RessourceId (Key)
- [x] Nom (Required)
- [x] Description
- [x] Disponible (Default: true)
- [x] DatePret (nullable)
- [x] DateRetourPrevue (nullable)
- [x] DateRetourReelle (nullable)
- [x] MembreId (nullable, ForeignKey)
- [x] Membre (Navigation property)
- [x] [Display(Name = "...")] annotations in French

---

## ? DBCONTEXT (Data/AppDbContext.cs)

- [x] Inherits from DbContext
- [x] Constructor with DbContextOptions
- [x] DbSet<Membre>
- [x] DbSet<Paiement>
- [x] DbSet<Facture>
- [x] DbSet<Ressource>
- [x] Migration comment at top

---

## ? CONFIGURATION

### appsettings.json
- [x] Connection string added: "Server=(localdb)\\MSSQLLocalDB;Database=ClubManagerDB;Trusted_Connection=True;"

### Program.cs
- [x] DbContext registered with SQL Server
- [x] MVC with controllers and views configured
- [x] Connection string from configuration

---

## ? CONTROLLERS

### HomeController
- [x] Index() ? Dashboard with stats
- [x] ViewBag.TotalMembres (count active)
- [x] ViewBag.TotalImpayes (count unpaid)
- [x] ViewBag.TotalRessources (total count)
- [x] ViewBag.TotalRetards (overdue count)

### MembresController
- [x] Index(string recherche, bool? archiveFiltre) ? List with filter
- [x] Details(int id) ? Full profile with payments & resources (Include)
- [x] Create() GET ? Empty form
- [x] Create(Membre) POST ? Save to DB, redirect to Index
- [x] Edit(int id) GET ? Load member
- [x] Edit(Membre) POST ? Update member
- [x] Archiver(int id) ? Set Archive = true, redirect to Index
- [x] ModelState.IsValid checks
- [x] RedirectToAction after POST

### PaiementsController
- [x] Index() ? List all payments with member name (Include)
- [x] Impayes() ? List payments where Statut == Impayé
- [x] Create() GET ? Form with member SelectList (ViewBag.Membres)
- [x] Create(Paiement) POST ? Save payment, auto-create Facture with "FAC-" + PaiementId.ToString("D5")
- [x] Edit(int id) GET ? Load payment
- [x] Edit(Paiement) POST ? Update payment
- [x] Annuler(int id) ? Set Statut = Annulé, redirect to Index
- [x] ModelState.IsValid checks
- [x] RedirectToAction after POST

### FacturesController
- [x] Index(string recherche) ? List all invoices, searchable by NumeroFacture or member name (Include + ThenInclude)
- [x] Details(int id) ? Show invoice details (PDF preview page)
- [x] Generer(int paiementId) ? Create Facture for existing payment

### RessourcesController
- [x] Index() ? List all resources with assigned member
- [x] Create() GET/POST ? Add new resource
- [x] Edit(int id) GET/POST ? Edit resource
- [x] Delete(int id) ? Remove resource
- [x] Pret(int id) GET ? Show loan form with member SelectList
- [x] Pret(int id, int membreId, DateTime dateRetourPrevue) POST ? Set Disponible=false, DatePret=Now, assign MembreId
- [x] Retour(int id) ? Set Disponible=true, DateRetourReelle=Now, MembreId=null
- [x] Retards() ? List resources where Disponible==false AND DateRetourPrevue < DateTime.Now
- [x] Historique() ? List all resources where DatePret != null, ordered by DatePret descending
- [x] ModelState.IsValid checks
- [x] RedirectToAction after POST

---

## ? VIEWS - LAYOUT

### _Layout.cshtml
- [x] Bootstrap 5 CDN included
- [x] Navigation bar with all main sections
- [x] Dark navbar with logo
- [x] Links to: Dashboard, Membres, Paiements, Factures, Ressources
- [x] Icons using Bootstrap Icons
- [x] Responsive design
- [x] Footer with copyright

---

## ? VIEWS - DASHBOARD

### Home/Index.cshtml
- [x] 4 stat cards
- [x] TotalMembres (Primary blue card)
- [x] TotalImpayes (Danger red card)
- [x] TotalRessources (Success green card)
- [x] TotalRetards (Warning yellow card)
- [x] Links to related pages

---

## ? VIEWS - MEMBRES

### Membres/Index.cshtml
- [x] Table with: Nom, Prénom, Email, Téléphone, Date Inscription, Archivé
- [x] Search bar for name/email/first name
- [x] Filter dropdown for archive status
- [x] Buttons: Voir fiche, Modifier, Archiver
- [x] Badge for active/archived status
- [x] Responsive table

### Membres/Details.cshtml
- [x] Member personal information card
- [x] Email as clickable link
- [x] Payments table with status badges
- [x] Borrowed resources table with overdue highlighting
- [x] Edit and back buttons

### Membres/Create.cshtml
- [x] Form with fields: Nom, Prenom, Email, Telephone
- [x] Validation messages
- [x] Create and Cancel buttons
- [x] ValidationScriptsPartial

### Membres/Edit.cshtml
- [x] Pre-filled form
- [x] Hidden fields for non-editable data
- [x] Validation messages
- [x] Save and Cancel buttons
- [x] ValidationScriptsPartial

---

## ? VIEWS - PAIEMENTS

### Paiements/Index.cshtml
- [x] Table with: Membre, Montant, Date, Statut, Description
- [x] Status badges (green=Payé, red=Impayé, gray=Annulé)
- [x] Buttons: Corriger, Annuler
- [x] Responsive table

### Paiements/Impayes.cshtml
- [x] Warning banner
- [x] Same table filtered to unpaid only
- [x] Edit and cancel buttons
- [x] Success message if no unpaid

### Paiements/Create.cshtml
- [x] Form with member dropdown (from ViewBag.Membres)
- [x] Montant, Description fields
- [x] Status dropdown
- [x] Validation messages
- [x] Create and Cancel buttons

### Paiements/Edit.cshtml
- [x] Pre-filled form with all editable fields
- [x] Member dropdown
- [x] Status dropdown with correct selection
- [x] Validation messages
- [x] Save and Cancel buttons

---

## ? VIEWS - FACTURES

### Factures/Index.cshtml
- [x] Table with: NumeroFacture, Membre, Montant, Date
- [x] Search bar for NumeroFacture or member name
- [x] View details button
- [x] Responsive table

### Factures/Details.cshtml
- [x] Printable invoice layout
- [x] Club name and info (header)
- [x] Invoice number prominent display
- [x] Bill to section with member details
- [x] Invoice date and due date
- [x] Line items table with amount
- [x] Total amount highlighted
- [x] Footer notes section
- [x] Print button with CSS to hide buttons when printing
- [x] Back button

---

## ? VIEWS - RESSOURCES

### Ressources/Index.cshtml
- [x] Table with: Nom, Description, Disponible (badge), Membre, Dates
- [x] Status badges (green=Disponible, yellow=Empruntée)
- [x] Buttons: Modifier, Supprimer, Prêter (if available), Retour (if borrowed)
- [x] Conditional buttons based on availability
- [x] Links to Retards and Historique
- [x] Responsive table

### Ressources/Create.cshtml
- [x] Form with fields: Nom, Description
- [x] Disponible checkbox (checked by default)
- [x] Validation messages
- [x] Create and Cancel buttons

### Ressources/Edit.cshtml
- [x] Pre-filled form
- [x] Hidden fields for dates and member
- [x] Disponible checkbox
- [x] Validation messages
- [x] Save and Cancel buttons

### Ressources/Pret.cshtml
- [x] Form to select member (from ViewBag.Membres)
- [x] Date return field
- [x] Confirm and Cancel buttons
- [x] Resource name displayed
- [x] Info message about dates

### Ressources/Retards.cshtml
- [x] Red danger banner
- [x] Table with overdue resources only
- [x] Columns: Nom, Membre, Date Prêt, Date Retour Prévue, Jours Retard
- [x] Days overdue as badge
- [x] Red row highlighting
- [x] Return button
- [x] Success message if none overdue

### Ressources/Historique.cshtml
- [x] Table with all loaned resources (DatePret != null)
- [x] Ordered by DatePret descending
- [x] Columns: Nom, Membre, Date Prêt, Date Retour Prévue, Date Retour Réelle, Duration, Statut
- [x] Badges for Retourné (green) / En cours (yellow)
- [x] Duration calculation in days
- [x] Info message if no history

---

## ? IMPLEMENTATION DETAILS

- [x] All views use asp-controller, asp-action, asp-for tag helpers
- [x] All views use @Html.DisplayNameFor and @Html.DisplayFor in lists
- [x] All POST actions check ModelState.IsValid
- [x] All successful POSTs use RedirectToAction (PRG pattern)
- [x] .Include() used for navigation properties
- [x] .ThenInclude() used for nested navigation properties
- [x] Null fields display "N/A" or "-" in views
- [x] [Display(Name = "...")] annotations in French on all properties
- [x] Archiver and Annuler work via GET links (no forms needed)
- [x] Bootstrap 5 CDN for styling
- [x] Bootstrap Icons CDN for icons
- [x] Responsive design
- [x] Migration comment in AppDbContext.cs

---

## ? BUILD STATUS
- [x] Project builds successfully
- [x] No compilation errors
- [x] All dependencies resolved
- [x] NuGet packages installed

---

## ?? NEXT STEPS

1. Open Package Manager Console
2. Run: `Add-Migration InitialCreate`
3. Run: `Update-Database`
4. Press F5 to run the application
5. Navigate to https://localhost:[port]
6. Start using the application!
