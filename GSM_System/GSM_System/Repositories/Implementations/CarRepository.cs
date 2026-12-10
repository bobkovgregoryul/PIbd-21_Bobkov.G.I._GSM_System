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

public class CarRepository : ICarRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public CarRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }
    public void CreateCar(Car car)
    {
        _logger.Information("Создание автомобиля: {Brand} {Model}", car.Brand, car.Model);
        _context.Cars.Add(car);
        _context.SaveChanges();
        _logger.Information("Автомобиль создан с Id={Id}", car.Id);
    }

    public void DeleteCar(int id)
    {
        _logger.Information("Удаление автомобиля с Id={Id}", id);
        var car = _context.Cars.Find(id) ?? throw new InvalidOperationException($"Автомобиль с Id={id} не найден");
        try
        {
            _context.Cars.Remove(car);
            _context.SaveChanges();
            _logger.Information("Автомобиль с Id={Id} удален", id);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23503" })
        {
            _context.ChangeTracker.Clear();
            _logger.Warning(ex, "Не удалось удалить автомобиль с Id={Id}: запись используется в другой таблице", id);
            throw new InvalidOperationException("Нельзя удалить автомобиль, так как он используется в другой таблице.");
        }
    }

    public Car ReadCarById(int id)
    {
        _logger.Information("Получение автомобиля по Id={Id}", id);
        return _context.Cars.AsNoTracking().FirstOrDefault(c => c.Id == id)
            ?? throw new InvalidOperationException($"Автомобиль с Id={id} не найден");
    }

    public IEnumerable<Car> ReadCars()
    {
        _logger.Information("Запрос списка автомобилей");
        return _context.Cars.AsNoTracking().ToList();
    }

    public void UpdateCar(Car car)
    {
        _logger.Information("Обновление автомобиля с Id={Id}", car.Id);
        _context.Cars.Update(car);
        _context.SaveChanges();
        _logger.Information("Автомобиль с Id={Id} обновлен", car.Id);
    }
}
