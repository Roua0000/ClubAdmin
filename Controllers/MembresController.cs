using ClubAdmin.Data;
using ClubAdmin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClubAdmin.Controllers
{
    public class MembresController : Controller
    {
        private readonly AppDbContext _context;

        public MembresController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? recherche, bool? archive, int? clubId)
        {
            var membres = _context.Membres
                .Include(m => m.MembreClubs)
                    .ThenInclude(mc => mc.Club)
                .AsQueryable();

            if (!string.IsNullOrEmpty(recherche))
                membres = membres.Where(m =>
                    m.Nom.Contains(recherche) ||
                    m.Prenom.Contains(recherche) ||
                    m.Email.Contains(recherche));

            if (archive.HasValue)
                membres = membres.Where(m => m.Archive == archive.Value);
            else
                membres = membres.Where(m => !m.Archive);

            if (clubId.HasValue && clubId.Value > 0)
                membres = membres.Where(m =>
                    m.MembreClubs.Any(mc => mc.ClubId == clubId.Value && mc.Actif));

            var clubs = _context.Clubs
                .Where(c => c.Actif)
                .OrderBy(c => c.Nom)
                .ToList();

            ViewBag.Clubs = new SelectList(clubs, "ClubId", "Nom", clubId);
            ViewBag.ClubFiltre = clubId.HasValue && clubId.Value > 0
                ? clubs.FirstOrDefault(c => c.ClubId == clubId.Value)
                : null;
            ViewBag.ClubId = clubId;
            ViewBag.Recherche = recherche;
            ViewBag.Archive = archive;
            return View(membres
                .OrderBy(m => m.Nom)
                .ThenBy(m => m.Prenom)
                .ToList());
        }

        public async Task<IActionResult> Details(int id)
        {
            var membre = await _context.Membres
                .AsNoTracking()
                .Include(m => m.Paiements)
                    .ThenInclude(p => p.Club)
                .Include(m => m.Ressources)
                    .ThenInclude(r => r.Club)
                .Include(m => m.MembreClubs)
                    .ThenInclude(mc => mc.Club)
                .FirstOrDefaultAsync(m => m.MembreId == id);

            if (membre == null)
            {
                return NotFound();
            }

            return View(membre);
        }

        public IActionResult Create()
        {
            return View(new Membre { DateInscription = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MembreId,Nom,Prenom,Email,Telephone,DateInscription,Archive")] Membre membre)
        {
            if (membre.DateInscription == default)
            {
                membre.DateInscription = DateTime.Today;
            }

            if (ModelState.IsValid)
            {
                _context.Membres.Add(membre);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Le membre {membre.Prenom} {membre.Nom} a été créé avec succès.";
                return RedirectToAction(nameof(Index));
            }

            return View(membre);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var membre = await _context.Membres.FindAsync(id);
            if (membre == null)
            {
                return NotFound();
            }

            return View(membre);
        }

        public async Task<IActionResult> AssignerClub(int id)
        {
            var membre = await _context.Membres
                .Include(m => m.MembreClubs)
                    .ThenInclude(mc => mc.Club)
                .FirstOrDefaultAsync(m => m.MembreId == id);

            if (membre == null)
            {
                return NotFound();
            }

            var clubsDejaInscrits = membre.MembreClubs
                .Where(mc => mc.Actif)
                .Select(mc => mc.ClubId)
                .ToList();

            var clubsDisponibles = await _context.Clubs
                .Where(c => c.Actif && !clubsDejaInscrits.Contains(c.ClubId))
                .OrderBy(c => c.Nom)
                .ToListAsync();

            ViewBag.ClubsDisponibles = new SelectList(clubsDisponibles, "ClubId", "Nom");
            ViewBag.ClubsDisponiblesCount = clubsDisponibles.Count;
            ViewBag.ClubsActuels = membre.MembreClubs
                .Where(mc => mc.Actif)
                .OrderBy(mc => mc.Club.Nom)
                .ToList();

            return View(membre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignerClub(int membreId, int clubId)
        {
            var membre = await _context.Membres.FindAsync(membreId);
            if (membre == null)
            {
                return NotFound();
            }

            var clubExiste = await _context.Clubs.AnyAsync(c => c.ClubId == clubId && c.Actif);
            if (!clubExiste)
            {
                TempData["Success"] = "Aucun club actif n'a été sélectionné.";
                return RedirectToAction(nameof(AssignerClub), new { id = membreId });
            }

            var membreClub = await _context.MembreClubs
                .FirstOrDefaultAsync(mc => mc.MembreId == membreId && mc.ClubId == clubId);

            if (membreClub == null)
            {
                membreClub = new MembreClub
                {
                    MembreId = membreId,
                    ClubId = clubId,
                    DateAdhesion = DateTime.Now,
                    Actif = true
                };
                _context.MembreClubs.Add(membreClub);
            }
            else
            {
                membreClub.DateAdhesion = DateTime.Now;
                membreClub.Actif = true;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Membre ajouté au club avec succès.";
            return RedirectToAction(nameof(AssignerClub), new { id = membreId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RetirerClub(int membreId, int clubId)
        {
            var membreClub = await _context.MembreClubs
                .FirstOrDefaultAsync(x => x.MembreId == membreId && x.ClubId == clubId && x.Actif);

            if (membreClub != null)
            {
                membreClub.Actif = false;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Membre retiré du club.";
            }
            else
            {
                TempData["Success"] = "Aucune affectation active à retirer.";
            }

            return RedirectToAction(nameof(AssignerClub), new { id = membreId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MembreId,Nom,Prenom,Email,Telephone,DateInscription,Archive")] Membre membre)
        {
            if (id != membre.MembreId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Membres.Update(membre);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Le membre {membre.Prenom} {membre.Nom} a été mis à jour avec succès.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MembreExists(membre.MembreId))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(membre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Archiver(int id)
        {
            var membre = await _context.Membres.FindAsync(id);
            if (membre == null)
            {
                return NotFound();
            }

            membre.Archive = true;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le membre {membre.Prenom} {membre.Nom} a été archivé avec succès.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restaurer(int id)
        {
            var membre = await _context.Membres.FindAsync(id);
            if (membre == null)
            {
                return NotFound();
            }

            membre.Archive = false;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le membre {membre.Prenom} {membre.Nom} a été restauré avec succès.";
            return RedirectToAction(nameof(Index), new { archive = true });
        }

        private bool MembreExists(int id)
        {
            return _context.Membres.Any(e => e.MembreId == id);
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
    }
}
