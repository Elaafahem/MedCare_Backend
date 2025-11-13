using ProjetBackend.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetBackend.Model
{
    public class Ordonnance
    {
        [Key]
        public int OrdonnanceId { get; set; }

        [Required]
        public DateTime DateCreation { get; set; }

        [NotMapped]
        [StringLength(50)]
        public string Dosage { get; set; }

        public List<int> MedicamentIds { get; set; } // Liste des IDs des médicaments

        public List<Medicament> Medicaments { get; set; } = new List<Medicament>();
        
    }
}
