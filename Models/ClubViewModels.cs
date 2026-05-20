namespace ClubAdmin.Models
{
    public class ClubIndexViewModel
    {
        public Club Club { get; set; } = null!;
        public int MembresActifs { get; set; }
        public decimal ChiffreAffaires { get; set; }
        public int Impayes { get; set; }
        public int RessourcesCount { get; set; }
    }

    public class ClubDetailsViewModel
    {
        public Club Club { get; set; } = null!;
        public List<MembreClub> MembreClubs { get; set; } = new();
        public List<Ressource> Ressources { get; set; } = new();
        public List<Paiement> Paiements { get; set; } = new();
        public int MembresActifs { get; set; }
        public decimal ChiffreAffaires { get; set; }
        public int Impayes { get; set; }
        public int RessourcesCount { get; set; }
        public int TotalPaiements { get; set; }
    }

    public class ClubStatistiquesViewModel
    {
        public Club Club { get; set; } = null!;
        public int TotalMembres { get; set; }
        public int MembresActifs { get; set; }
        public decimal ChiffreAffaires { get; set; }
        public int Impayes { get; set; }
        public int RessourcesCount { get; set; }
        public List<ClubMonthlyRevenueViewModel> MonthlyRevenue { get; set; } = new();
        public List<ClubPaymentStatusViewModel> PaymentStatusBreakdown { get; set; } = new();
        public List<ClubMemberPaymentTotalViewModel> MemberPaymentTotals { get; set; } = new();
        public List<ClubResourceLoanViewModel> ResourceLoans { get; set; } = new();
    }

    public class ClubMonthlyRevenueViewModel
    {
        public string Label { get; set; } = string.Empty;
        public decimal Montant { get; set; }
    }

    public class ClubPaymentStatusViewModel
    {
        public string Statut { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class ClubMemberPaymentTotalViewModel
    {
        public int MembreId { get; set; }
        public string NomComplet { get; set; } = string.Empty;
        public DateTime DateAdhesion { get; set; }
        public bool Actif { get; set; }
        public int TotalPaiements { get; set; }
        public int TotalImpayes { get; set; }
        public decimal TotalPaye { get; set; }
    }

    public class ClubResourceLoanViewModel
    {
        public int RessourceId { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string? MembreNom { get; set; }
        public bool Disponible { get; set; }
        public DateTime? DatePret { get; set; }
        public DateTime? DateRetourPrevue { get; set; }
        public DateTime? DateRetourReelle { get; set; }
    }

    public class DashboardClubStatsViewModel
    {
        public int ClubId { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Couleur { get; set; } = "#185FA5";
        public int MembresActifs { get; set; }
        public decimal ChiffreAffaires { get; set; }
        public int Impayes { get; set; }
        public int RessourcesCount { get; set; }
    }
}
