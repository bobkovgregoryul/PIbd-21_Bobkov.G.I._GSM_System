using GSM_System.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Repositories.Implementations;

public class RouteRepository : IRouteRepository
{
    public void CreateRoute(Route route)
    {
    }

    public void DeleteRoute(int id)
    {
    }

    public Route ReadRouteById(int id)
    {
        return Route.CreateEntity(0, string.Empty, string.Empty, 0);
    }

    public IEnumerable<Route> ReadRoutes()
    {
        return [];
    }

    public void UpdateRoute(Route route)
    {
    }
}
