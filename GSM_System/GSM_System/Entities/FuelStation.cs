using GSM_System.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Entities;

public class FuelStation
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public FuelType Type { get; private set; }
    public float PricePerLiter { get; private set; }
    public float Amount { get; private set; }
    public static FuelStation CreateEntity(int id, string name, FuelType type, float pricePerLiter,  float amount)
    {
        return new FuelStation
        {
            Id = id,
            Name = name ?? string.Empty,
            Type = type,
            PricePerLiter = pricePerLiter,
            Amount = amount
        };
    }
}
