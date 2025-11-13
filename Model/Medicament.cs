using ProjetBackend.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ProjetBackend.Model
{
    public class Medicament
    {
        [Key]
        public int MedicamentId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

      
        [StringLength(500)]
        public string Description { get; set; }

        // Clé étrangère vers la catégorie

        public int CategorieId { get; set; }
        public Categorie? Categorie { get; set; }  // Relation avec Categorie
        [JsonIgnore]
        public List<Ordonnance> Ordonnances { get; set; } = new List<Ordonnance>();
    }
}
