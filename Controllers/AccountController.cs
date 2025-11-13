using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using ProjetBackend.DTO;
using ProjetBackend.Model;

namespace ProjetBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IConfiguration configuration;

        public AccountController(UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.configuration = configuration;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> CreateUser(RegisterDTO registerUser)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    Message = "Validation échouée",
                    Errors = ModelState.Where(ms => ms.Value.Errors.Count > 0)
                                       .Select(ms => new { Field = ms.Key, Errors = ms.Value.Errors.Select(e => e.ErrorMessage) })
                });
            }

            var existingUserByUsername = await userManager.FindByNameAsync(registerUser.Username);
            if (existingUserByUsername != null)
            {
                return BadRequest(new { Message = "Nom d'utilisateur déjà pris." });
            }

            var existingUserByEmail = await userManager.FindByEmailAsync(registerUser.Email);
            if (existingUserByEmail != null)
            {
                return BadRequest(new { Message = "Un utilisateur avec cet email existe déjà." });
            }

            // Assign a default role
            string defaultRole = "Medecin";

            if (!await roleManager.RoleExistsAsync(defaultRole))
            {
                return BadRequest(new { Message = $"Le rôle par défaut '{defaultRole}' n'existe pas." });
            }

            ApplicationUser applicationUser = new ApplicationUser()
            {
                UserName = registerUser.Username,
                Email = registerUser.Email,
                Role = defaultRole // Assign the default role
            };

            var result = await userManager.CreateAsync(applicationUser, registerUser.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new
                {
                    Message = "Échec de la création de l'utilisateur",
                    Errors = result.Errors.Select(e => e.Description)
                });
            }

            // Assign default role to user
            await userManager.AddToRoleAsync(applicationUser, defaultRole);

            // Generate the JWT token
            var token = GenerateJwtToken(applicationUser);

            return Ok(new
            {
                Message = "Utilisateur créé avec succès.",
                Token = token,
                Expiration = DateTime.Now.AddHours(1)
            });
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO login)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await userManager.FindByNameAsync(login.Username);
            if (user == null)
            {
                return BadRequest("Identifiants incorrects.");
            }

            if (await userManager.CheckPasswordAsync(user, login.Password))
            {
                var token = GenerateJwtToken(user);
                return Ok(new
                {
                    Token = token,
                    Expiration = DateTime.Now.AddHours(1),
                    Username = user.UserName,
                    Role = user.Role
                });
            }

            return BadRequest("Identifiants incorrects.");
        }
        [Authorize]
        [HttpGet("Profile")]
        public async Task<IActionResult> GetUserProfile()
        {
            // Récupérer l'utilisateur actuel à partir du JWT
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized("Utilisateur non authentifié.");
            }

            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound("Utilisateur non trouvé.");
            }

            // Retourner les données de profil
            return Ok(new
            {
                Username = user.UserName,
                Email = user.Email,
                Role = user.Role
            });
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("GetAllUsers")]
        public IActionResult GetAllUsers()
        {
            var users = userManager.Users.Where(u=>u.Role!="Admin").Select(u => new
            {
                Username = u.UserName,
                Email = u.Email,
                Role = u.Role
            }).ToList();

            return Ok(users);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteUser/{username}")]
        public async Task<IActionResult> DeleteUser(string username)
        {
            try
            {
                var user = await userManager.FindByNameAsync(username);
                if (user == null)
                {
                    return NotFound($"Utilisateur avec le nom '{username}' non trouvé.");
                }

                var result = await userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    return BadRequest(result.Errors);  // Si la suppression échoue
                }

                return Ok($"Utilisateur '{username}' supprimé avec succès.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur : {ex.Message}");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateUser/{username}")]
        public async Task<IActionResult> UpdateUser(string username, [FromBody] UserDTO userDto)
        {
            try
            {
                // Chercher l'utilisateur par son nom d'utilisateur
                var user = await userManager.FindByNameAsync(username);
                if (user == null)
                {
                    return NotFound($"Utilisateur avec le nom '{username}' non trouvé.");
                }

                // Mettre à jour les informations de l'utilisateur
                user.Email = userDto.Email;
                user.UserName = userDto.FullName;
                user.NormalizedEmail = userDto.Email.ToUpper(); // Important pour ASP.NET Identity
                user.NormalizedUserName = userDto.FullName.ToUpper(); // Important pour ASP.NET Identity
                                                                      // Mise à jour du rôle si nécessaire (c'est un exemple, vous pouvez adapter cela)

                var result = await userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    return BadRequest(result.Errors);  // Si l'update échoue
                }

                return Ok(user);  // Retourne l'utilisateur mis à jour
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur : {ex.Message}");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("CreateRole")]
        public async Task<IActionResult> CreateRole([FromBody] string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                return BadRequest(new { Message = "Nom du rôle non valide." });
            }

            if (await roleManager.RoleExistsAsync(roleName))
            {
                return BadRequest(new { Message = "Le rôle existe déjà." });
            }

            var result = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!result.Succeeded)
            {
                return BadRequest(new { Message = "Échec de la création du rôle." });
            }

            return Ok(new { Message = $"Rôle '{roleName}' créé avec succès." });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("AddUserByAdmin")]
        public async Task<IActionResult> AddUserByAdmin(RegisterDTO registerUser)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    Message = "Validation échouée",
                    Errors = ModelState.Where(ms => ms.Value.Errors.Count > 0)
                                       .Select(ms => new { Field = ms.Key, Errors = ms.Value.Errors.Select(e => e.ErrorMessage) })
                });
            }

            // Check if the username already exists
            var existingUserByUsername = await userManager.FindByNameAsync(registerUser.Username);
            if (existingUserByUsername != null)
            {
                return BadRequest(new { Message = "Nom d'utilisateur déjà pris." });
            }

            // Check if the email already exists
            var existingUserByEmail = await userManager.FindByEmailAsync(registerUser.Email);
            if (existingUserByEmail != null)
            {
                return BadRequest(new { Message = "Un utilisateur avec cet email existe déjà." });
            }

            // Assign a default role (e.g., Medecin)
            string defaultRole = "Medecin";

            // Ensure that the role exists before assigning it
            if (!await roleManager.RoleExistsAsync(defaultRole))
            {
                return BadRequest(new { Message = $"Le rôle par défaut '{defaultRole}' n'existe pas." });
            }

            // Create the new user
            ApplicationUser applicationUser = new ApplicationUser()
            {
                UserName = registerUser.Username,
                Email = registerUser.Email,
                Role = defaultRole // Automatically assign the default role
            };

            var result = await userManager.CreateAsync(applicationUser, registerUser.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new
                {
                    Message = "Échec de la création de l'utilisateur",
                    Errors = result.Errors.Select(e => e.Description)
                });
            }

            // Assign the default role to the user
            await userManager.AddToRoleAsync(applicationUser, defaultRole);

            return Ok(new { Message = "Utilisateur ajouté avec succès par l'Admin." });
        }


        private string GenerateJwtToken(ApplicationUser user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["JWT:Issuer"],
                audience: configuration["JWT:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        private long GetUserIdFromToken()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return long.Parse(userId); // Convertir en long l'ID de l'utilisateur
        }
    }
}
