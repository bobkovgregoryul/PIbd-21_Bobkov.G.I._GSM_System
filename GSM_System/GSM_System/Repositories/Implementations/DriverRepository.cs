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

public class DriverRepository : IDriverRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public DriverRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }
    public void CreateDriver(Driver driver)
    {
        _logger.Information("Создание водителя: {LastName} {FirstName}", driver.LastName, driver.FirstName);
        _context.Drivers.Add(driver);
        _context.SaveChanges();
        _logger.Information("Водитель создан с Id={Id}", driver.Id);
    }

    public void DeleteDriver(int id)
    {
        _logger.Information("Удаление водителя с Id={Id}", id);
        var driver = _context.Drivers.Find(id) ?? throw new InvalidOperationException($"Водитель с Id={id} не найден");
        try
        {
            _context.Drivers.Remove(driver);
            _context.SaveChanges();
            _logger.Information("Водитель с Id={Id} удален", id);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23503" })
        {
            _context.ChangeTracker.Clear();
            _logger.Warning(ex, "Не удалось удалить водителя с Id={Id}: запись используется в другой таблице", id);
            throw new InvalidOperationException("Нельзя удалить водителя, так как он используется в другой таблице.");
        }
    }

    public Driver ReadDriverById(int id)
    {
        _logger.Information("Получение водителя по Id={Id}", id);
        return _context.Drivers.AsNoTracking().FirstOrDefault(d => d.Id == id)
            ?? throw new InvalidOperationException($"Водитель с Id={id} не найден");
    }

    public IEnumerable<Driver> ReadDrivers()
    {
        _logger.Information("Запрос списка водителей");
        return _context.Drivers.AsNoTracking().ToList();
    }

    public void UpdateDriver(Driver driver)
    {
        _logger.Information("Обновление водителя с Id={Id}", driver.Id);
        _context.Drivers.Update(driver);
        _context.SaveChanges();
        _logger.Information("Водитель с Id={Id} обновлен", driver.Id);
    }
}
