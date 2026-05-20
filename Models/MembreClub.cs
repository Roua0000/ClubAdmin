using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClubAdmin.Models
{
    public class MembreClub
    {
        [Key]
        public int MembreClubId { get; set; }

        public int MembreId { get; set; }

        [ForeignKey("MembreId")]
        public Membre Membre { get; set; } = null!;

        public int ClubId { get; set; }

        [ForeignKey("ClubId")]
        public Club Club { get; set; } = null!;

        public DateTime DateAdhesion { get; set; } = DateTime.Now;
        public bool Actif { get; set; } = true;
    }
}
