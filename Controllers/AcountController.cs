//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.IdentityModel.Tokens;
//using Newtonsoft.Json;
//using ProjetBackend.DTO;
//using ProjetBackend.Model;
//using ProjetBackend.DTO;
//using ProjetBackend.Model;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;

//namespace RestauAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AcountController : ControllerBase
//    {
//        private readonly UserManager<ApplicationUser> userManager;
//        private readonly IConfiguration configuration;

//        public AcountController(UserManager<ApplicationUser> userManager, IConfiguration configuration)
//        {
//            this.userManager = userManager;
//            this.configuration = configuration;
//        }

//        // Existing Register method (no changes)
//        [HttpPost("Register")]
//        public async Task<IActionResult> Register(RegisterDTO registerDto)
//        {
//            if (!ModelState.IsValid)
//                return BadRequest(ModelState);

//            var user = await userManager.FindByEmailAsync(registerDto.Email);
//            if (user != null)
//                return BadRequest("User already exists!");

//            ApplicationUser application_User = new()
//            {
//                UserName = registerDto.Username,
//                Email = registerDto.Email
//            };

//            var result = await userManager.CreateAsync(application_User, registerDto.Password);
//            if (result.Succeeded)
//            {
//                return Ok("User created successfully!");
//            }
//            else
//            {
//                foreach (var error in result.Errors)
//                {
//                    ModelState.AddModelError("Erreur", error.Description);
//                }
//                return BadRequest(ModelState);
//            }
//        }

//        [HttpPost("Login")]
//        public async Task<IActionResult> Login(LoginDTO loginDto)
//        {
//            if (!ModelState.IsValid)
//                return BadRequest(ModelState);

//            var user = await userManager.FindByEmailAsync(loginDto.Email);
//            if (user == null)
//                return BadRequest("Invalid login attempt.");

//            if (await userManager.CheckPasswordAsync(user, loginDto.Password))
//            {
//                // Retrieve the roles for the user
//                var roles = await userManager.GetRolesAsync(user);

//                // Create claims for the user
//                List<Claim> claims = new List<Claim>
//        {
//            new Claim(ClaimTypes.Name, user.UserName),
//            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
//            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
//        };

//                // Add the roles to the claims
//                foreach (var role in roles)
//                {
//                    claims.Add(new Claim(ClaimTypes.Role, role));
//                }

//                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SecretKey"]));
//                var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//                var token = new JwtSecurityToken(
//                    claims: claims,
//                    issuer: configuration["JWT:Issuer"],
//                    audience: configuration["JWT:Audience"],
//                    expires: DateTime.Now.AddHours(1),
//                    signingCredentials: signingCredentials
//                );

//                var _token = new
//                {
//                    token = new JwtSecurityTokenHandler().WriteToken(token),
//                    expiration = token.ValidTo,
//                    name = user.UserName,
//                    id = user.Id,  // Return the user id
//                    roles = roles    // Return the user's roles
//                };

//                Console.WriteLine("Response Data: " + JsonConvert.SerializeObject(_token)); // Log the response
//                return Ok(_token);
//            }

//            return BadRequest("Invalid login attempt.");
//        }

//        // New method to get all users
//        [HttpGet("GetUsers")]
//        public async Task<IActionResult> GetUsers()
//        {
//            // Get all users from the database
//            var users = userManager.Users.ToList();
//            return Ok(users);
//        }
//    }
//}
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.IdentityModel.Tokens;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using Microsoft.AspNetCore.Authorization;
//using ProjetBackend.DTO;
//using ProjetBackend.Model;

//namespace ProjetBackend.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AccountController : ControllerBase
//    {
//        private readonly UserManager<ApplicationUser> userManager;
//        private readonly RoleManager<IdentityRole> roleManager;
//        private readonly IConfiguration configuration;

//        public AccountController(UserManager<ApplicationUser> userManager,
//            RoleManager<IdentityRole> roleManager,
//            IConfiguration configuration)
//        {
//            this.userManager = userManager;
//            this.roleManager = roleManager;
//            this.configuration = configuration;

//        }

