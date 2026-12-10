using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Entities;

public class Refill
{
    [Key]
    public int Id { get; private set; }

    [Required]
    public DateTime RefillDate { get; private set; }

    [Required]
    public float Quantity { get; private set; }

    [ForeignKey(nameof(FuelStation))]
    public int FuelStationId { get; private set; }
    public FuelStation? FuelStation { get; private set; }

    [ForeignKey(nameof(Car))]
    public int CarId { get; private set; }
    public Car? Car { get; private set; }

    protected Refill() { }

    public static Refill CreateOperation(int id, DateTime dateTime, float quantity, int fuelStationId, int carId)
    {
        return new Refill
        {
            Id = id,
            RefillDate = dateTime,
            Quantity = quantity,
            FuelStationId = fuelStationId,
            CarId = carId
        };
    }
}
