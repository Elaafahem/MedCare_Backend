
using Microsoft.EntityFrameworkCore;
using ProjetBackend.Model.Repos;
using ProjetBackend.Model;
using System;
using ProjetBackend.DTO;

namespace ProjetBackend.Model.Repos
{
    public class PatientRepos : IPatientRepos
    {
        private readonly ProjetBackendContext context;

        public PatientRepos(ProjetBackendContext context)
        {
            this.context = context;
        }

        public async Task<Patient> AddPat(Patient patient)
        {
            var result = await context.Patients.AddAsync(patient);
            context.SaveChanges();
            return result.Entity;
        }


        public async Task<Patient> DeletePat(int id)
        {
            var result = await context.Patients
                .FirstOrDefaultAsync(e => e.PatientId == id);
            if (result != null)
            {
                context.Patients.Remove(result);
                await context.SaveChangesAsync();
                return result;
            }

            return null;
        }


        public async Task<List<Patient>> GetAll()
        {

            var r = await context.Patients.ToListAsync();
            return r;
        }

        public async Task<Patient> GetById(int id)
        {
            var result = await context.Patients.FindAsync(id);
            return result;
        }

        public async Task<Patient> GetByName(string name)
        {
            var p = await context.Patients
                .Where(e => e.Nom == name)
                .FirstOrDefaultAsync();

            return p;
        }
     


        public async Task<Patient> UpdatePat(Patient patient)
        {
            var existingPatient = await context.Patients.FirstOrDefaultAsync(p => p.PatientId == patient.PatientId);

            if (existingPatient == null) return null;

            existingPatient.Nom = patient.Nom;
            existingPatient.Prenom = patient.Prenom;
            existingPatient.Email = patient.Email;
            existingPatient.Adresse = patient.Adresse;
            existingPatient.DateNaiss = patient.DateNaiss;
            existingPatient.Tel = patient.Tel;

            context.Patients.Update(existingPatient);
            await context.SaveChangesAsync();

            return existingPatient;
        }

        public async Task<List<Patient>> GetPatientsByUserIdAsync(Guid userId)
        {
            Console.WriteLine($"Requête pour UserId : {userId}");
            return await context.Patients
                                 .Where(p => p.UserId == userId)
                                 .ToListAsync();
        }
        // Get total number of patients
        public async Task<int> GetTotalPatientsAsync(Guid userId)
        {
            return await context.Patients
                                 .Where(p => p.UserId == userId).CountAsync();
        }

    }
}
