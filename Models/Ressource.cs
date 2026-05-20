using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClubAdmin.Models
{
    public class Ressource
    {
        [Key]
        public int RessourceId { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(120, ErrorMessage = "Le nom ne peut pas dépasser 120 caractères")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Display(Name = "Description")]
        [StringLength(400, ErrorMessage = "La description ne peut pas dépasser 400 caractères")]
        public string? Description { get; set; }

        [Display(Name = "Disponible")]
        public bool Disponible { get; set; } = true;

        [Display(Name = "Date du prêt")]
        public DateTime? DatePret { get; set; }

        [Display(Name = "Date de retour prévue")]
        public DateTime? DateRetourPrevue { get; set; }

        [Display(Name = "Date de retour réelle")]
        public DateTime? DateRetourReelle { get; set; }

        [Display(Name = "Membre")]
        public int? MembreId { get; set; }

        [ForeignKey("MembreId")]
        public Membre? Membre { get; set; }

        [Display(Name = "Club")]
        public int? ClubId { get; set; }

        [ForeignKey("ClubId")]
        public Club? Club { get; set; }
    }
}
