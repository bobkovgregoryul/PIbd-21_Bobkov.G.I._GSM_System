using GSM_System.Entities;
using GSM_System.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Repositories.Implementations;

public class DriverRepository : IDriverRepository
{
    public void CreateDriver(Driver driver)
    {
    }

    public void DeleteDriver(int id)
    {
    }

    public Driver ReadDriverById(int id)
    {
        return Driver.CreateEntity(id, string.Empty, string.Empty, LicenseType.None);
    }

    public IEnumerable<Driver> ReadDrivers()
    {
        return [];
    }

    public void UpdateDriver(Driver driver)
    {
    }
}
