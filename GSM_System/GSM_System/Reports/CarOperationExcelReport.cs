using GSM_System.Builders;
using GSM_System.Repositories;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Reports;

public class CarOperationsExcelReport
{
    private readonly ICarRepository _carRepository;
    private readonly IRefillRepository _refillRepository;
    private readonly IRouteSheetRepository _routeSheetRepository;
    private readonly ILogger _logger;

    public CarOperationsExcelReport(
        ICarRepository carRepository,
        IRefillRepository refillRepository,
        IRouteSheetRepository routeSheetRepository,
        ILogger logger)
    {
        _carRepository = carRepository;
        _refillRepository = refillRepository;
        _routeSheetRepository = routeSheetRepository;
        _logger = logger;
    }

    public void Generate(string filePath, DateTime dateFrom, DateTime dateTo, int? carId = null)
    {
        _logger.Information(
            "Формирование Excel-отчета по операциям автомобилей за период {From:dd.MM.yyyy} - {To:dd.MM.yyyy}, CarId={CarId}",
            dateFrom, dateTo, carId);

        try
        {
            if (dateFrom > dateTo)
                throw new InvalidOperationException("Начальная дата не может быть больше конечной.");

            var from = dateFrom.Date;
            var to = dateTo.Date.AddDays(1).AddTicks(-1);

            var cars = _carRepository.ReadCars();

            if (carId.HasValue)
                cars = cars.Where(c => c.Id == carId.Value);

            var carsList = cars.ToList();

            var refills = _refillRepository.ReadRefills(from, to, carId: carId).ToList();
            var sheets = _routeSheetRepository.ReadTrips(from, to).ToList();

            var refillsByCar = refills
                .GroupBy(r => r.CarId)
                .ToDictionary(g => g.Key, g => new
                {
                    Count = g.Count(),
                    Liters = g.Sum(r => r.Quantity),
                    Cost = g.Sum(r => r.Quantity * (r.FuelStation?.PricePerLiter ?? 0f))
                });

            var sheetsByCar = sheets
                .GroupBy(s => s.CarId)
                .ToDictionary(g => g.Key, g => new
                {
                    Count = g.Count(),
                    Distance = g.Sum(s => s.Routes.Sum(t => t.Route?.Distance ?? 0f)),
                    Consumed = g.Sum(s => s.FuelConsumption)
                });

            var summaryRows = carsList.Select(car =>
            {
                refillsByCar.TryGetValue(car.Id, out var rInfo);
                sheetsByCar.TryGetValue(car.Id, out var sInfo);

                return new
                {
                    CarName = $"{car.Brand} {car.Model}",
                    RefillCount = rInfo?.Count ?? 0,
                    RefillLiters = rInfo?.Liters ?? 0f,
                    RefillCost = rInfo?.Cost ?? 0f,
                    SheetCount = sInfo?.Count ?? 0,
                    TotalDistance = sInfo?.Distance ?? 0f,
                    FuelConsumed = sInfo?.Consumed ?? 0f
                };
            }).ToList();

            var headers = new[]
            {
                "Автомобиль",
                "Кол-во заправок",
                "Заправлено (л)",
                "Затраты на топливо (руб.)",
                "Путевых листов",
                "Пробег по маршрутам (км)",
                "Израсходовано ГСМ (л)"
            };

            var tableData = summaryRows.Select(x => new[]
            {
                x.CarName,
                x.RefillCount.ToString(),
                x.RefillLiters.ToString("F2"),
                x.RefillCost.ToString("F2"),
                x.SheetCount.ToString(),
                x.TotalDistance.ToString("F1"),
                x.FuelConsumed.ToString("F2")
            }).ToList();

            var totalRow = new[]
            {
                "Итого",
                summaryRows.Sum(x => x.RefillCount).ToString(),
                summaryRows.Sum(x => x.RefillLiters).ToString("F2"),
                summaryRows.Sum(x => x.RefillCost).ToString("F2"),
                summaryRows.Sum(x => x.SheetCount).ToString(),
                summaryRows.Sum(x => x.TotalDistance).ToString("F1"),
                summaryRows.Sum(x => x.FuelConsumed).ToString("F2")
            };

            var scope = carId.HasValue
                ? $"по автомобилю {carsList.FirstOrDefault()?.Brand} {carsList.FirstOrDefault()?.Model}"
                : "по всем автомобилям";

            new ExcelBuilder()
                .AddTitle($"Сводный отчет {scope} с {dateFrom:dd.MM.yyyy} по {dateTo:dd.MM.yyyy}")
                .AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")
                .AddTable(headers, tableData, totalRow)
                .Save(filePath);

            _logger.Information("Excel-отчет успешно сохранен: {FilePath}", filePath);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при формировании Excel-отчета");
            throw;
        }
    }
}