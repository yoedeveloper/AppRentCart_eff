using System.Linq;
using Microsoft.Data.Sqlite;
using rentcart.models;
using rentcart.connection;

namespace rentcart.Repository;

public class vehiculoRepository(AppDbContext dbContext)
{
    private readonly AppDbContext _dbContext = dbContext;

    public List<Vehiculo> FindAll()
    {
        List<Vehiculo> vehiculos = _dbContext.Vehiculos.ToList();
        return vehiculos;
    }


    public bool ExistOne()
    {
        return _dbContext.Vehiculos.Any();
    }


    public int Create(string tipo, string marcaNombre, string placa, int lanzamiento)
    {
       Vehiculo vehiculo = new() { Tipo = tipo, MarcaNombre = marcaNombre, Placa = placa,Lanzamiento = lanzamiento};
        _dbContext.Add(vehiculo);
        return _dbContext.SaveChanges();
    }

    public int Update(int id, string tipo, string marcaNombre, string placa, int lanzamiento)
    {
       var vehiculo = _dbContext.Vehiculos.FirstOrDefault(b => b.Id == id);
        if (vehiculo is null) return 0;
        vehiculo.Tipo = tipo;
        vehiculo.MarcaNombre = marcaNombre;
        vehiculo.Placa = placa;
        vehiculo.Lanzamiento= lanzamiento;
        return _dbContext.SaveChanges();
    }

    public int Delete(int id)
    {
       var vehiculo = _dbContext.Vehiculos.FirstOrDefault(b => b.Id==id);
        if (vehiculo is  null) return 0;
        _dbContext.Vehiculos.Remove(vehiculo);
        _dbContext.SaveChanges();
        return 1;
    }
}
    