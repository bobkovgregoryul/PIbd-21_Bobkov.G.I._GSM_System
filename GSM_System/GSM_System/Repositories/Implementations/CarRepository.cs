using GSM_System.Entities;
using GSM_System.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Repositories.Implementations;

public class CarRepository : ICarRepository
{
    public void CreateCar(Car car)
    {
    }

    public void DeleteCar(int id)
    {
    }

    public Car ReadCarById(int id)
    {
        return Car.CreateEntity(0, string.Empty, string.Empty, CarType.None, LicenseType.None, 0);
    }

    public IEnumerable<Car> ReadCars()
    {
        return [];
    }

    public void UpdateCar(Car car)
    {
    }
}
