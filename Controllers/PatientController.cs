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
    public class PatientController : ControllerBase
    {
        private readonly IPatientRepos patientRepos;

        public PatientController(IPatientRepos patientRepos)
        {
            this.patientRepos = patientRepos;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<Patient> patients = await patientRepos.GetAll();
            return Ok(patients);

        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            Patient pat = await patientRepos.GetById(id);
            if (pat == null)
            {
                return BadRequest();

            }
            return Ok(pat);
        }
        [HttpGet("{name:alpha}")]
        public async Task<IActionResult> GetByName(string name)
        {
            Patient pat = await patientRepos.GetByName(name);
            if (pat == null)
            {
                return BadRequest("Patient Inexistant");

            }
            return Ok(pat);
        }
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Patient patient)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Retourne les erreurs de validation
            }

            var existingPatient = await patientRepos.GetByName(patient.Nom);
            if (existingPatient != null)
            {
                return BadRequest("Un patient avec le même nom existe déjà.");
            }

            try
            {
                // Récupérer le GUID de l'utilisateur connecté depuis le JWT
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!Guid.TryParse(userId, out Guid userGuid))
                {
                    return BadRequest("L'ID utilisateur est dans un format incorrect.");
                }

                // Assigner l'ID de l'utilisateur au patient
                patient.UserId = userGuid;

                // Ajouter le patient
                await patientRepos.AddPat(patient);

                // Retourner une réponse avec le patient créé
                return CreatedAtAction(nameof(GetById), new { id = patient.PatientId }, patient);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Erreur lors de l'ajout du patient : {ex.Message}");
            }
        }








        [HttpPut("{id:int}")]
        public async Task<ActionResult<Patient>> UpdatePat(int id, Patient patient)
        {
            try
            {
                if (id != patient.PatientId)
                    return BadRequest("Patient ID mismatch");

                var patientToUpdate = await patientRepos.GetById(id);

                if (patientToUpdate == null)
                    return NotFound($"Patient with Id = {id} not found");

                return await patientRepos.UpdatePat(patient);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error updating data");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Patient>> DeletePat(int id)
        {
            try
            {
                var patientToDelete = await patientRepos.GetById(id);

                if (patientToDelete == null)
                {
                    return NotFound($"¨Patient with Id = {id} not found");
                }

                return await patientRepos.DeletePat(id);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error deleting data");
            }
        }



        [HttpGet("patients-by-user")]

        public async Task<IActionResult> GetPatientsByUserId()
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

                // Récupérer les patients associés à l'utilisateur
                var patients = await patientRepos.GetPatientsByUserIdAsync(userGuid);

                if (patients == null || !patients.Any())
                {
                    return NotFound("Aucun patient trouvé pour cet utilisateur.");
                }

                return Ok(patients);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur serveur : {ex.Message}");
            }
        }
        // Get Total Patients
        [HttpGet("total")]
        public async Task<IActionResult> GetTotalPatients()
        {
            try
            {
                // Récupérer le UserId depuis le JWT
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized("Utilisateur non authentifié.");
                }

                if (!Guid.TryParse(userId, out Guid userGuid))
                {
                    return BadRequest("L'ID utilisateur est dans un format incorrect.");
                }
                var totalPatients = await patientRepos.GetTotalPatientsAsync(userGuid);

                

                return Ok(totalPatients);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur serveur : {ex.Message}");
            }
           
        }
       





    }
}