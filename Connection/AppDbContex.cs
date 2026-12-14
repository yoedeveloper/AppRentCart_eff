using Microsoft.EntityFrameworkCore;
using rentcart.models;
namespace rentcart.connection;
public class AppDbContext(string dbpath): DbContext
{
    private readonly string   _dbpath = dbpath;

    public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data SourCe={_dbpath}");
    }

   
    
}