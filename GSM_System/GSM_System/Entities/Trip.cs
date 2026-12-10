using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Entities;

public class Trip
{
    [ForeignKey(nameof(RouteSheet))]
    public int RouteSheetId { get; private set; }
    public RouteSheet? RouteSheet { get; private set; }

    [ForeignKey(nameof(Route))]
    public int RouteId { get; private set; }
    public Route? Route { get; private set; }

    protected Trip() { }

    public static Trip CreateElement(int routeSheetId, int routeId)
    {
        return new Trip
        {
            RouteSheetId = routeSheetId,
            RouteId = routeId
        };
    }
}
