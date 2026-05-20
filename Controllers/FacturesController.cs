using ClubAdmin.Data;
using ClubAdmin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClubAdmin.Controllers
{
    public class FacturesController : Controller
    {
        private readonly AppDbContext _context;

        public FacturesController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? recherche)
        {
            var query = _context.Factures
                .AsNoTracking()
                .Include(f => f.Paiement)
                .ThenInclude(p => p!.Membre)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var term = recherche.Trim();
                query = query.Where(f =>
                    f.NumeroFacture.Contains(term) ||
                    f.Paiement != null && f.Paiement.Membre != null &&
                    (f.Paiement.Membre.Nom.Contains(term) || f.Paiement.Membre.Prenom.Contains(term) || f.Paiement.Membre.Email.Contains(term)));
            }

            ViewBag.Recherche = recherche;

            var factures = await query
                .OrderByDescending(f => f.DateGeneration)
                .ThenByDescending(f => f.FactureId)
                .ToListAsync();

            return View(factures);
        }

        public async Task<IActionResult> Details(int id)
        {
            var facture = await _context.Factures
                .AsNoTracking()
                .Include(f => f.Paiement)
                .ThenInclude(p => p!.Membre)
                .FirstOrDefaultAsync(f => f.FactureId == id);

            if (facture == null)
            {
                return NotFound();
            }

            return View(facture);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Generer(int paiementId)
        {
            var paiement = await _context.Paiements
                .Include(p => p.Facture)
                .FirstOrDefaultAsync(p => p.PaiementId == paiementId);

            if (paiement == null)
            {
                return NotFound();
            }

            if (paiement.Facture != null)
            {
                TempData["Warning"] = "Une facture existe déjà pour ce paiement.";
                return RedirectToAction(nameof(Details), new { id = paiement.Facture.FactureId });
            }

            var facture = new Facture
            {
                NumeroFacture = $"FAC-{paiement.PaiementId:D5}",
                DateGeneration = DateTime.Now,
                Montant = paiement.Montant,
                PaiementId = paiement.PaiementId
            };

            _context.Factures.Add(facture);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"La facture {facture.NumeroFacture} a été générée avec succès.";
            return RedirectToAction(nameof(Details), new { id = facture.FactureId });
        }
    }
}
