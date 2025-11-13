using Microsoft.AspNetCore.Mvc;
using ProjetBackend.Model;

namespace ProjetBackend.Model.Repos
{
    public interface IMedicamentRepos
    {
        Task<List<Medicament>> GetAll();
        Task<Medicament> GetById(int id);

        Task<Medicament> AddMedicament(Medicament medicament);
        Task<List<Medicament>> GetMedicationsByCategory(int categoryId);
        Task<Medicament> UpdateMedicament(Medicament medicament);
        Task<Medicament> DeleteMedicament(int id);
        Task<List<Medicament>> GetMedicamentsByUserId(Guid utilisateurId);
    }
}
