using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Entities;

public class Refill
{
    public int Id { get; private set; }
    public DateTime RefillDate { get; private set; }
    public float Quantity { get; private set; }
    public int FuelStationId { get; private set; }
    public int CarId { get; private set; }
    public static Refill CreateOperation(int id, DateTime dateTime,  float quantity, int fuelStationId, int carId)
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
