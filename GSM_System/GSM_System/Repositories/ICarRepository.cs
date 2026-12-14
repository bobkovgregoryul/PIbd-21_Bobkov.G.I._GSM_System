using GSM_System.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Repositories;

public interface ICarRepository
{
    IEnumerable<Car> ReadCars();
    Car ReadCarById(int id);
    void CreateCar(Car car);
    void UpdateCar(Car car);
    void DeleteCar(int id);
}
