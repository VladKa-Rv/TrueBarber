using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TrueBarber.Models;

namespace TrueBarber.Data;

public class AppDbContext : IdentityUserContext<User>
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options
    ) : base(options)
    {

    }

    public DbSet<Barber> Barbers => Set<Barber>();

    public DbSet<Barbershop> Barbershops => Set<Barbershop>();

    public DbSet<Service> Services => Set<Service>();
}