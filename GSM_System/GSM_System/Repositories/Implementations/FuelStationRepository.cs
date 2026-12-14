using GSM_System.Data;
using GSM_System.Entities;
using GSM_System.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Repositories.Implementations;

public class FuelStationRepository : IFuelStationRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public FuelStationRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }
    public void CreateFuelStation(FuelStation fuelStation)
    {
        _logger.Information("Создание АЗС: {Name}, тип топлива: {Type}", fuelStation.Name, fuelStation.Type);
        _context.FuelStations.Add(fuelStation);
        _context.SaveChanges();
        _logger.Information("АЗС создана с Id={Id}", fuelStation.Id);
    }

    public void DeleteFuelStation(int id)
    {
        _logger.Information("Удаление АЗС с Id={Id}", id);
        var station = _context.FuelStations.Find(id) ?? throw new InvalidOperationException($"АЗС с Id={id} не найдена");
        try
        {
            _context.FuelStations.Remove(station);
            _context.SaveChanges();
            _logger.Information("АЗС с Id={Id} удалена", id);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23503" })
        {
            _context.ChangeTracker.Clear();
            _logger.Warning(ex, "Не удалось удалить АЗС с Id={Id}: запись используется в другой таблице", id);
            throw new InvalidOperationException("Нельзя удалить АЗС, так как она используется в другой таблице.");
        }
    }

    public FuelStation ReadFuelStationById(int id)
    {
        _logger.Information("Получение АЗС по Id={Id}", id);
        return _context.FuelStations.AsNoTracking().FirstOrDefault(fs => fs.Id == id)
            ?? throw new InvalidOperationException($"АЗС с Id={id} не найдена");
    }

    public IEnumerable<FuelStation> ReadFuelStations()
    {
        _logger.Information("Запрос списка АЗС");
        return _context.FuelStations.AsNoTracking().ToList();
    }

    public void UpdateFuelStation(FuelStation fuelStation)
    {
        _logger.Information("Обновление АЗС с Id={Id}", fuelStation.Id);
        _context.FuelStations.Update(fuelStation);
        _context.SaveChanges();
        _logger.Information("АЗС с Id={Id} обновлена", fuelStation.Id);
    }
}
