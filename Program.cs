using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProjetBackend.Model;
using ProjetBackend.Model.Repos;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Ajouter CORS pour autoriser les requêtes depuis votre frontend Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
        policy.WithOrigins("http://localhost:4200") // Frontend Angular
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// Ajouter les services nécessaires à l'application
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Connexion à la base de données SQL Server
var cnx = builder.Configuration.GetConnectionString("dbcon");
builder.Services.AddScoped<IPatientRepos, PatientRepos>();
builder.Services.AddScoped<IVisiteRepos, VisiteRepos>();
builder.Services.AddScoped<IOrdonnaceRepos, OrdonnanceRepos>();
builder.Services.AddScoped<IMedicamentRepos, MedicamentRepos>();
builder.Services.AddScoped<ICategorieRepos, CategorieRepos>();

builder.Services.AddDbContext<ProjetBackendContext>(
    options => options.UseSqlServer(cnx));

// Ajouter Identity pour la gestion des utilisateurs et rôles
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ProjetBackendContext>()
    .AddDefaultTokenProviders();

// Ajouter la configuration d'authentification JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters
    {
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"])),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Configuration de Swagger pour tester l'API en mode développement
builder.Services.AddSwaggerGen();

var app = builder.Build();

// En mode développement, activer Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Appliquer la politique CORS définie précédemment
app.UseCors("AllowAngularApp");

// Middleware pour l'authentification et l'autorisation
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication(); // L'authentification avant l'autorisation
app.UseAuthorization();



using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    // Create roles if they don't exist
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }
    if (!await roleManager.RoleExistsAsync("Medecin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Medecin"));
    }


    // Create admin user if it doesn't exist
    var adminEmail = "admin@gmail.com";
    var adminPassword = "Admin1234$";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        adminUser = new ApplicationUser { UserName = adminEmail, Email = adminEmail, Role = "Admin" };
        await userManager.CreateAsync(adminUser, adminPassword);
        await userManager.AddToRoleAsync(adminUser, "Admin");  // Add to Admin role
    }

}
// Mapping des contrôleurs
app.MapControllers();
// Lancer l'application
app.Run();
