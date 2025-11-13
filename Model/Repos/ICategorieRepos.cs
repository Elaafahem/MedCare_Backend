using ProjetBackend.Model;

namespace ProjetBackend.Model.Repos
{
    public interface ICategorieRepos
    {
        Task<List<Categorie>> GetAll();
        Task<Categorie> GetById(int id);

        Task<Categorie> AddCategorie(Categorie categorie);

        Task<Categorie> UpdateCategorie(Categorie categorie);
        Task<Categorie> DeleteCategorie(int id);
        Task<Categorie> GetByNom(string nom);
        Task<List<Categorie>> GetCategoriesByUserIdAsync(Guid userId);
    }
}
