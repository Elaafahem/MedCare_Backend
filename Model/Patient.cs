using ProjetBackend.Model;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProjetBackend.Model
{
    public class Patient
    {
        [Key]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [MinLength(5, ErrorMessage = "Le nom doit contenir au moins 5 caractères.")]
        public string Nom { get; set; }

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(50, ErrorMessage = "Le prénom ne doit pas dépasser 50 caractères.")]
        [MinLength(5, ErrorMessage = "Le prénom doit contenir au moins 5 caractères.")]
        public string Prenom { get; set; }

        [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
        [EmailAddress(ErrorMessage = "L'adresse e-mail n'est pas valide.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "L'adresse est obligatoire.")]
        [StringLength(100, ErrorMessage = "L'adresse ne doit pas dépasser 100 caractères.")]
        [MinLength(5, ErrorMessage = "L'adresse doit contenir au moins 5 caractères.")]
        public string Adresse { get; set; }

        [Required(ErrorMessage = "La date de naissance est obligatoire.")]
        [DataType(DataType.Date, ErrorMessage = "La date de naissance doit être une date valide.")]

        public DateTime DateNaiss { get; set; }

        [Required(ErrorMessage = "Le numéro de téléphone est obligatoire.")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "Le numéro de téléphone doit contenir exactement 8 chiffres.")]
        public string Tel { get; set; }
        [JsonIgnore]
        public ICollection<Visite>? Visites { get; set; } = new List<Visite>();

        public Guid UserId { get; set; }
    }
}
