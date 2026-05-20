using System.ComponentModel.DataAnnotations;

namespace ClubAdmin.Models
{
    public class Club
    {
        [Key]
        public int ClubId { get; set; }

        [Required(ErrorMessage = "Le nom du club est requis")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Couleur")]
        public string Couleur { get; set; } = "#185FA5";

        [Display(Name = "Actif")]
        public bool Actif { get; set; } = true;

        public ICollection<MembreClub> MembreClubs { get; set; } = new List<MembreClub>();
        public ICollection<Ressource> Ressources { get; set; } = new List<Ressource>();
    }
}
