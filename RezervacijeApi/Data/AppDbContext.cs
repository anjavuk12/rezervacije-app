using Microsoft.EntityFrameworkCore;
using RezervacijeApi.Models;

namespace RezervacijeApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Rezervacija> Rezervacije { get; set; }
    }
}