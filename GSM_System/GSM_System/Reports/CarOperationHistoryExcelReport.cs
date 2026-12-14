using GSM_System.Builders;
using GSM_System.Repositories;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GSM_System.Reports;

public class CarOperationsHistoryExcelReport
{
    private readonly ICarRepository _carRepository;
    private readonly IRefillRepository _refillRepository;
    private readonly IRouteSheetRepository _routeSheetRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly IRouteRepository _routeRepository;
    private readonly ILogger _logger;

    public CarOperationsHistoryExcelReport(
        ICarRepository carRepository,
        IRefillRepository refillRepository,
        IRouteSheetRepository routeSheetRepository,
        IDriverRepository driverRepository,
        IRouteRepository routeRepository,
        ILogger logger)
    {
        _carRepository = carRepository;
        _refillRepository = refillRepository;
        _routeSheetRepository = routeSheetRepository;
        _driverRepository = driverRepository;
        _routeRepository = routeRepository;
        _logger = logger;
    }

    public void Generate(string filePath, int carId, DateTime dateFrom, DateTime dateTo)
    {
        _logger.Information(
            "Формирование Excel-отчета истории операций по автомобилю CarId={CarId} за период {From:dd.MM.yyyy} - {To:dd.MM.yyyy}",
            carId, dateFrom, dateTo);

        try
        {
            if (dateFrom > dateTo)
                throw new InvalidOperationException("Начальная дата не может быть больше конечной.");

            var car = _carRepository.ReadCarById(carId)
                ?? throw new InvalidOperationException($"Автомобиль с Id={carId} не найден.");

            var from = dateFrom.Date;
            var to = dateTo.Date.AddDays(1).AddTicks(-1);

            var cars = _carRepository.ReadCars().ToList();
            var refills = _refillRepository.ReadRefills(from, to, carId: carId).ToList();
            var drivers = _driverRepository.ReadDrivers().ToList();
            var routes = _routeRepository.ReadRoutes().ToList();
            var sheets = _routeSheetRepository.ReadTrips(from, to)
                .Where(s => s.CarId == carId)
                .ToList();

            var refillRows = cars
                .Join(refills,
                      c => c.Id,
                      r => r.CarId,
                      (c, r) => new { Car = c, Refill = r })
                .Where(x => x.Car.Id == carId)
                .OrderBy(x => x.Refill.RefillDate)
                .Select((x, i) => new[]
                {
                    (i + 1).ToString(),
                    x.Refill.RefillDate.ToString("dd.MM.yyyy HH:mm"),
                    x.Refill.FuelStation?.Name ?? $"АЗС #{x.Refill.FuelStationId}",
                    x.Refill.FuelStation?.Type.ToString() ?? "-",
                    x.Refill.Quantity.ToString("F2"),
                    (x.Refill.FuelStation?.PricePerLiter ?? 0f).ToString("F2"),
                    (x.Refill.Quantity * (x.Refill.FuelStation?.PricePerLiter ?? 0f)).ToString("F2")
                })
                .ToList();

            var sheetRows = sheets
                .Join(drivers,
                      s => s.DriverId,
                      d => d.Id,
                      (s, d) => new { Sheet = s, Driver = d })
                .OrderBy(x => x.Sheet.StartDate)
                .Select((x, i) => new[]
                {
                    (i + 1).ToString(),
                    x.Sheet.StartDate.ToString("dd.MM.yyyy"),
                    x.Sheet.EndDate.ToString("dd.MM.yyyy"),
                    $"{x.Driver.LastName} {x.Driver.FirstName}",
                    string.Join("; ", x.Sheet.Routes.Select(t =>
                        t.Route != null ? $"{t.Route.StartPoint}—{t.Route.EndPoint}" : $"#{t.RouteId}")),
                    x.Sheet.Routes.Sum(t => t.Route?.Distance ?? 0f).ToString("F1"),
                    x.Sheet.FuelConsumption.ToString("F2")
                })
                .ToList();

            var sheetRoutePairs = sheets
                .SelectMany(s => s.Routes.Select(t => new { SheetId = s.Id, Trip = t }))
                .Join(routes,
                      x => x.Trip.RouteId,
                      r => r.Id,
                      (x, r) => new { x.SheetId, Route = r })
                .ToList();

            var builder = new ExcelBuilder()
                .AddTitle($"История операций по автомобилю {car.Brand} {car.Model}")
                .AddText($"Период: с {dateFrom:dd.MM.yyyy} по {dateTo:dd.MM.yyyy}")
                .AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

            builder.AddText("Заправки");
            var refillHeaders = new[] { "№", "Дата", "АЗС", "Тип топлива", "Количество (л)", "Цена за л (руб.)", "Стоимость (руб.)" };
            var refillTotal = new[]
            {
                "Итого", "", "", "",
                refills.Sum(r => r.Quantity).ToString("F2"),
                "",
                refills.Sum(r => r.Quantity * (r.FuelStation?.PricePerLiter ?? 0f)).ToString("F2")
            };
            builder.AddTable(refillHeaders, refillRows, refillTotal);

            builder.AddText("Путевые листы");
            var sheetHeaders = new[] { "№", "Дата начала", "Дата окончания", "Водитель", "Маршруты", "Пробег (км)", "Расход ГСМ (л)" };
            var sheetTotal = new[]
            {
                "Итого", "", "", "", "",
                sheetRoutePairs.Sum(x => x.Route.Distance).ToString("F1"),
                sheets.Sum(s => s.FuelConsumption).ToString("F2")
            };
            builder.AddTable(sheetHeaders, sheetRows, sheetTotal);

            builder.AddText("Общий итог по автомобилю");
            var grandHeaders = new[] { "Показатель", "Значение", "", "", "", "", "" };
            var grandData = new List<string[]>
            {
                new[] { "Заправок (шт.)", refills.Count.ToString(), "", "", "", "", "" },
                new[] { "Заправлено (л)", refills.Sum(r => r.Quantity).ToString("F2"), "", "", "", "", "" },
                new[] { "Затраты на топливо (руб.)", refills.Sum(r => r.Quantity * (r.FuelStation?.PricePerLiter ?? 0f)).ToString("F2"), "", "", "", "", "" },
                new[] { "Путевых листов (шт.)", sheets.Count.ToString(), "", "", "", "", "" },
                new[] { "Пробег (км)", sheetRoutePairs.Sum(x => x.Route.Distance).ToString("F1"), "", "", "", "", "" },
                new[] { "Израсходовано ГСМ (л)", sheets.Sum(s => s.FuelConsumption).ToString("F2"), "", "", "", "", "" }
            };
            builder.AddTable(grandHeaders, grandData);

            builder.Save(filePath);
            _logger.Information("Excel-отчет истории операций успешно сохранен: {FilePath}", filePath);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при формировании Excel-отчета истории операций");
            throw;
        }
    }
}