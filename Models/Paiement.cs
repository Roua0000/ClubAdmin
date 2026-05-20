using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClubAdmin.Models
{
    public enum StatutPaiement { Payé, Impayé, Annulé }

    public class Paiement
    {
        [Key]
        public int PaiementId { get; set; }

        [Required(ErrorMessage = "Le montant est requis")]
        [DataType(DataType.Currency)]
        [Range(0.01, 999999.99, ErrorMessage = "Le montant doit être supérieur à 0")]
        [Display(Name = "Montant")]
        public decimal Montant { get; set; }

        [Display(Name = "Date de paiement")]
        public DateTime DatePaiement { get; set; } = DateTime.Now;

        [Display(Name = "Statut")]
        public StatutPaiement Statut { get; set; } = StatutPaiement.Payé;

        [Display(Name = "Description")]
        [StringLength(250, ErrorMessage = "La description ne peut pas dépasser 250 caractères")]
        public string? Description { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Le membre est requis")]
        [Display(Name = "Membre")]
        public int MembreId { get; set; }

        [ForeignKey("MembreId")]
        public Membre? Membre { get; set; }

        [Display(Name = "Club")]
        public int? ClubId { get; set; }

        [ForeignKey("ClubId")]
        public Club? Club { get; set; }

        public Facture? Facture { get; set; }
    }
}
