using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Entities;

public class RouteSheet
{
    [Key]
    public int Id { get; private set; }

    [Required]
    public DateTime StartDate { get; private set; }

    [Required]
    public DateTime EndDate { get; private set; }

    [Required]
    public float FuelConsumption { get; private set; }

    [ForeignKey(nameof(Car))]
    public int CarId { get; private set; }
    public Car? Car { get; private set; }

    [ForeignKey(nameof(Driver))]
    public int DriverId { get; private set; }
    public Driver? Driver { get; private set; }

    [Browsable(false)]
    public ICollection<Trip> Routes { get; private set; } = [];

    [NotMapped]
    public string RouteIds => string.Join(", ", Routes.Select(t => t.RouteId));

    [NotMapped]
    public string RoutesInfo => string.Join(", ", Routes.Select(t =>
        t.Route != null ? $"{t.Route.StartPoint} — {t.Route.EndPoint}" : t.RouteId.ToString()));

    protected RouteSheet() { }

    public static RouteSheet CreateOperation(int id, DateTime startDate, DateTime endDate, float fuelConsumption, int carId, int driverId, IEnumerable<Trip> routes)
    {
        return new RouteSheet
        {
            Id = id,
            StartDate = startDate,
            EndDate = endDate,
            FuelConsumption = fuelConsumption,
            CarId = carId,
            DriverId = driverId,
            Routes = routes?.ToList() ?? []
        };
    }
}