using Microsoft.EntityFrameworkCore;
using ProjetBackend.Model.Repos;
using ProjetBackend.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjetBackend.Model.Repos
{
    public class OrdonnanceRepos : IOrdonnaceRepos
    {
        private readonly ProjetBackendContext _context;

        public OrdonnanceRepos(ProjetBackendContext context)
        {
            _context = context;
        }

        // Récupère un médicament par son ID
        public async Task<Medicament> GetMedicamentById(int id)
        {
            return await _context.Medicaments
                .Include(m => m.Categorie) // Inclut la catégorie si nécessaire
                .FirstOrDefaultAsync(m => m.MedicamentId == id);
        }

        // Ajoute une nouvelle ordonnance avec vérification des médicaments associés
        public async Task<Ordonnance> AddOrdonnance(Ordonnance ordonnance)
        {
            // Vérifiez que les IDs des médicaments sont valides
            if (ordonnance.MedicamentIds == null || !ordonnance.MedicamentIds.Any())
            {
                throw new ArgumentException("Aucun médicament spécifié pour l'ordonnance.");
            }

            var medicaments = new List<Medicament>();

            foreach (var medicamentId in ordonnance.MedicamentIds)
            {
                var medicament = await _context.Medicaments.FindAsync(medicamentId);
                if (medicament == null)
                {
                    throw new Exception($"Le médicament avec l'ID {medicamentId} n'existe pas.");
                }
                medicaments.Add(medicament);
            }

            // Lie les médicaments à l'ordonnance
            ordonnance.Medicaments = medicaments;

            // Ajoute l'ordonnance au contexte
            await _context.Ordonnances.AddAsync(ordonnance);
            await _context.SaveChangesAsync();
            return ordonnance;
        }

        // Supprime une ordonnance par son ID
        public async Task<Ordonnance> DeleteOrdonnance(int id)
        {
            var ordonnance = await _context.Ordonnances
                .FirstOrDefaultAsync(o => o.OrdonnanceId == id);

            if (ordonnance == null)
            {
                return null;
            }

            _context.Ordonnances.Remove(ordonnance);
            await _context.SaveChangesAsync();
            return ordonnance;
        }

        // Récupère toutes les ordonnances avec leurs médicaments associés
        public async Task<List<Ordonnance>> GetAll()
        {
            return await _context.Ordonnances
                .Include(o => o.Medicaments) // Inclut les médicaments associés
                .ThenInclude(m => m.Categorie) // Optionnel : Inclut également la catégorie des médicaments
                .ToListAsync();
        }

        // Récupère une ordonnance par son ID avec les médicaments associés
        public async Task<Ordonnance> GetById(int id)
        {
            return await _context.Ordonnances
                .Include(o => o.Medicaments) // Inclut les médicaments associés
                .FirstOrDefaultAsync(o => o.OrdonnanceId == id);
        }

        // Met à jour une ordonnance existante
        public async Task<Ordonnance> UpdateOrdonnance(Ordonnance ordonnance)
        {
            var existingOrdonnance = await _context.Ordonnances
                .Include(o => o.Medicaments) // Inclut les médicaments actuels pour la mise à jour
                .FirstOrDefaultAsync(o => o.OrdonnanceId == ordonnance.OrdonnanceId);

            if (existingOrdonnance == null)
            {
                return null;
            }

            // Met à jour les propriétés de l'ordonnance
            existingOrdonnance.DateCreation = ordonnance.DateCreation;
            existingOrdonnance.Dosage = ordonnance.Dosage;


            // Met à jour les médicaments associés si nécessaire
            if (ordonnance.MedicamentIds != null && ordonnance.MedicamentIds.Any())
            {
                var medicaments = new List<Medicament>();

                foreach (var medicamentId in ordonnance.MedicamentIds)
                {
                    var medicament = await _context.Medicaments.FindAsync(medicamentId);
                    if (medicament == null)
                    {
                        throw new Exception($"Le médicament avec l'ID {medicamentId} n'existe pas.");
                    }
                    medicaments.Add(medicament);
                }

                existingOrdonnance.Medicaments = medicaments;
            }

            _context.Ordonnances.Update(existingOrdonnance);
            await _context.SaveChangesAsync();
            return existingOrdonnance;
        }
    }
}
