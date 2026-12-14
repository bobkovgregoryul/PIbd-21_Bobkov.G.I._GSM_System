using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Entities;

public class Trip
{
    public int RouteSheetId { get; private set; }
    public int RouteId { get; private set; }
    public static Trip CreateElement(int  routeSheetId, int routeId)
    {
        return new Trip
        {
            RouteSheetId = routeSheetId,
            RouteId = routeId
        };
    }
}
