# ClubManager - Feature Overview

## ?? Dashboard
The homepage displays four key metrics:
- **Membres Actifs** - Count of non-archived members
- **Paiements Impayés** - Count of unpaid payments awaiting attention
- **Ressources Totales** - Total number of resources in the system
- **Ressources en Retard** - Count of resources not yet returned past their due date

Each card links to the relevant management section.

---

## ?? Members Management

### Features
- **Create Members** - Add new club members with name, email, phone
- **View Details** - See complete member profile including:
  - All payments made
  - All resources borrowed
  - Status of resources (overdue highlighted in red)
- **Edit Members** - Update member information
- **Archive Members** - Soft-delete members (they remain in database but marked inactive)
- **Search & Filter** - Find members by name, email, or filter by archive status

### Member Status
- **Active** - Green badge, can borrow resources and make payments
- **Archived** - Gray badge, typically no longer a member

---

## ?? Payments Management

### Features
- **Record Payments** - Track all club member payments with:
  - Amount
  - Payment date
  - Description/notes
  - Status (Payé/Impayé/Annulé)
  - Automatic invoice generation

- **View All Payments** - Sorted by most recent date first

- **View Unpaid Payments** - Dedicated page showing only outstanding payments with:
  - Warning banner at top
  - All unpaid payment details
  - Quick actions to correct or cancel

- **Edit Payments** - Correct payment details or change status

- **Cancel Payments** - Mark payment as cancelled without deleting

### Payment Statuses
- **Payé (Paid)** - Green badge
- **Impayé (Unpaid)** - Red badge  
- **Annulé (Cancelled)** - Gray badge

### Automatic Invoice
When a payment is created, an invoice is automatically generated with:
- Invoice number format: FAC-[5-digit ID]
- Payment amount
- Generation date
- Link to the associated payment

---

## ?? Invoice Management

### Features
- **View All Invoices** - Complete list of all generated invoices
- **Search Invoices** - Find by invoice number or member name
- **View Invoice Details** - Professional printable invoice showing:
  - Club information (header)
  - Invoice number
  - Bill-to member information
  - Amount and due date
  - Footer notes
  - Print button

### Printing
- Click the Print button to open browser print dialog
- All buttons automatically hide when printing
- Professional A4-friendly layout
- Can be printed to PDF or physical printer

---

## ?? Resources Management

### Resource Status
- **Disponible (Available)** - Green badge, can be loaned out
- **Empruntée (Borrowed)** - Yellow badge, currently with a member

### Features

#### View Resources
- Complete list of all club resources
- Shows availability status
- Shows who has borrowed each resource
- Shows important dates:
  - Date de prêt (Loan date)
  - Date de retour prévue (Expected return date)
  - Date de retour réelle (Actual return date)

#### Create Resources
- Add new items to the club's resource inventory
- Set name and description
- Marked as available by default

#### Edit Resources
- Update resource information
- Change availability status

#### Delete Resources
- Permanently remove resources from inventory
- Confirmation required

#### Lend Resources (Prêt)
- Select member to borrow resource
- Set expected return date
- Automatically records:
  - Loan date (current date)
  - Member assignment
  - Availability status changes to "Borrowed"

#### Return Resources (Retour)
- Mark resource as returned
- Automatically records:
  - Actual return date (current date)
  - Availability status changes to "Available"
  - Member assignment removed

#### Overdue Resources (Retards)
- View resources not yet returned past their due date
- Shows days overdue in red badge
- Red row highlighting
- Quick return button
- Warning banner at top

#### Loan History (Historique)
- Complete history of all loaned resources
- Shows all lending details including:
  - Resource name
  - Member who borrowed it
  - Loan date
  - Expected return date
  - Actual return date
  - Total duration in days
  - Status (Returned vs. In Progress)
- Sorted by loan date (newest first)
- No limit on time period - shows all historical loans

---

## ?? Search & Filter

### Members
- Search by name, first name, or email
- Filter by active/archived status

### Payments
- All payments displayed chronologically
- Separate page for unpaid payments only

### Invoices
- Search by invoice number
- Search by member name

### Resources
- Full list always shown
- Filter options available via dedicated pages (Retards, Historique)

---

## ?? User Interface

### Design
- Clean, modern Bootstrap 5 interface
- Professional dark navigation bar
- Color-coded status badges
- Responsive design (works on desktop, tablet, mobile)
- Icons for quick visual identification

### Navigation
- Top navigation bar with easy access to all sections
- Quick links in cards and tables
- Breadcrumb-style navigation
- Back buttons throughout

---

## ? Key Highlights

1. **Automatic Invoice Generation** - No manual invoice creation needed
2. **Overdue Tracking** - Easy visibility of late returns
3. **Complete Loan History** - Never lose track of what was borrowed
4. **Soft Deletion** - Archive members instead of deleting
5. **Status Tracking** - Color-coded indicators for quick understanding
6. **Printable Invoices** - Professional PDF-ready format
7. **Search & Filter** - Find information quickly
8. **Mobile Friendly** - Works on all devices

---

## ?? Getting Started

1. **Database Setup** - Follow DATABASE_SETUP.md for initial migration
2. **Add Members** - Create some test members
3. **Create Resources** - Add club resources to inventory
4. **Record Payments** - Invoice automatically generated
5. **Loan Resources** - Lend items to members
6. **Track Returns** - Monitor overdue items
7. **View Reports** - Check dashboard and history

---

## ?? Pages Summary

| Page | URL | Purpose |
|------|-----|---------|
| Dashboard | / | View key metrics |
| Members | /Membres | Manage all members |
| Member Details | /Membres/Details/1 | View member profile |
| New Member | /Membres/Create | Add member |
| Edit Member | /Membres/Edit/1 | Update member |
| Payments | /Paiements | View all payments |
| Unpaid | /Paiements/Impayes | View unpaid only |
| New Payment | /Paiements/Create | Record payment |
| Edit Payment | /Paiements/Edit/1 | Update payment |
| Invoices | /Factures | View all invoices |
| Invoice Detail | /Factures/Details/1 | View/print invoice |
| Resources | /Ressources | Manage resources |
| New Resource | /Ressources/Create | Add resource |
| Edit Resource | /Ressources/Edit/1 | Update resource |
| Loan Resource | /Ressources/Pret/1 | Lend resource |
| Overdue | /Ressources/Retards | View late returns |
| History | /Ressources/Historique | View loan history |