//        // Méthode pour créer un utilisateur par un administrateur
//        [Authorize(Roles = "Admin")]
//        [HttpPost("AddUserByAdmin")]
//        public async Task<IActionResult> AddUserByAdmin(RegisterDTO registerUser)
//        {
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(new
//                {
//                    Message = "Validation échouée",
//                    Errors = ModelState.Where(ms => ms.Value.Errors.Count > 0)
//                                       .Select(ms => new { Field = ms.Key, Errors = ms.Value.Errors.Select(e => e.ErrorMessage) })
//                });
//            }

//            var existingUserByUsername = await userManager.FindByNameAsync(registerUser.Username);
//            if (existingUserByUsername != null)
//            {
//                return BadRequest(new { Message = "Nom d'utilisateur déjà pris." });
//            }

//            var existingUserByEmail = await userManager.FindByEmailAsync(registerUser.Email);
//            if (existingUserByEmail != null)
//            {
//                return BadRequest(new { Message = "Un utilisateur avec cet email existe déjà." });
//            }

//            if (!await roleManager.RoleExistsAsync(registerUser.Role))
//            {
//                return BadRequest(new { Message = "Rôle invalide." });
//            }

//            ApplicationUser applicationUser = new ApplicationUser()
//            {
//                UserName = registerUser.Username,
//                Email = registerUser.Email,
//                Role = registerUser.Role
//            };

//            var result = await userManager.CreateAsync(applicationUser, registerUser.Password);
//            if (!result.Succeeded)
//            {
//                return BadRequest(new
//                {
//                    Message = "Échec de la création de l'utilisateur",
//                    Errors = result.Errors.Select(e => e.Description)
//                });
//            }

//            // Assign role to user
//            await userManager.AddToRoleAsync(applicationUser, registerUser.Role);

//            return Ok(new { Message = "Utilisateur ajouté avec succès par l'Admin." });
//        }

//        // Méthode existante pour l'inscription (générale)
//        [HttpPost("Register")]
//        public async Task<IActionResult> CreateUser(RegisterDTO registerUser)
//        {
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(new
//                {
//                    Message = "Validation échouée",
//                    Errors = ModelState.Where(ms => ms.Value.Errors.Count > 0)
//                                       .Select(ms => new { Field = ms.Key, Errors = ms.Value.Errors.Select(e => e.ErrorMessage) })
//                });
//            }

//            var existingUserByUsername = await userManager.FindByNameAsync(registerUser.Username);
//            if (existingUserByUsername != null)
//            {
//                return BadRequest(new { Message = "Nom d'utilisateur déjà pris." });
//            }

//            var existingUserByEmail = await userManager.FindByEmailAsync(registerUser.Email);
//            if (existingUserByEmail != null)
//            {
//                return BadRequest(new { Message = "Un utilisateur avec cet email existe déjà." });
//            }

//            if (!await roleManager.RoleExistsAsync(registerUser.Role))
//            {
//                return BadRequest(new { Message = "Rôle invalide." });
//            }

//            ApplicationUser applicationUser = new ApplicationUser()
//            {
//                UserName = registerUser.Username,
//                Email = registerUser.Email,
//                Role = registerUser.Role
//            };

//            var result = await userManager.CreateAsync(applicationUser, registerUser.Password);
//            if (!result.Succeeded)
//            {
//                return BadRequest(new
//                {
//                    Message = "Échec de la création de l'utilisateur",
//                    Errors = result.Errors.Select(e => e.Description)
//                });
//            }

//            // Assign role to user
//            await userManager.AddToRoleAsync(applicationUser, registerUser.Role);

//            // Génération du token
//            var token = GenerateJwtToken(applicationUser);

//            return Ok(new
//            {
//                Message = "Utilisateur créé avec succès.",
//                Token = token,
//                Expiration = DateTime.Now.AddHours(1)
//            });
//        }

//        private string GenerateJwtToken(ApplicationUser user)
//        {
//            var claims = new List<Claim>
//            {
//                new Claim(ClaimTypes.Name, user.UserName),
//                new Claim(ClaimTypes.NameIdentifier, user.Id),
//                new Claim(ClaimTypes.Role, user.Role),
//                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
//            };

//            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SecretKey"]));
//            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//            var token = new JwtSecurityToken(
//                issuer: configuration["JWT:Issuer"],
//                audience: configuration["JWT:Audience"],
//                claims: claims,
//                expires: DateTime.Now.AddHours(1),
//                signingCredentials: creds
//            );

//            return new JwtSecurityTokenHandler().WriteToken(token);
//        }

//        [HttpPost("Login")]
//        public async Task<IActionResult> Login(LoginDTO login)
//        {
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }

//            var user = await userManager.FindByNameAsync(login.Username);
//            if (user == null)
//            {
//                return BadRequest("Identifiants incorrects.");
//            }

//            if (await userManager.CheckPasswordAsync(user, login.Password))
//            {
//                var token = GenerateJwtToken(user);
//                return Ok(new
//                {
//                    Token = token,
//                    Expiration = DateTime.Now.AddHours(1),
//                    Username = user.UserName,
//                    Role = user.Role
//                });
//            }

//            return BadRequest("Identifiants incorrects.");
//        }
//        [Authorize]
//        [HttpGet("Profile")]
//        public async Task<IActionResult> GetUserProfile()
//        {
//            // Récupérer l'utilisateur actuel à partir du JWT
//            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
//            if (userId == null)
//            {
//                return Unauthorized("Utilisateur non authentifié.");
//            }

//            var user = await userManager.FindByIdAsync(userId);
//            if (user == null)
//            {
//                return NotFound("Utilisateur non trouvé.");
//            }

//            // Retourner les données de profil
//            return Ok(new
//            {
//                Username = user.UserName,
//                Email = user.Email,
//                Role = user.Role
//            });
//        }
//        [Authorize(Roles = "Admin")]
//        [HttpGet("GetAllUsers")]
//        public IActionResult GetAllUsers()
//        {
//            var users = userManager.Users.Select(u => new
//            {
//                Username = u.UserName,
//                Email = u.Email,
//                Role = u.Role
//            }).ToList();

//            return Ok(users);
//        }
//        [Authorize(Roles = "Admin")]
//        [HttpDelete("DeleteUser/{username}")]
//        public async Task<IActionResult> DeleteUser(string username)
//        {
//            try
//            {
//                var user = await userManager.FindByNameAsync(username);
//                if (user == null)
//                {
//                    return NotFound($"Utilisateur avec le nom '{username}' non trouvé.");
//                }

//                var result = await userManager.DeleteAsync(user);
//                if (!result.Succeeded)
//                {
//                    return BadRequest(result.Errors);  // Si la suppression échoue
//                }

//                return Ok($"Utilisateur '{username}' supprimé avec succès.");
//            }
//            catch (Exception ex)
//            {
//                return BadRequest($"Erreur : {ex.Message}");
//            }
//        }

//        [Authorize(Roles = "Admin")]
//        [HttpPut("UpdateUser/{username}")]
//        public async Task<IActionResult> UpdateUser(string username, [FromBody] UserDTO userDto)
//        {
//            try
//            {
//                // Chercher l'utilisateur par son nom d'utilisateur
//                var user = await userManager.FindByNameAsync(username);
//                if (user == null)
//                {
//                    return NotFound($"Utilisateur avec le nom '{username}' non trouvé.");
//                }

//                // Mettre à jour les informations de l'utilisateur
//                user.Email = userDto.Email;
//                user.UserName = userDto.FullName;
//                user.NormalizedEmail = userDto.Email.ToUpper(); // Important pour ASP.NET Identity
//                user.NormalizedUserName = userDto.FullName.ToUpper(); // Important pour ASP.NET Identity
//                                                                      // Mise à jour du rôle si nécessaire (c'est un exemple, vous pouvez adapter cela)

//                var result = await userManager.UpdateAsync(user);
//                if (!result.Succeeded)
//                {
//                    return BadRequest(result.Errors);  // Si l'update échoue
//                }

//                return Ok(user);  // Retourne l'utilisateur mis à jour
//            }
//            catch (Exception ex)
//            {
//                return BadRequest($"Erreur : {ex.Message}");
//            }
//        }


//        private long GetUserIdFromToken()
//        {
//            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
//            return long.Parse(userId); // Convertir en long l'ID de l'utilisateur
//        }

//    }
//}