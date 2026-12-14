using GSM_System.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Entities;

public class FuelStation
{
    [Key]
    public int Id { get; private set; }

    [Required]
    [Column(TypeName = "varchar(255)")]
    public string Name { get; private set; } = string.Empty;

    [Required]
    public FuelType Type { get; private set; }

    [Required]
    public float PricePerLiter { get; private set; }

    [Required]
    public float Amount { get; private set; } 

    protected FuelStation() { }

    public static FuelStation CreateEntity(int id, string name, FuelType type, float pricePerLiter, float amount)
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

    public override string ToString() => $"{Name} ({Type})";
}
