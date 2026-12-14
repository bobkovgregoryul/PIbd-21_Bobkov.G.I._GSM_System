using GSM_System.Data;
using GSM_System.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Repositories.Implementations;

public class RefillRepository : IRefillRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public RefillRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }
    public void CreateRefill(Refill refill)
    {
        _logger.Information("Регистрация заправки: CarId={CarId}, FuelStationId={StationId}, Quantity={Quantity}",
            refill.CarId, refill.FuelStationId, refill.Quantity);
        _context.Refills.Add(refill);
        _context.SaveChanges();
        _logger.Information("Заправка создана с Id={Id}", refill.Id);
    }

    public void DeleteRefill(int id)
    {
        _logger.Information("Удаление заправки с Id={Id}", id);
        var refill = _context.Refills.Find(id) ?? throw new InvalidOperationException($"Заправка с Id={id} не найдена");
        _context.Refills.Remove(refill);
        _context.SaveChanges();
        _logger.Information("Заправка с Id={Id} удалена", id);
    }

    public IEnumerable<Refill> ReadRefills(DateTime? dateFrom = null, DateTime? dateTo = null, int? fuelStationId = null, int? carId = null)
    {
        _logger.Information("Запрос списка заправок с фильтрами: DateFrom={DateFrom}, DateTo={DateTo}, FuelStationId={FuelStationId}, CarId={CarId}",
            dateFrom, dateTo, fuelStationId, carId);

        var query = _context.Refills
            .Include(r => r.Car)
            .Include(r => r.FuelStation)
            .AsNoTracking()
            .AsQueryable();

        if (dateFrom.HasValue)
            query = query.Where(r => r.RefillDate >= dateFrom.Value);
        if (dateTo.HasValue)
            query = query.Where(r => r.RefillDate <= dateTo.Value);
        if (fuelStationId.HasValue)
            query = query.Where(r => r.FuelStationId == fuelStationId.Value);
        if (carId.HasValue)
            query = query.Where(r => r.CarId == carId.Value);

        return query.ToList();
    }
}
