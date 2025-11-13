using ProjetBackend.Model;

namespace ProjetBackend.Model.Repos
{
    public interface IVisiteRepos
    {
        Task<Visite> AddVisite(Visite visite); 
        Task<Visite> DeleteVisite(int id); 
        Task<List<Visite>> GetAll(); 
        Task<Visite> GetById(int id); 
        Task<Visite> GetByMotif(string motif); 
        //Task<Visite> UpdateVisite(Visite visite); 
       
        Task<List<Visite>> GetVisitesByPatient(int patientId); 
        Task<List<Visite>> GetVisitesByUserId(Guid userId);
        Task<int> GetTotalVisitsByUserIdAsync(Guid userId);
    
    }
}
