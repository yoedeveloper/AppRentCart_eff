using rentcart.models;
using rentcart.Repository;

namespace rentcart.service;

public class VehiculoService(vehiculoRepository vehiculoRepository)
{
    private readonly vehiculoRepository _vehiculoRepository = vehiculoRepository;

    public List<Vehiculo> FindAll()
    {
        return _vehiculoRepository.FindAll();
    }

    public bool ExistOne()
    {
        return _vehiculoRepository.ExistOne();
    }

   
    public int Delete(int id)
    {
        return _vehiculoRepository.Delete(id);
    }

    public int Create(string tipo, string marca_NOMBRE, string placa, int lanzamiento)
    {
        return _vehiculoRepository.Create(tipo, marca_NOMBRE, placa, lanzamiento);
    }

    public int Update(int id, string tipo, string marca_NOMBRE, string placa, int lanzamiento)
    {
        return _vehiculoRepository.Update(id, tipo, marca_NOMBRE, placa, lanzamiento);
    }
}