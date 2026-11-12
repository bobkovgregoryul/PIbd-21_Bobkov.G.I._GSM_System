using GSM_System.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Repositories.Implementations;

public class RouteSheetRepository : IRouteSheetRepository
{
    public void CreateTrip(RouteSheet routeSheet)
    {
    }

    public IEnumerable<RouteSheet> ReadTrips(DateTime? dateFrom = null, DateTime? dateTo = null, int? carId = null, int? driverId = null, int? routeId = null)
    {
        return [];
    }
    public void DeleteTrip(int id)
    {
    }
}
