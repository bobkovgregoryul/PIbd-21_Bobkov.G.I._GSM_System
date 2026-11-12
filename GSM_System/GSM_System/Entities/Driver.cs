using GSM_System.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Entities;

public class Driver
{
    public int Id { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set;} = string.Empty;
    public LicenseType LicenseType { get; private set; }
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
}
