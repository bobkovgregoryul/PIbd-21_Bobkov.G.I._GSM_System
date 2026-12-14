using GSM_System.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Repositories;

public interface IDriverRepository
{
    IEnumerable<Driver> ReadDrivers();
    Driver ReadDriverById(int id);
    void CreateDriver(Driver driver);
    void UpdateDriver(Driver driver);
    void DeleteDriver(int id);
}
