using GSM_System.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Entities;

public class Car
{
    public int Id { get; private set; }
    public string Brand { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public CarType CarType { get; private set; }
    public LicenseType LicenseType { get; private set; }
    public float ConsumptionRate { get; private set; }
    public static Car CreateEntity (int id, string brand, string model, CarType carType,  LicenseType licenseType, float consumptionRate)
    {
        return new Car
        {
            Id = id,
            Brand = brand ?? string.Empty,
            Model = model ?? string.Empty,
            CarType = carType,
            LicenseType = licenseType,
            ConsumptionRate = consumptionRate
        };
    }
}
