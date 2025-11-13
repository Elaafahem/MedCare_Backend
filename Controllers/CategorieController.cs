using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetBackend.Model;
using ProjetBackend.Model.Repos;
using System.Security.Claims;

namespace ProjetBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategorieController : ControllerBase
    {
        private readonly ICategorieRepos categorieRepos;

        public CategorieController(ICategorieRepos categorieRepos)
        {
            this.categorieRepos = categorieRepos;
        }

        // GET: api/Categorie
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await categorieRepos.GetAll();
            return Ok(categories);
        }

        // GET: api/Categorie/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var categorie = await categorieRepos.GetById(id);
            if (categorie == null)
            {
                return NotFound("Catégorie non trouvée.");
            }
            return Ok(categorie);
        }

        // GET: api/Categorie/categories-by-user
        [HttpGet("categories-by-user")]
        public async Task<IActionResult> GetCategoriesByUserId()
        {
            try
            {
                // Récupérer le UserId depuis le JWT
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("Utilisateur non authentifié.");
                }

                // Convertir le UserId en GUID
                if (!Guid.TryParse(userId, out Guid userGuid))
                {
                    return BadRequest("L'ID utilisateur est dans un format incorrect.");
                }

                // Récupérer les catégories associées à l'utilisateur
                var categories = await categorieRepos.GetCategoriesByUserIdAsync(userGuid);

                if (categories == null || !categories.Any())
                {
                    return NotFound("Aucune catégorie trouvée pour cet utilisateur.");
                }

                return Ok(categories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur serveur : {ex.Message}");
            }
        }

        // POST: api/Categorie
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Categorie categorie)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Retourne les erreurs de validation
            }

            try
            {
                // Récupérer le UserId depuis le JWT
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!Guid.TryParse(userId, out Guid userGuid))
                {
                    return BadRequest("L'ID utilisateur est dans un format incorrect.");
                }

                // Assigner l'ID de l'utilisateur à la catégorie
                categorie.UserId = userGuid;

                // Ajouter la catégorie
                await categorieRepos.AddCategorie(categorie);

                // Retourner une réponse avec la catégorie créée
                return CreatedAtAction(nameof(GetById), new { id = categorie.CategorieId }, categorie);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Erreur lors de l'ajout de la catégorie : {ex.Message}");
            }
        }

        // PUT: api/Categorie/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCategorie(int id, [FromBody] Categorie categorie)
        {
            if (id != categorie.CategorieId)
            {
                return BadRequest("L'ID de la catégorie ne correspond pas.");
            }

            var existingCategorie = await categorieRepos.GetById(id);
            if (existingCategorie == null)
            {
                return NotFound($"Catégorie avec l'ID = {id} non trouvée.");
            }

            try
            {
                await categorieRepos.UpdateCategorie(categorie);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Erreur lors de la mise à jour : {ex.Message}");
            }
        }

        // DELETE: api/Categorie/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategorie(int id)
        {
            var existingCategorie = await categorieRepos.GetById(id);
            if (existingCategorie == null)
            {
                return NotFound($"Catégorie avec l'ID = {id} non trouvée.");
            }

            try
            {
                await categorieRepos.DeleteCategorie(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Erreur lors de la suppression : {ex.Message}");
            }
        }
    }
}
