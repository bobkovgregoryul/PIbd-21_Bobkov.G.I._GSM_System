using GSM_System.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Repositories;

public interface IFuelStationRepository
{
    IEnumerable<FuelStation> ReadFuelStations();
    FuelStation ReadFuelStationById(int id);
    void CreateFuelStation(FuelStation fuelStation);
    void UpdateFuelStation(FuelStation fuelStation);
    void DeleteFuelStation(int id);
}
