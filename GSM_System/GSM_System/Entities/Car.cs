using GSM_System.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Entities;

public class Car
{
    [Key]
    public int Id { get; private set; }

    [Required]
    [Column(TypeName = "varchar(255)")]
    public string Brand { get; private set; } = string.Empty;

    [Required]
    [Column(TypeName = "varchar(255)")]
    public string Model { get; private set; } = string.Empty;

    [Required]
    public CarType CarType { get; private set; }

    [Required]
    public LicenseType LicenseType { get; private set; }

    [Required]
    public float ConsumptionRate { get; private set; }

    protected Car() { }

    public static Car CreateEntity(int id, string brand, string model, CarType carType, LicenseType licenseType, float consumptionRate)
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

    public override string ToString() => $"{Brand} {Model}";
}
