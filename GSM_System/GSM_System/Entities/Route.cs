using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Entities;

public class Route
{
    [Key]
    public int Id { get; private set; }

    [Required]
    [Column(TypeName = "varchar(255)")]
    public string StartPoint { get; private set; } = string.Empty;

    [Required]
    [Column(TypeName = "varchar(255)")]
    public string EndPoint { get; private set; } = string.Empty;

    [Required]
    public float Distance { get; private set; }

    protected Route() { }

    public static Route CreateEntity(int id, string startPoint, string endPoint, float distance)
    {
        return new Route
        {
            Id = id,
            StartPoint = startPoint ?? string.Empty,
            EndPoint = endPoint ?? string.Empty,
            Distance = distance
        };
    }
}
