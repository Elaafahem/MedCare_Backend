
using Microsoft.EntityFrameworkCore;
using ProjetBackend.Model.Repos;
using ProjetBackend.Model;

namespace ProjetBackend.Model.Repos
{
    public class MedicamentRepos : IMedicamentRepos
    {
        private readonly ProjetBackendContext context;

        public MedicamentRepos(ProjetBackendContext context)
        {
            this.context = context;
        }
        public async Task<Medicament> AddMedicament(Medicament medicament)
        {
            var result = await context.Medicaments.AddAsync(medicament);
            context.SaveChanges();
            return result.Entity;
        }
        public async Task<List<Medicament>> GetMedicationsByCategory(int categoryId)
        {
            return await context.Medicaments
                .Where(m => m.CategorieId == categoryId)
                .Include(m => m.Categorie) // Include the category details if needed
                .ToListAsync();
        }
        public async Task<Medicament> DeleteMedicament(int id)
        {
            var result = await context.Medicaments
                .FirstOrDefaultAsync(e => e.MedicamentId == id);
            if (result != null)
            {
                context.Medicaments.Remove(result);
                await context.SaveChangesAsync();
                return result;
            }

            return null;
        }

        public async Task<List<Medicament>> GetAll()
        {

            var r = await context.Medicaments.
                                            Include(s => s.Categorie) // Inclure les données de la catégorie
                                            .ToListAsync();
            return r;
        }

        public async Task<Medicament> GetById(int id)
        {
            var result = await context.Medicaments.Include(s => s.Categorie) // Inclure les données de la catégorie
                             .FirstOrDefaultAsync(s => s.MedicamentId == id);
            return result;
        }

        public async Task<Medicament> UpdateMedicament(Medicament medicament)
        {
            var existingMedicament = await context.Medicaments.FirstOrDefaultAsync(p => p.MedicamentId == medicament.MedicamentId);

            if (existingMedicament == null) return null;

            existingMedicament.Nom = medicament.Nom;
            existingMedicament.Description = medicament.Description;

            context.Medicaments.Update(existingMedicament);
            await context.SaveChangesAsync();

            return existingMedicament;
        }


        public async Task<List<Medicament>> GetMedicamentsByUserId(Guid utilisateurId)
        {
            // Récupérer les catégories de cet utilisateur
            var categories = await context.Categories
                .Where(c => c.UserId == utilisateurId)
                .ToListAsync(); // Obtenir les catégories en mémoire

            if (categories == null || !categories.Any())
            {
                return new List<Medicament>(); // Retourner une liste vide si l'utilisateur n'a pas de catégories
            }

            // Récupérer les médicaments associés à ces catégories
            var medicaments = await context.Medicaments
                .Where(m => categories.Select(c => c.CategorieId).Contains(m.CategorieId)) // Utiliser Contains après avoir récupéré les catégories
                .ToListAsync(); // Exécuter la requête pour récupérer les médicaments

            return medicaments;
        }



    }
}
