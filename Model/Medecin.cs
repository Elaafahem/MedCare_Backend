using System.ComponentModel.DataAnnotations;

namespace ProjetBackend.Model
{
    public class Medecin
    {
        [Key]
        public int MedecinId { get; set; }
        [StringLength(50)]
        [MinLength(5, ErrorMessage = "Au moin 5 carac")]
        public string Nom { get; set; }
        [StringLength(50)]
        [MinLength(5, ErrorMessage = "Au moin 5 carac")]
        public string Prenom { get; set; }

        [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "L'email doit être valide.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Le téléphone est obligatoire.")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "Le téléphone doit contenir exactement 8 chiffres.")]
        public int telephone { get; set; }

        public string Specialite { get; set; }

    }
}
