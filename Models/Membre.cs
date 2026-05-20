using System.ComponentModel.DataAnnotations;

namespace ClubAdmin.Models
{
    public class Membre
    {
        [Key]
        public int MembreId { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(80, ErrorMessage = "Le nom ne peut pas dépasser 80 caractères")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est requis")]
        [StringLength(80, ErrorMessage = "Le prénom ne peut pas dépasser 80 caractères")]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        [StringLength(160, ErrorMessage = "L'email ne peut pas dépasser 160 caractères")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [StringLength(30, ErrorMessage = "Le téléphone ne peut pas dépasser 30 caractères")]
        [Display(Name = "Téléphone")]
        public string? Telephone { get; set; }

        [Display(Name = "Date d'inscription")]
        public DateTime DateInscription { get; set; } = DateTime.Now;

        [Display(Name = "Archivé")]
        public bool Archive { get; set; } = false;

        public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();
        public ICollection<Ressource> Ressources { get; set; } = new List<Ressource>();
        public ICollection<MembreClub> MembreClubs { get; set; } = new List<MembreClub>();
    }
}
