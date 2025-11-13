using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetBackend.Model;
using ProjetBackend.Model.Repos;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ProjetBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VisiteController : ControllerBase
    {
        private readonly IVisiteRepos visiteRepos;

        public VisiteController(IVisiteRepos visiteRepos)
        {
            this.visiteRepos = visiteRepos;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var visites = await visiteRepos.GetAll();
            return Ok(visites);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var visite = await visiteRepos.GetById(id);
            if (visite == null)
            {
                return NotFound($"La visite avec l'ID {id} n'a pas été trouvée.");
            }
            return Ok(visite);
        }

        [HttpGet("motif/{name}")]
        public async Task<IActionResult> GetByMotif(string name)
        {
            var visite = await visiteRepos.GetByMotif(name);
            if (visite == null)
            {
                return NotFound($"Aucune visite avec le motif '{name}' n'a été trouvée.");
            }
            return Ok(visite);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Visite visite)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var addedVisite = await visiteRepos.AddVisite(visite);
                return CreatedAtAction(nameof(GetById), new { id = addedVisite.VisiteId }, addedVisite);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Erreur : {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVisite(int id)
        {
            try
            {
                var deletedVisite = await visiteRepos.DeleteVisite(id);
                if (deletedVisite == null)
                {
                    return NotFound($"La visite avec l'ID {id} n'a pas été trouvée.");
                }
                return Ok(deletedVisite);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Erreur : {ex.Message}");
            }
        }

        [HttpGet("UserVisites")]
        public async Task<IActionResult> GetVisitesByUser()
        {
           
            try
            {
                // Extract UserId from JWT
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("Utilisateur non authentifié.");
                }

                if (!Guid.TryParse(userId, out Guid userGuid))
                {
                    return BadRequest("L'ID utilisateur est dans un format incorrect.");
                }

                // Call the repository method
                var totalVisits = await visiteRepos.GetVisitesByUserId(userGuid);

                return Ok(totalVisits);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur serveur : {ex.Message}");
            }
        }



        [HttpGet("patient/{patientId:int}")]
        public async Task<IActionResult> GetVisitesByPatient(int patientId)
        {
            try
            {
                var visites = await visiteRepos.GetVisitesByPatient(patientId);
                if (visites == null )
                {
                    return NotFound($"Aucune visite trouvée pour le patient avec l'ID {patientId}.");
                }
                return Ok(visites);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Erreur : {ex.Message}");
            }
        }  


        // Get Total Patients
        [HttpGet("total")]
        public async Task<IActionResult> GetTotalVisitsByUser()
        {
            try
            {
                // Extract UserId from JWT
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("Utilisateur non authentifié.");
                }

                if (!Guid.TryParse(userId, out Guid userGuid))
                {
                    return BadRequest("L'ID utilisateur est dans un format incorrect.");
                }

                // Call the repository method
                var totalVisits = await visiteRepos.GetTotalVisitsByUserIdAsync(userGuid);

                return Ok(totalVisits);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur serveur : {ex.Message}");
            }
        }



    }
}
