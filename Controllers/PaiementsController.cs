using ClubAdmin.Data;
using ClubAdmin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClubAdmin.Controllers
{
    public class PaiementsController : Controller
    {
        private readonly AppDbContext _context;

        public PaiementsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? recherche, StatutPaiement? statut, int? clubId)
        {
            var query = _context.Paiements
                .AsNoTracking()
                .Include(p => p.Membre)
                .Include(p => p.Club)
                .Include(p => p.Facture)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var term = recherche.Trim();
                query = query.Where(p =>
                    (p.Description != null && p.Description.Contains(term)) ||
                    (p.Membre != null && (p.Membre.Nom.Contains(term) || p.Membre.Prenom.Contains(term) || p.Membre.Email.Contains(term))));
            }

            if (statut.HasValue)
            {
                query = query.Where(p => p.Statut == statut.Value);
            }

            if (clubId.HasValue)
            {
                query = query.Where(p => p.ClubId == clubId.Value);
            }

            ViewBag.Recherche = recherche;
            ViewBag.Statut = statut;
            ViewBag.ClubId = clubId;
            await ChargerClubsAsync(clubId);

            var paiements = await query
                .OrderByDescending(p => p.DatePaiement)
                .ThenByDescending(p => p.PaiementId)
                .ToListAsync();

            return View(paiements);
        }

        public async Task<IActionResult> Impayes()
        {
            var paiements = await _context.Paiements
                .AsNoTracking()
                .Include(p => p.Membre)
                .Where(p => p.Statut == StatutPaiement.Impayé)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();

            return View(paiements);
        }

        public async Task<IActionResult> Create()
        {
            await ChargerMembresAsync();
            await ChargerClubsAsync();
            return View(new Paiement { DatePaiement = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PaiementId,Montant,DatePaiement,Statut,Description,MembreId,ClubId")] Paiement paiement)
        {
            if (paiement.DatePaiement == default)
            {
                paiement.DatePaiement = DateTime.Today;
            }

            if (!await _context.Membres.AnyAsync(m => m.MembreId == paiement.MembreId && !m.Archive))
            {
                ModelState.AddModelError(nameof(Paiement.MembreId), "Sélectionnez un membre actif.");
            }

            if (paiement.ClubId.HasValue && !await _context.Clubs.AnyAsync(c => c.ClubId == paiement.ClubId.Value && c.Actif))
            {
                ModelState.AddModelError(nameof(Paiement.ClubId), "Sélectionnez un club actif.");
            }

            if (ModelState.IsValid)
            {
                _context.Paiements.Add(paiement);
                await _context.SaveChangesAsync();

                if (paiement.Statut != StatutPaiement.Annulé)
                {
                    await CreerFactureSiAbsenteAsync(paiement);
                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = "Le paiement a été enregistré avec succès.";
                return RedirectToAction(nameof(Index));
            }

            await ChargerMembresAsync(paiement.MembreId);
            await ChargerClubsAsync(paiement.ClubId);
            return View(paiement);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var paiement = await _context.Paiements
                .Include(p => p.Facture)
                .FirstOrDefaultAsync(p => p.PaiementId == id);

            if (paiement == null)
            {
                return NotFound();
            }

            await ChargerMembresAsync(paiement.MembreId);
            await ChargerClubsAsync(paiement.ClubId);
            return View(paiement);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PaiementId,Montant,DatePaiement,Statut,Description,MembreId,ClubId")] Paiement paiement)
        {
            if (id != paiement.PaiementId)
            {
                return NotFound();
            }

            if (!await _context.Membres.AnyAsync(m => m.MembreId == paiement.MembreId))
            {
                ModelState.AddModelError(nameof(Paiement.MembreId), "Sélectionnez un membre valide.");
            }

            if (paiement.ClubId.HasValue && !await _context.Clubs.AnyAsync(c => c.ClubId == paiement.ClubId.Value))
            {
                ModelState.AddModelError(nameof(Paiement.ClubId), "Sélectionnez un club valide.");
            }

            if (ModelState.IsValid)
            {
                var existing = await _context.Paiements
                    .Include(p => p.Facture)
                    .FirstOrDefaultAsync(p => p.PaiementId == id);

                if (existing == null)
                {
                    return NotFound();
                }

                existing.Montant = paiement.Montant;
                existing.DatePaiement = paiement.DatePaiement == default ? DateTime.Today : paiement.DatePaiement;
                existing.Statut = paiement.Statut;
                existing.Description = paiement.Description;
                existing.MembreId = paiement.MembreId;
                existing.ClubId = paiement.ClubId;

                if (existing.Facture != null)
                {
                    existing.Facture.Montant = existing.Montant;
                }
                else if (existing.Statut != StatutPaiement.Annulé)
                {
                    await CreerFactureSiAbsenteAsync(existing);
                }

                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Le paiement a été mis à jour avec succès.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaiementExists(paiement.PaiementId))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            await ChargerMembresAsync(paiement.MembreId);
            await ChargerClubsAsync(paiement.ClubId);
            return View(paiement);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(int id)
        {
            var paiement = await _context.Paiements.FindAsync(id);
            if (paiement == null)
            {
                return NotFound();
            }

            paiement.Statut = StatutPaiement.Annulé;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Le paiement a été annulé avec succès.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarquerPaye(int id)
        {
            var paiement = await _context.Paiements
                .Include(p => p.Facture)
                .FirstOrDefaultAsync(p => p.PaiementId == id);

            if (paiement == null)
            {
                return NotFound();
            }

            paiement.Statut = StatutPaiement.Payé;
            if (paiement.Facture == null)
            {
                await CreerFactureSiAbsenteAsync(paiement);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Le paiement a été marqué comme payé avec succès.";
            return RedirectToAction(nameof(Index));
        }

        private async Task ChargerMembresAsync(int? selectedId = null)
        {
            var membres = await _context.Membres
                .AsNoTracking()
                .Where(m => !m.Archive || m.MembreId == selectedId)
                .OrderBy(m => m.Nom)
                .ThenBy(m => m.Prenom)
                .Select(m => new
                {
                    m.MembreId,
                    NomComplet = m.Nom + " " + m.Prenom
                })
                .ToListAsync();

            ViewBag.Membres = new SelectList(membres, "MembreId", "NomComplet", selectedId);
        }

        private async Task ChargerClubsAsync(int? selectedId = null)
        {
            var clubs = await _context.Clubs
                .AsNoTracking()
                .Where(c => c.Actif || c.ClubId == selectedId)
                .OrderBy(c => c.Nom)
                .ToListAsync();

            ViewBag.Clubs = new SelectList(clubs, "ClubId", "Nom", selectedId);
        }

        private async Task CreerFactureSiAbsenteAsync(Paiement paiement)
        {
            if (await _context.Factures.AnyAsync(f => f.PaiementId == paiement.PaiementId))
            {
                return;
            }

            _context.Factures.Add(new Facture
            {
                NumeroFacture = $"FAC-{paiement.PaiementId:D5}",
                DateGeneration = DateTime.Now,
                Montant = paiement.Montant,
                PaiementId = paiement.PaiementId
            });
        }

        private bool PaiementExists(int id)
        {
            return _context.Paiements.Any(e => e.PaiementId == id);
        }
    }
}
