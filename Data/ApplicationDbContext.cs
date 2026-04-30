using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebAppIndustriaJFTDS_II_26_I.Data
{
    public class ApplicationDbContext: IdentityDbContext
    {
        public ApplicationDbContext()
        {
        }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options) : base(options) { 
        }
        public DbSet<WebAppIndustriaJFTDS_II_26_I.Models.Entidades.Colaborador> Colaborador { get; set; }
        public DbSet<WebAppIndustriaJFTDS_II_26_I.Models.Entidades.Empresa> Empresa { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
            "Server=DESKTOP-BTOPGH5\\SQLEXPRESS;" +
            "Database=DBIndustriasJFTDS_II_26_I;" +
            "User Id=sa;" +
            "Password=admin;" +
            "MultipleActiveResultSets=True;" +
            "Encrypt=False;");
        }



    }
}
