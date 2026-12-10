using GSM_System.Data;
using GSM_System.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Repositories.Implementations;

public class RouteRepository : IRouteRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public RouteRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }
    public void CreateRoute(Route route)
    {
        _logger.Information("Создание маршрута: {Start} - {End}", route.StartPoint, route.EndPoint);
        _context.Routes.Add(route);
        _context.SaveChanges();
        _logger.Information("Маршрут создан с Id={Id}", route.Id);
    }

    public void DeleteRoute(int id)
    {
        _logger.Information("Удаление маршрута с Id={Id}", id);
        var route = _context.Routes.Find(id) ?? throw new InvalidOperationException($"Маршрут с Id={id} не найден");
        try
        {
            _context.Routes.Remove(route);
            _context.SaveChanges();
            _logger.Information("Маршрут с Id={Id} удален", id);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23503" })
        {
            _context.ChangeTracker.Clear();
            _logger.Warning(ex, "Не удалось удалить маршрут с Id={Id}: запись используется в другой таблице", id);
            throw new InvalidOperationException("Нельзя удалить маршрут, так как он используется в другой таблице.");
        }
    }

    public Route ReadRouteById(int id)
    {
        _logger.Information("Получение маршрута по Id={Id}", id);
        return _context.Routes.AsNoTracking().FirstOrDefault(r => r.Id == id)
            ?? throw new InvalidOperationException($"Маршрут с Id={id} не найден");
    }

    public IEnumerable<Route> ReadRoutes()
    {
        _logger.Information("Запрос списка маршрутов");
        return _context.Routes.AsNoTracking().ToList();
    }

    public void UpdateRoute(Route route)
    {
        _logger.Information("Обновление маршрута с Id={Id}", route.Id);
        _context.Routes.Update(route);
        _context.SaveChanges();
        _logger.Information("Маршрут с Id={Id} обновлен", route.Id);
    }
}
