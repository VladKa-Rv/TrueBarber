using Microsoft.EntityFrameworkCore;
using TrueBarber.Models;

namespace TrueBarber.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Owner> Owners { get; set; }
        public DbSet<Barber> Barbers { get; set; }
        public DbSet<Barbershop> Barbershops { get; set; }
        public DbSet<Service> Services { get; set; }
    }
}