using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClubAdmin.Models
{
    public class Facture
    {
        [Key]
        public int FactureId { get; set; }

        [Display(Name = "Numéro de facture")]
        [StringLength(30)]
        public string NumeroFacture { get; set; } = string.Empty;

        [Display(Name = "Date de génération")]
        public DateTime DateGeneration { get; set; } = DateTime.Now;

        [DataType(DataType.Currency)]
        [Display(Name = "Montant")]
        public decimal Montant { get; set; }

        [Display(Name = "Paiement")]
        public int PaiementId { get; set; }

        [ForeignKey("PaiementId")]
        public Paiement? Paiement { get; set; }
    }
}
