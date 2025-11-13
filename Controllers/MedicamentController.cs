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

    public class MedicamentController : ControllerBase
    {
        private readonly IMedicamentRepos medicamentRepos;

        public MedicamentController(IMedicamentRepos medicamentRepos)
        {
            this.medicamentRepos = medicamentRepos;
        }
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // Obtenez l'ID de l'utilisateur connecté à partir du token JWT
            var utilisateurId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Récupérer l'ID de l'utilisateur depuis le token JWT

            if (utilisateurId == null)
            {
                return Unauthorized(); // Si l'utilisateur n'est pas authentifié
            }

            Guid userId = new Guid(utilisateurId); // Convertir l'ID en Guid
            List<Medicament> medicaments = await medicamentRepos.GetMedicamentsByUserId(userId); // Récupérer les médicaments de l'utilisateur
            return Ok(medicaments);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            Medicament med = await medicamentRepos.GetById(id);
            if (med == null)
            {
                return BadRequest();
            }
            return Ok(med);
        }

        [HttpPost]

        public async Task<IActionResult> Add([FromBody] Medicament medicament)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Retourne les erreurs de validation
            }

            var existingMedicament = await medicamentRepos.GetById(medicament.MedicamentId);

            if (existingMedicament != null)
            {
                return BadRequest("Un medicament avec le même nom existe déjà.");
            }

            try
            {
                // Ajoute le nouveau patient
                await medicamentRepos.AddMedicament(medicament);

                // Retourne une réponse avec le patient créé et son ID
                return CreatedAtAction(nameof(GetById), new { id = medicament.MedicamentId }, medicament);
            }
            catch (Exception ex)
            {
                // Gère les exceptions inattendues
                return StatusCode(StatusCodes.Status500InternalServerError, $"Erreur lors de l'ajout du patient : {ex.Message}");
            }
        }
        [HttpGet("ByCategory/{categoryId:int}")]
        public async Task<IActionResult> GetMedicationsByCategory(int categoryId)
        {
            try
            {
                var medications = await medicamentRepos.GetMedicationsByCategory(categoryId);

                if (medications == null || medications.Count == 0)
                {
                    return NotFound(new { Message = "No medications found for this category." });
                }

                return Ok(medications);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data: {ex.Message}");
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Medicament>> UpdateMedi(int id, [FromBody] Medicament medicament)
        {
            try
            {
                if (id != medicament.MedicamentId)
                    return BadRequest("Medicament ID mismatch");

                var medicamentToUpdate = await medicamentRepos.GetById(id);

                if (medicamentToUpdate == null)
                    return NotFound($"Medicament with Id = {id} not found");

                return await medicamentRepos.UpdateMedicament(medicament);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error updating data");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Medicament>> DeleteMedi(int id)
        {
            try
            {
                var medicamentToDelete = await medicamentRepos.GetById(id);

                if (medicamentToDelete == null)
                {
                    return NotFound($"¨Medicament with Id = {id} not found");
                }
                return await medicamentRepos.DeleteMedicament(id);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error deleting data");
            }
        }
    }
}
