using GSM_System.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Repositories;

public interface IRefillRepository
{
    IEnumerable<Refill> ReadRefills(DateTime? dateFrom = null, DateTime? dateTo = null, int? fuelStationId = null, int? carId = null);
    void CreateRefill(Refill refill);
    void DeleteRefill(int id);
}
