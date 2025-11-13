using System.ComponentModel.DataAnnotations;

namespace ProjetBackend.DTO
{
    public class LoginDTO
    {
        [Required]
        public String Username { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
