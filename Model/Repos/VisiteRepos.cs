using Microsoft.EntityFrameworkCore;
using ProjetBackend.Model;
using ProjetBackend.DTO;

namespace ProjetBackend.Model.Repos
{
    public class VisiteRepos : IVisiteRepos
    {
        private readonly ProjetBackendContext context;

        public VisiteRepos(ProjetBackendContext context)
        {
            this.context = context;
        }

        public async Task<Visite> AddVisite(Visite visite)
        {
            try
            {
                // Associer l'ordonnance si elle existe
                if (visite.OrdonnaceId != null)
                {
                    var ordonnance = await context.Ordonnances
                        .Include(o => o.Medicaments)
                        .FirstOrDefaultAsync(o => o.OrdonnanceId == visite.OrdonnaceId);

                    if (ordonnance == null)
                    {
                        throw new Exception($"L'ordonnance avec l'ID {visite.OrdonnaceId} n'existe pas.");
                    }

                    visite.Ordonnance = ordonnance;
                }

                var result = await context.Visites.AddAsync(visite);
                await context.SaveChangesAsync();
                return result.Entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de l'ajout de la visite : {ex.Message}");
            }
        }

        public async Task<Visite> DeleteVisite(int id)
        {
            var visite = await context.Visites.FindAsync(id);
            if (visite == null) return null;

            context.Visites.Remove(visite);
            await context.SaveChangesAsync();

            return visite;
        }

        public async Task<List<Visite>> GetAll()
        {
            return await context.Visites
                .Include(v => v.Ordonnance)
                    .ThenInclude(o => o.Medicaments)
                    .ThenInclude(m => m.Categorie)
                .Include(v => v.Patient)
                .ToListAsync();
        }

        public async Task<Visite> GetById(int id)
        {
            return await context.Visites
                .Include(v => v.Ordonnance)
                    .ThenInclude(o => o.Medicaments)
                    .ThenInclude(m => m.Categorie)
                .Include(v => v.Patient)
                .FirstOrDefaultAsync(v => v.VisiteId == id);
        }

        public async Task<Visite> GetByMotif(string name)
        {
            return await context.Visites
                .FirstOrDefaultAsync(v => v.Motif == name);
        }

        public async Task<List<Visite>> GetVisitesByPatient(int patientId)
        {
            return await context.Visites
                .Where(v => v.PatientId == patientId)
                .Include(v => v.Ordonnance)
                .Include(v => v.Patient)
                .ToListAsync();
        }

        public async Task<List<Visite>> GetVisitesByUserId(Guid userId)
        {
            return await context.Visites
                .Where(v => v.Patient != null && v.Patient.UserId == userId)  // Filtering based on UserId (Guid)
                .Include(v => v.Ordonnance)  // Including related Ordonnance entity
                .Include(v => v.Patient)    // Including related Patient entity
                .ToListAsync();
        }

        public async Task<int> GetTotalVisitsByUserIdAsync(Guid userId)
        {
            return await context.Visites
                .Include(v => v.Patient) // Ensure Patient is loaded
                .Where(v => v.Patient != null && v.Patient.UserId == userId) // Filter by UserId (Guid)
                .CountAsync(); // Count the visits for the user
        }




    }
}
