using Microsoft.EntityFrameworkCore;
using SmartCRM.Models;

namespace SmartCRM.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options
    ) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
}