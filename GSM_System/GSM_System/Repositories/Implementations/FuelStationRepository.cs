using GSM_System.Entities;
using GSM_System.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Repositories.Implementations;

public class FuelStationRepository : IFuelStationRepository
{
    public void CreateFuelStation(FuelStation fuelStation)
    {
    }

    public void DeleteFuelStation(int id)
    {
    }

    public FuelStation ReadFuelStationById(int id)
    {
        return FuelStation.CreateEntity(0, string.Empty, FuelType.None, 0, 0);
    }

    public IEnumerable<FuelStation> ReadFuelStations()
    {
        return [];
    }

    public void UpdateFuelStation(FuelStation fuelStation)
    {
    }
}
