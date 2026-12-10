using GSM_System.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Entities;

public class Driver
{
    [Key]
    public int Id { get; private set; }

    [Required]
    [Column(TypeName = "varchar(255)")]
    public string FirstName { get; private set; } = string.Empty;

    [Required]
    [Column(TypeName = "varchar(255)")]
    public string LastName { get; private set; } = string.Empty;

    [Required]
    public LicenseType LicenseType { get; private set; }

    protected Driver() { }

    public static Driver CreateEntity(int id, string firstName, string lastName, LicenseType licenseType)
    {
        return new Driver
        {
            Id = id,
            FirstName = firstName ?? string.Empty,
            LastName = lastName ?? string.Empty,
            LicenseType = licenseType
        };
    }

    public override string ToString() => $"{LastName} {FirstName}";
}
