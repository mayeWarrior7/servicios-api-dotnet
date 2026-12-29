using Microsoft.EntityFrameworkCore;
using ServiciosApi.Models;

namespace ServiciosApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Establecimiento> Establecimientos => Set<Establecimiento>();
}
