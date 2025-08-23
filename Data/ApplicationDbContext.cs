using Microsoft.EntityFrameworkCore;
using netdemoPC1_VilchezGuardia_JF.Models;

namespace netdemoPC1_VilchezGuardia_JF.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<ProductoCredito> ProductosCredito { get; set; }
    }
}
