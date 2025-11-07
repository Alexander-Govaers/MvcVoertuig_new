using Microsoft.EntityFrameworkCore;
using MvcVoertuig.Models;

namespace MvcVoertuig.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Voertuig> Voertuigen { get; set; }

    }
}

