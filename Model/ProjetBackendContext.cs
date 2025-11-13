
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ProjetBackend.Model
{
    public class ProjetBackendContext: IdentityDbContext<ApplicationUser>

    {

        public ProjetBackendContext(DbContextOptions options) : base(options)
        {


        }
        public DbSet<Medecin> Medecins { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Visite> Visites { get; set; }
        public DbSet<Ordonnance> Ordonnances { get; set; }
        public DbSet<Medicament> Medicaments { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        




    }
}
