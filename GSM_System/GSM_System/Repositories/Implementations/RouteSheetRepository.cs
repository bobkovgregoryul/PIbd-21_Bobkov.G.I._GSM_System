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

public class RouteSheetRepository : IRouteSheetRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public RouteSheetRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }
    public void CreateTrip(RouteSheet routeSheet)
    {
        _logger.Information("Начало транзакции создания маршрутного листа: CarId={CarId}, DriverId={DriverId}, Маршрутов={Count}",
             routeSheet.CarId, routeSheet.DriverId, routeSheet.Routes.Count);

        using var transaction = _context.Database.BeginTransaction();
        try
        {
            var trips = routeSheet.Routes
                .DistinctBy(t => t.RouteId)
                .ToList();

            var sheetToSave = RouteSheet.CreateOperation(
                0,
                routeSheet.StartDate,
                routeSheet.EndDate,
                routeSheet.FuelConsumption,
                routeSheet.CarId,
                routeSheet.DriverId,
                []);

            _context.RouteSheets.Add(sheetToSave);
            _context.SaveChanges();

            foreach (var trip in trips)
            {
                _context.Trips.Add(Trip.CreateElement(sheetToSave.Id, trip.RouteId));
            }
            _context.SaveChanges();

            transaction.Commit();
            _logger.Information("Транзакция успешно завершена. Создан маршрутный лист Id={Id}", sheetToSave.Id);
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при создании маршрутного листа. Транзакция отменена");
            throw;
        }
    }

    public IEnumerable<RouteSheet> ReadTrips(DateTime? dateFrom = null, DateTime? dateTo = null, int? carId = null, int? driverId = null, int? routeId = null)
    {
        _logger.Information("Запрос маршрутных листов");

        var query = _context.RouteSheets
            .Include(rs => rs.Car)
            .Include(rs => rs.Driver)
            .Include(rs => rs.Routes)
            .ThenInclude(t => t.Route)
            .AsNoTracking()
            .AsQueryable();

        if (dateFrom.HasValue)
            query = query.Where(rs => rs.StartDate >= dateFrom.Value);
        if (dateTo.HasValue)
            query = query.Where(rs => rs.EndDate <= dateTo.Value);
        if (carId.HasValue)
            query = query.Where(rs => rs.CarId == carId.Value);
        if (driverId.HasValue)
            query = query.Where(rs => rs.DriverId == driverId.Value);
        if (routeId.HasValue)
            query = query.Where(rs => rs.Routes.Any(t => t.RouteId == routeId.Value));

        return query.ToList();
    }
    public void DeleteTrip(int id)
    {
        _logger.Information("Удаление маршрутного листа с Id={Id}", id);
        var sheet = _context.RouteSheets.Find(id) ?? throw new InvalidOperationException($"Маршрутный лист с Id={id} не найден");
        _context.RouteSheets.Remove(sheet);
        _context.SaveChanges();
        _logger.Information("Маршрутный лист с Id={Id} удален", id);
    }
}
