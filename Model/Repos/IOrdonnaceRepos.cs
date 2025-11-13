using ProjetBackend.Model;

namespace ProjetBackend.Model.Repos
{
    public interface IOrdonnaceRepos
    {
        Task<List<Ordonnance>> GetAll();
        Task<Ordonnance> GetById(int id);

        Task<Ordonnance> AddOrdonnance(Ordonnance ordonnance);
        Task<Medicament> GetMedicamentById(int id);

        Task<Ordonnance> UpdateOrdonnance(Ordonnance ordonnance);
        Task<Ordonnance> DeleteOrdonnance(int id);
    }
}
