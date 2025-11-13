
using Microsoft.EntityFrameworkCore;
using ProjetBackend.Model;

namespace ProjetBackend.Model.Repos
{
    public class CategorieRepos : ICategorieRepos
    {
        private readonly ProjetBackendContext context;

        public CategorieRepos(ProjetBackendContext context)
        {
            this.context = context;
        }
        public async Task<Categorie> AddCategorie(Categorie categorie)
        {
            var result = await context.Categories.AddAsync(categorie);
            context.SaveChanges();
            return result.Entity;
        }

        public async Task<Categorie> DeleteCategorie(int id)
        {

            var result = await context.Categories
               .FirstOrDefaultAsync(e => e.CategorieId == id);
            if (result != null)
            {
                context.Categories.Remove(result);
                await context.SaveChangesAsync();
                return result;
            }

            return null;
        }

        public async Task<List<Categorie>> GetAll()
        {
            var r = await context.Categories.ToListAsync();
            return r;
        }

        public async Task<Categorie> GetById(int id)
        {
            var result = await context.Categories.FindAsync(id);
            return result;
        }

        public async Task<Categorie> UpdateCategorie(Categorie categorie)
        {
            var existingCategorie = await context.Categories.FirstOrDefaultAsync(p => p.CategorieId == categorie.CategorieId);

            if (existingCategorie == null) return null;

            existingCategorie.Nom = categorie.Nom;



            context.Categories.Update(existingCategorie);
            await context.SaveChangesAsync();

            return existingCategorie;
        }
        public async Task<Categorie> GetByNom(string nom)
        {
            return await context.Categories.FirstOrDefaultAsync(c => c.Nom == nom);
        }


        public async Task<List<Categorie>> GetCategoriesByUserIdAsync(Guid userId)
        {
            Console.WriteLine($"Requête pour UserId : {userId}");
            return await context.Categories
                                 .Where(p => p.UserId == userId)
                                 .ToListAsync();
        }

    }
}
