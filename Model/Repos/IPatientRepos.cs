namespace ProjetBackend.Model.Repos
{
    public interface IPatientRepos
    {
        Task<List<Patient>> GetAll();
        Task<Patient> GetById(int id);

        Task<Patient> GetByName(string name);

        Task<Patient> AddPat(Patient patient);

        Task<Patient> UpdatePat(Patient patient);
        Task<Patient> DeletePat(int id);
        Task<List<Patient>> GetPatientsByUserIdAsync(Guid userId);
        Task<int> GetTotalPatientsAsync(Guid userId);

    }
}
