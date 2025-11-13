using ProjetBackend.Model;
using System.ComponentModel.DataAnnotations;

namespace ProjetBackend.Model
{
    public class Visite
    {
        [Key]
        public int VisiteId { get; set; }

        [Required]
        [DataType(DataType.Date, ErrorMessage = "La date doit être valide.")]
        public DateTime DateVisite { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Le motif ne doit pas dépasser 100 caractères.")]
        public string Motif { get; set; }

        [StringLength(500, ErrorMessage = "Le diagnostic ne doit pas dépasser 500 caractères.")]
        public string Diagnostic { get; set; }

        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        public int OrdonnaceId { get; set; }

        public Ordonnance? Ordonnance { get; set; }
        
    }
}