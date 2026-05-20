using ClubAdmin.Data;
using ClubAdmin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClubAdmin.Controllers
{
    public class RessourcesController : Controller
    {
        private readonly AppDbContext _context;

        public RessourcesController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? recherche, string? statut, int? clubId)
        {
            var today = DateTime.Today;
            var query = _context.Ressources
                .AsNoTracking()
                .Include(r => r.Membre)
                .Include(r => r.Club)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var term = recherche.Trim();
                query = query.Where(r =>
                    r.Nom.Contains(term) ||
                    (r.Description != null && r.Description.Contains(term)) ||
                    (r.Membre != null && (r.Membre.Nom.Contains(term) || r.Membre.Prenom.Contains(term))));
            }

            query = statut switch
            {
                "disponible" => query.Where(r => r.Disponible),
                "empruntee" => query.Where(r => !r.Disponible),
                "retard" => query.Where(r => !r.Disponible && r.DateRetourPrevue.HasValue && r.DateRetourPrevue.Value.Date < today),
                _ => query
            };

            if (clubId.HasValue)
            {
                query = query.Where(r => r.ClubId == clubId.Value);
            }

            ViewBag.Recherche = recherche;
            ViewBag.Statut = statut;
            ViewBag.ClubId = clubId;
            await ChargerClubsAsync(clubId);

            var ressources = await query
                .OrderBy(r => r.Nom)
                .ToListAsync();

            return View(ressources);
        }

        public async Task<IActionResult> Create()
        {
            await ChargerClubsAsync();
            return View(new Ressource { Disponible = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RessourceId,Nom,Description,ClubId")] Ressource ressource)
        {
            ressource.Disponible = true;

            if (ressource.ClubId.HasValue && !await _context.Clubs.AnyAsync(c => c.ClubId == ressource.ClubId.Value && c.Actif))
            {
                ModelState.AddModelError(nameof(Ressource.ClubId), "Sélectionnez un club actif.");
            }

            if (ModelState.IsValid)
            {
                _context.Ressources.Add(ressource);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"La ressource {ressource.Nom} a été créée avec succès.";
                return RedirectToAction(nameof(Index));
            }

            await ChargerClubsAsync(ressource.ClubId);
            return View(ressource);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ressource = await _context.Ressources.FindAsync(id);
            if (ressource == null)
            {
                return NotFound();
            }

            await ChargerClubsAsync(ressource.ClubId);
            return View(ressource);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RessourceId,Nom,Description,ClubId")] Ressource ressource)
        {
            if (id != ressource.RessourceId)
            {
                return NotFound();
            }

            if (ressource.ClubId.HasValue && !await _context.Clubs.AnyAsync(c => c.ClubId == ressource.ClubId.Value))
            {
                ModelState.AddModelError(nameof(Ressource.ClubId), "Sélectionnez un club valide.");
            }

            if (ModelState.IsValid)
            {
                var existing = await _context.Ressources.FindAsync(id);
                if (existing == null)
                {
                    return NotFound();
                }

                existing.Nom = ressource.Nom;
                existing.Description = ressource.Description;
                existing.ClubId = ressource.ClubId;

                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"La ressource {existing.Nom} a été mise à jour avec succès.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RessourceExists(ressource.RessourceId))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            await ChargerClubsAsync(ressource.ClubId);
            return View(ressource);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ressource = await _context.Ressources.FindAsync(id);
            if (ressource == null)
            {
                return NotFound();
            }

            if (!ressource.Disponible)
            {
                TempData["Warning"] = "Une ressource empruntée ne peut pas être supprimée.";
                return RedirectToAction(nameof(Index));
            }

            _context.Ressources.Remove(ressource);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"La ressource {ressource.Nom} a été supprimée avec succès.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Pret(int id)
        {
            var ressource = await _context.Ressources
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RessourceId == id);

            if (ressource == null || !ressource.Disponible)
            {
                return NotFound();
            }

            await ChargerMembresAsync();
            ViewBag.DateRetourPrevue = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd");

            return View(ressource);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pret(int id, int membreId, DateTime dateRetourPrevue)
        {
            var ressource = await _context.Ressources.FindAsync(id);
            if (ressource == null || !ressource.Disponible)
            {
                return NotFound();
            }

            if (!await _context.Membres.AnyAsync(m => m.MembreId == membreId && !m.Archive))
            {
                ModelState.AddModelError(nameof(membreId), "Sélectionnez un membre actif.");
            }

            if (dateRetourPrevue.Date <= DateTime.Today)
            {
                ModelState.AddModelError(nameof(dateRetourPrevue), "La date de retour prévue doit être postérieure à aujourd'hui.");
            }

            if (!ModelState.IsValid)
            {
                await ChargerMembresAsync(membreId);
                ViewBag.DateRetourPrevue = dateRetourPrevue == default
                    ? DateTime.Today.AddDays(7).ToString("yyyy-MM-dd")
                    : dateRetourPrevue.ToString("yyyy-MM-dd");

                return View(ressource);
            }

            ressource.Disponible = false;
            ressource.DatePret = DateTime.Today;
            ressource.DateRetourPrevue = dateRetourPrevue.Date;
            ressource.DateRetourReelle = null;
            ressource.MembreId = membreId;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"La ressource {ressource.Nom} a été prêtée avec succès.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Retour(int id)
        {
            var ressource = await _context.Ressources.FindAsync(id);
            if (ressource == null)
            {
                return NotFound();
            }

            if (ressource.Disponible)
            {
                TempData["Warning"] = "Cette ressource est déjà disponible.";
                return RedirectToAction(nameof(Index));
            }

            ressource.Disponible = true;
            ressource.DateRetourReelle = DateTime.Today;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le retour de la ressource {ressource.Nom} a été enregistré avec succès.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Retards()
        {
            var today = DateTime.Today;
            var ressources = await _context.Ressources
                .AsNoTracking()
                .Include(r => r.Membre)
                .Include(r => r.Club)
                .Where(r => !r.Disponible && r.DateRetourPrevue.HasValue && r.DateRetourPrevue.Value.Date < today)
                .OrderBy(r => r.DateRetourPrevue)
                .ToListAsync();

            return View(ressources);
        }

        public async Task<IActionResult> Historique()
        {
            var ressources = await _context.Ressources
                .AsNoTracking()
                .Include(r => r.Membre)
                .Include(r => r.Club)
                .Where(r => r.DatePret.HasValue)
                .OrderByDescending(r => r.DatePret)
                .ToListAsync();

            return View(ressources);
        }

        private async Task ChargerMembresAsync(int? selectedId = null)
        {
            var membres = await _context.Membres
                .AsNoTracking()
                .Where(m => !m.Archive)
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
            ViewBag.ClubPills = clubs.Where(c => c.Actif).ToList();
        }

        private bool RessourceExists(int id)
        {
            return _context.Ressources.Any(e => e.RessourceId == id);
        }
    }
}
