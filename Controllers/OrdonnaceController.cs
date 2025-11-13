using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetBackend.Model.Repos;
using ProjetBackend.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ProjetBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdonnanceController : ControllerBase
    {
        private readonly IOrdonnaceRepos ordonnanceRepos;

        public OrdonnanceController(IOrdonnaceRepos ordonnanceRepos)
        {
            this.ordonnanceRepos = ordonnanceRepos;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                // Récupérer l'ID de l'utilisateur connecté
                var userId = GetUserIdFromToken();

                // Filtrer les ordonnances basées sur l'utilisateur
                var ordonnances = await ordonnanceRepos.GetAll();
                var filteredOrdonnances = ordonnances
     .Where(o => o.Medicaments.Any(m => m.Categorie.UserId == userId))
     .ToList();

                if (!filteredOrdonnances.Any())
                {
                    return NotFound("Aucune ordonnance trouvée pour l'utilisateur connecté.");
                }

                return Ok(filteredOrdonnances);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Erreur lors de la récupération des ordonnances : {ex.Message}");
            }
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ordonnance = await ordonnanceRepos.GetById(id);
            if (ordonnance == null)
            {
                return NotFound($"Ordonnance avec ID {id} non trouvée.");
            }

            var medicaments = new List<Medicament>();
            foreach (var medicamentId in ordonnance.MedicamentIds)
            {
                var medicament = await ordonnanceRepos.GetMedicamentById(medicamentId);
                if (medicament != null)
                {
                    medicaments.Add(medicament);
                }
            }

            ordonnance.Medicaments = medicaments;

            return Ok(ordonnance);
        }
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Ordonnance ordonnance)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (ordonnance.MedicamentIds == null || !ordonnance.MedicamentIds.Any())
            {
                return BadRequest("La liste des IDs des médicaments est obligatoire.");
            }

            try
            {
                // Récupérer l'ID de l'utilisateur connecté
                var userId = GetUserIdFromToken();

                // Valider les médicaments
                var medicaments = new List<Medicament>();
                foreach (var medicamentId in ordonnance.MedicamentIds)
                {
                    var medicament = await ordonnanceRepos.GetMedicamentById(medicamentId);
                    if (medicament == null)
                    {
                        return BadRequest($"Le médicament avec l'ID {medicamentId} n'existe pas.");
                    }

                    // Vérifier que le médicament appartient à l'utilisateur connecté via sa catégorie
                    if (medicament.Categorie.UserId != userId)
                    {
                        return BadRequest($"Le médicament avec l'ID {medicamentId} n'appartient pas à l'utilisateur connecté.");
                    }

                    medicaments.Add(medicament);
                }

                // Lier les médicaments à l'ordonnance
                ordonnance.Medicaments = medicaments;

                // Ajouter l'ordonnance
                var result = await ordonnanceRepos.AddOrdonnance(ordonnance);

                return CreatedAtAction(nameof(GetById), new { id = result.OrdonnanceId }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                                  $"Erreur lors de l'ajout de l'ordonnance : {ex.Message}");
            }
        }




        [HttpPut]
        public async Task<ActionResult<Ordonnance>> UpdateOrdonnance(int id, Ordonnance ordonnance)
        {
            try
            {
                if (id != ordonnance.OrdonnanceId)
                    return BadRequest("L'ID de l'ordonnance ne correspond pas.");

                var ordonnanceToUpdate = await ordonnanceRepos.GetById(id);

                if (ordonnanceToUpdate == null)
                    return NotFound($"Ordonnance avec l'ID = {id} non trouvée.");

                return await ordonnanceRepos.UpdateOrdonnance(ordonnance);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Erreur lors de la mise à jour des données.");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Ordonnance>> DeleteOrdonnance(int id)
        {
            try
            {
                var ordonnanceToDelete = await ordonnanceRepos.GetById(id);

                if (ordonnanceToDelete == null)
                {
                    return NotFound($"Ordonnance avec l'ID = {id} non trouvée.");
                }

                return await ordonnanceRepos.DeleteOrdonnance(id);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Erreur lors de la suppression des données.");
            }
        }



        private Guid GetUserIdFromToken()
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;

            if (identity != null)
            {
                var userIdClaim = identity.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return Guid.Parse(userIdClaim); // Convertir en GUID si nécessaire
            }
            throw new UnauthorizedAccessException("Utilisateur non authentifié.");
        }
    }
}
