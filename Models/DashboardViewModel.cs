namespace ClubAdmin.Models
{
    public class DashboardViewModel
    {
        public int TotalMembresActifs { get; set; }
        public int TotalMembresArchives { get; set; }
        public int TotalPaiements { get; set; }
        public int TotalPaiementsImpayes { get; set; }
        public int TotalFactures { get; set; }
        public int TotalRessources { get; set; }
        public int TotalRessourcesDisponibles { get; set; }
        public int TotalRessourcesEmpruntees { get; set; }
        public int TotalRessourcesEnRetard { get; set; }
        public decimal RecettesPayees { get; set; }
        public List<Membre> DerniersMembres { get; set; } = new();
        public List<Paiement> DerniersImpayes { get; set; } = new();
        public List<Paiement> DerniersPaiements { get; set; } = new();
        public List<Ressource> RessourcesEnRetard { get; set; } = new();
    }
}
