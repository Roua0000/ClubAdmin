using System.Globalization;
using ClubAdmin.Data;
using ClubAdmin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClubAdmin.Controllers
{
    public class ClubsController : Controller
    {
        private readonly AppDbContext _context;

        public ClubsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var clubs = await _context.Clubs
                .AsNoTracking()
                .Include(c => c.MembreClubs)
                    .ThenInclude(mc => mc.Membre)
                .Include(c => c.Ressources)
                .OrderBy(c => c.Nom)
                .ToListAsync();

            var paiementStats = await _context.Paiements
                .AsNoTracking()
                .Where(p => p.ClubId.HasValue)
                .GroupBy(p => p.ClubId!.Value)
                .Select(g => new
                {
                    ClubId = g.Key,
                    ChiffreAffaires = g.Where(p => p.Statut == StatutPaiement.Payé).Sum(p => (decimal?)p.Montant) ?? 0m,
                    Impayes = g.Count(p => p.Statut == StatutPaiement.Impayé)
                })
                .ToDictionaryAsync(x => x.ClubId);

            var model = clubs.Select(club => new ClubIndexViewModel
            {
                Club = club,
                MembresActifs = club.MembreClubs.Count(mc => mc.Actif && !mc.Membre.Archive),
                ChiffreAffaires = paiementStats.TryGetValue(club.ClubId, out var stats) ? stats.ChiffreAffaires : 0m,
                Impayes = paiementStats.TryGetValue(club.ClubId, out stats) ? stats.Impayes : 0,
                RessourcesCount = club.Ressources.Count
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var club = await _context.Clubs
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.ClubId == id);

            if (club == null)
            {
                return NotFound();
            }

            var membreClubs = await _context.MembreClubs
                .AsNoTracking()
                .Include(mc => mc.Membre)
                .Where(mc => mc.ClubId == id)
                .OrderByDescending(mc => mc.Actif)
                .ThenByDescending(mc => mc.DateAdhesion)
                .ToListAsync();

            var ressources = await _context.Ressources
                .AsNoTracking()
                .Include(r => r.Membre)
                .Include(r => r.Club)
                .Where(r => r.ClubId == id)
                .OrderBy(r => r.Nom)
                .ToListAsync();

            var paiements = await _context.Paiements
                .AsNoTracking()
                .Include(p => p.Membre)
                .Include(p => p.Club)
                .Include(p => p.Facture)
                .Where(p => p.ClubId == id)
                .OrderByDescending(p => p.DatePaiement)
                .ThenByDescending(p => p.PaiementId)
                .ToListAsync();

            await ChargerMembresDisponiblesAsync(id, membreClubs);

            var model = new ClubDetailsViewModel
            {
                Club = club,
                MembreClubs = membreClubs,
                Ressources = ressources,
                Paiements = paiements,
                MembresActifs = membreClubs.Count(mc => mc.Actif && !mc.Membre.Archive),
                ChiffreAffaires = paiements.Where(p => p.Statut == StatutPaiement.Payé).Sum(p => p.Montant),
                Impayes = paiements.Count(p => p.Statut == StatutPaiement.Impayé),
                RessourcesCount = ressources.Count,
                TotalPaiements = paiements.Count
            };

            return View(model);
        }

        public IActionResult Create()
        {
            return View(new Club { Couleur = "#185FA5", Actif = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClubId,Nom,Description,Couleur,Actif")] Club club)
        {
            if (string.IsNullOrWhiteSpace(club.Couleur))
            {
                club.Couleur = "#185FA5";
            }

            if (ModelState.IsValid)
            {
                _context.Clubs.Add(club);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Le club {club.Nom} a été créé avec succès.";
                return RedirectToAction(nameof(Index));
            }

            return View(club);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var club = await _context.Clubs.FindAsync(id);
            if (club == null)
            {
                return NotFound();
            }

            return View(club);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClubId,Nom,Description,Couleur,Actif")] Club club)
        {
            if (id != club.ClubId)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(club.Couleur))
            {
                club.Couleur = "#185FA5";
            }

            if (ModelState.IsValid)
            {
                var existing = await _context.Clubs.FindAsync(id);
                if (existing == null)
                {
                    return NotFound();
                }

                existing.Nom = club.Nom;
                existing.Description = club.Description;
                existing.Couleur = club.Couleur;
                existing.Actif = club.Actif;

                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Le club {existing.Nom} a été mis à jour avec succès.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClubExists(club.ClubId))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(club);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var club = await _context.Clubs.FindAsync(id);
            if (club == null)
            {
                return NotFound();
            }

            club.Actif = false;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le club {club.Nom} a été désactivé avec succès.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMembre(int clubId, int membreId)
        {
            if (!await _context.Clubs.AnyAsync(c => c.ClubId == clubId && c.Actif))
            {
                ModelState.AddModelError(nameof(clubId), "Sélectionnez un club actif.");
            }

            if (!await _context.Membres.AnyAsync(m => m.MembreId == membreId && !m.Archive))
            {
                ModelState.AddModelError(nameof(membreId), "Sélectionnez un membre actif.");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Le membre n'a pas pu être ajouté au club.";
                return RedirectToAction(nameof(Details), new { id = clubId });
            }

            var existing = await _context.MembreClubs
                .FirstOrDefaultAsync(mc => mc.ClubId == clubId && mc.MembreId == membreId);

            if (existing == null)
            {
                _context.MembreClubs.Add(new MembreClub
                {
                    ClubId = clubId,
                    MembreId = membreId,
                    DateAdhesion = DateTime.Today,
                    Actif = true
                });
            }
            else
            {
                existing.Actif = true;
                existing.DateAdhesion = DateTime.Today;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Le membre a été ajouté au club avec succès.";
            return RedirectToAction(nameof(Details), new { id = clubId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveMembre(int clubId, int membreId)
        {
            var membreClub = await _context.MembreClubs
                .Include(mc => mc.Membre)
                .FirstOrDefaultAsync(mc => mc.ClubId == clubId && mc.MembreId == membreId && mc.Actif);

            if (membreClub == null)
            {
                ModelState.AddModelError(nameof(membreId), "Ce membre actif n'a pas été trouvé dans le club.");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Le membre n'a pas pu être retiré du club.";
                return RedirectToAction(nameof(Details), new { id = clubId });
            }

            membreClub!.Actif = false;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le membre {membreClub.Membre.Prenom} {membreClub.Membre.Nom} a été retiré du club avec succès.";
            return RedirectToAction(nameof(Details), new { id = clubId });
        }

        public async Task<IActionResult> Statistiques(int id)
        {
            var club = await _context.Clubs
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.ClubId == id);

            if (club == null)
            {
                return NotFound();
            }

            var firstMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
            var culture = CultureInfo.GetCultureInfo("fr-FR");

            var monthlyRows = await _context.Paiements
                .AsNoTracking()
                .Where(p => p.ClubId == id && p.Statut == StatutPaiement.Payé && p.DatePaiement >= firstMonth)
                .GroupBy(p => new { p.DatePaiement.Year, p.DatePaiement.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Montant = g.Sum(p => p.Montant)
                })
                .ToListAsync();

            var monthlyRevenue = Enumerable.Range(0, 6)
                .Select(offset => firstMonth.AddMonths(offset))
                .Select(month =>
                {
                    var row = monthlyRows.FirstOrDefault(r => r.Year == month.Year && r.Month == month.Month);
                    return new ClubMonthlyRevenueViewModel
                    {
                        Label = culture.TextInfo.ToTitleCase(month.ToString("MMM yyyy", culture)),
                        Montant = row?.Montant ?? 0m
                    };
                })
                .ToList();

            var statusRows = await _context.Paiements
                .AsNoTracking()
                .Where(p => p.ClubId == id)
                .GroupBy(p => p.Statut)
                .Select(g => new { Statut = g.Key, Count = g.Count() })
                .ToListAsync();

            var statusBreakdown = new List<ClubPaymentStatusViewModel>
            {
                new() { Statut = "Payé", Count = statusRows.FirstOrDefault(s => s.Statut == StatutPaiement.Payé)?.Count ?? 0 },
                new() { Statut = "Impayé", Count = statusRows.FirstOrDefault(s => s.Statut == StatutPaiement.Impayé)?.Count ?? 0 },
                new() { Statut = "Annulé", Count = statusRows.FirstOrDefault(s => s.Statut == StatutPaiement.Annulé)?.Count ?? 0 }
            };

            var membreClubs = await _context.MembreClubs
                .AsNoTracking()
                .Include(mc => mc.Membre)
                .Where(mc => mc.ClubId == id)
                .OrderByDescending(mc => mc.Actif)
                .ThenBy(mc => mc.Membre.Nom)
                .ThenBy(mc => mc.Membre.Prenom)
                .ToListAsync();

            var paiements = await _context.Paiements
                .AsNoTracking()
                .Where(p => p.ClubId == id)
                .ToListAsync();

            var memberPaymentTotals = membreClubs.Select(mc =>
            {
                var memberPayments = paiements.Where(p => p.MembreId == mc.MembreId).ToList();
                return new ClubMemberPaymentTotalViewModel
                {
                    MembreId = mc.MembreId,
                    NomComplet = $"{mc.Membre.Prenom} {mc.Membre.Nom}",
                    DateAdhesion = mc.DateAdhesion,
                    Actif = mc.Actif,
                    TotalPaiements = memberPayments.Count,
                    TotalImpayes = memberPayments.Count(p => p.Statut == StatutPaiement.Impayé),
                    TotalPaye = memberPayments.Where(p => p.Statut == StatutPaiement.Payé).Sum(p => p.Montant)
                };
            }).ToList();

            var resourceLoans = await _context.Ressources
                .AsNoTracking()
                .Include(r => r.Membre)
                .Where(r => r.ClubId == id)
                .OrderBy(r => r.Nom)
                .Select(r => new ClubResourceLoanViewModel
                {
                    RessourceId = r.RessourceId,
                    Nom = r.Nom,
                    MembreNom = r.Membre == null ? null : r.Membre.Prenom + " " + r.Membre.Nom,
                    Disponible = r.Disponible,
                    DatePret = r.DatePret,
                    DateRetourPrevue = r.DateRetourPrevue,
                    DateRetourReelle = r.DateRetourReelle
                })
                .ToListAsync();

            var model = new ClubStatistiquesViewModel
            {
                Club = club,
                TotalMembres = membreClubs.Count,
                MembresActifs = membreClubs.Count(mc => mc.Actif && !mc.Membre.Archive),
                ChiffreAffaires = paiements.Where(p => p.Statut == StatutPaiement.Payé).Sum(p => p.Montant),
                Impayes = paiements.Count(p => p.Statut == StatutPaiement.Impayé),
                RessourcesCount = resourceLoans.Count,
                MonthlyRevenue = monthlyRevenue,
                PaymentStatusBreakdown = statusBreakdown,
                MemberPaymentTotals = memberPaymentTotals,
                ResourceLoans = resourceLoans
            };

            return View(model);
        }

        private async Task ChargerMembresDisponiblesAsync(int clubId, IEnumerable<MembreClub> membreClubs)
        {
            var activeMemberIds = membreClubs
                .Where(mc => mc.Actif)
                .Select(mc => mc.MembreId)
                .ToHashSet();

            var membres = await _context.Membres
                .AsNoTracking()
                .Where(m => !m.Archive && !activeMemberIds.Contains(m.MembreId))
                .OrderBy(m => m.Nom)
                .ThenBy(m => m.Prenom)
                .Select(m => new
                {
                    m.MembreId,
                    NomComplet = m.Nom + " " + m.Prenom
                })
                .ToListAsync();

            ViewBag.MembresDisponibles = new SelectList(membres, "MembreId", "NomComplet");
            ViewBag.ClubId = clubId;
        }

        private bool ClubExists(int id)
        {
            return _context.Clubs.Any(e => e.ClubId == id);
        }
    }
}
