using GSM_System.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Repositories.Implementations;

public class RefillRepository : IRefillRepository
{
    public void CreateRefill(Refill refill)
    {
    }

    public void DeleteRefill(int id)
    {
    }

    public IEnumerable<Refill> ReadRefills(DateTime? dateFrom = null, DateTime? dateTo = null, int? fuelStationId = null, int? carId = null)
    {
        return [];
    }
}
