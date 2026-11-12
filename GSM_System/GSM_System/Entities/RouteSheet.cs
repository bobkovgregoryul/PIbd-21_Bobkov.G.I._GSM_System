using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Entities;

public class RouteSheet
{
    public int Id { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public float FuelConsumption { get; private set; }
    public int CarId { get; private set; }
    public int DriverId { get; private set; }
    public IEnumerable<Trip> Routes { get; private set; } = [];
    public static RouteSheet CreateOperation(int id, DateTime startDate,  DateTime endDate, float fuelConsumption, int carId, int driverId, IEnumerable<Trip> routes)
    {
        return new RouteSheet
        {
            Id = id,
            StartDate = startDate,
            EndDate = endDate,
            FuelConsumption = fuelConsumption,
            CarId = carId,
            DriverId = driverId,
            Routes = routes ?? []
        };
    }
}
