using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Collections;
using System.Text.Json.Serialization;
using ProjetBackend.Model;

namespace ProjetBackend.Model
{
    public class Categorie
    {
        [Key]
        public int CategorieId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

        // Une catégorie peut avoir plusieurs médicaments
        [JsonIgnore]
        public ICollection<Medicament>? Medicaments { get; set; }

        // Une catégorie peut avoir un stock spécifique
        public Guid UserId { get; set; }

    }
}
