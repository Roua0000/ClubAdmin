using System.Diagnostics;
using ClubAdmin.Data;
using ClubAdmin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClubAdmin.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;

            var model = new DashboardViewModel
            {
                TotalMembresActifs = await _context.Membres.CountAsync(m => !m.Archive),
                TotalMembresArchives = await _context.Membres.CountAsync(m => m.Archive),
                TotalPaiements = await _context.Paiements.CountAsync(),
                TotalPaiementsImpayes = await _context.Paiements.CountAsync(p => p.Statut == StatutPaiement.Impayé),
                TotalFactures = await _context.Factures.CountAsync(),
                TotalRessources = await _context.Ressources.CountAsync(),
                TotalRessourcesDisponibles = await _context.Ressources.CountAsync(r => r.Disponible),
                TotalRessourcesEmpruntees = await _context.Ressources.CountAsync(r => !r.Disponible),
                TotalRessourcesEnRetard = await _context.Ressources.CountAsync(r =>
                    !r.Disponible && r.DateRetourPrevue.HasValue && r.DateRetourPrevue.Value.Date < today),
                RecettesPayees = await _context.Paiements
                    .Where(p => p.Statut == StatutPaiement.Payé)
                    .SumAsync(p => (decimal?)p.Montant) ?? 0m,
                DerniersMembres = await _context.Membres
                    .AsNoTracking()
                    .Where(m => !m.Archive)
                    .OrderByDescending(m => m.DateInscription)
                    .ThenByDescending(m => m.MembreId)
                    .Take(6)
                    .ToListAsync(),
                DerniersImpayes = await _context.Paiements
                    .AsNoTracking()
                    .Include(p => p.Membre)
                    .Where(p => p.Statut == StatutPaiement.Impayé)
                    .OrderByDescending(p => p.DatePaiement)
                    .ThenByDescending(p => p.PaiementId)
                    .Take(6)
                    .ToListAsync(),
                DerniersPaiements = await _context.Paiements
                    .AsNoTracking()
                    .Include(p => p.Membre)
                    .OrderByDescending(p => p.DatePaiement)
                    .ThenByDescending(p => p.PaiementId)
                    .Take(6)
                    .ToListAsync(),
                RessourcesEnRetard = await _context.Ressources
                    .AsNoTracking()
                    .Include(r => r.Membre)
                    .Where(r => !r.Disponible && r.DateRetourPrevue.HasValue && r.DateRetourPrevue.Value.Date < today)
                    .OrderBy(r => r.DateRetourPrevue)
                    .Take(6)
                    .ToListAsync()
            };

            var sixMoisAvant = DateTime.Now.AddMonths(-6);

            ViewBag.ClubsCA = await _context.Clubs
                .Where(c => c.Actif)
                .Select(c => new
                {
                    Nom = c.Nom,
                    Couleur = c.Couleur,
                    ChiffreAffaires = _context.Paiements
                        .Where(p => p.ClubId == c.ClubId && p.Statut == StatutPaiement.Payé)
                        .Sum(p => (decimal?)p.Montant) ?? 0m
                })
                .OrderByDescending(c => c.ChiffreAffaires)
                .ToListAsync();

            ViewBag.EvolutionMensuelle = await _context.Paiements
                .Where(p => p.Statut == StatutPaiement.Payé
                         && p.DatePaiement >= sixMoisAvant)
                .GroupBy(p => new { p.DatePaiement.Year, p.DatePaiement.Month })
                .Select(g => new
                {
                    Annee = g.Key.Year,
                    Mois = g.Key.Month,
                    Total = g.Sum(p => p.Montant)
                })
                .OrderBy(g => g.Annee).ThenBy(g => g.Mois)
                .ToListAsync();

            ViewBag.MembresParClub = await _context.Clubs
                .Where(c => c.Actif)
                .Select(c => new
                {
                    Nom = c.Nom,
                    Couleur = c.Couleur,
                    MembresActifs = c.MembreClubs.Count(mc => mc.Actif)
                })
                .ToListAsync();

            ViewBag.StatutsPaiements = new
            {
                Paye = await _context.Paiements.CountAsync(p => p.Statut == StatutPaiement.Payé),
                Impaye = await _context.Paiements.CountAsync(p => p.Statut == StatutPaiement.Impayé),
                Annule = await _context.Paiements.CountAsync(p => p.Statut == StatutPaiement.Annulé)
            };

            var caMensuelRows = await _context.Paiements
                .Where(p => p.ClubId.HasValue
                         && p.Statut == StatutPaiement.Payé
                         && p.DatePaiement >= sixMoisAvant)
                .GroupBy(p => new { ClubId = p.ClubId!.Value, p.DatePaiement.Year, p.DatePaiement.Month })
                .Select(g => new
                {
                    g.Key.ClubId,
                    Annee = g.Key.Year,
                    Mois = g.Key.Month,
                    Total = g.Sum(p => p.Montant)
                })
                .ToListAsync();

            var clubsActifs = await _context.Clubs
                .Where(c => c.Actif)
                .Select(c => new
                {
                    c.ClubId,
                    c.Nom,
                    c.Couleur
                })
                .ToListAsync();

            ViewBag.CAMensuelParClub = clubsActifs
                .Select(c => new
                {
                    Nom = c.Nom,
                    Couleur = c.Couleur,
                    Mensuel = caMensuelRows
                        .Where(p => p.ClubId == c.ClubId)
                        .OrderBy(p => p.Annee).ThenBy(p => p.Mois)
                        .Select(p => new
                        {
                            p.Annee,
                            p.Mois,
                            p.Total
                        })
                        .ToList()
                })
                .ToList();

            ViewBag.ClubsStats = await ChargerClubsStatsAsync();
            ViewBag.TotalClubs = await _context.Clubs.CountAsync(c => c.Actif);

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private async Task<List<DashboardClubStatsViewModel>> ChargerClubsStatsAsync()
        {
            var clubs = await _context.Clubs
                .AsNoTracking()
                .Include(c => c.MembreClubs)
                    .ThenInclude(mc => mc.Membre)
                .Include(c => c.Ressources)
                .Where(c => c.Actif)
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

            return clubs.Select(club => new DashboardClubStatsViewModel
            {
                ClubId = club.ClubId,
                Nom = club.Nom,
                Couleur = club.Couleur,
                MembresActifs = club.MembreClubs.Count(mc => mc.Actif && !mc.Membre.Archive),
                ChiffreAffaires = paiementStats.TryGetValue(club.ClubId, out var stats) ? stats.ChiffreAffaires : 0m,
                Impayes = paiementStats.TryGetValue(club.ClubId, out stats) ? stats.Impayes : 0,
                RessourcesCount = club.Ressources.Count
            }).ToList();
        }
    }
}
