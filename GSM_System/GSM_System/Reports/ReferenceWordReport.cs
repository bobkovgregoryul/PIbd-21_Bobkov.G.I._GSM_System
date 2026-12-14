using GSM_System.Builders;
using GSM_System.Repositories;
using Serilog;

namespace GSM_System.Reports;

public class ReferenceWordReport
{
    private readonly ICarRepository _carRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly IFuelStationRepository _fuelStationRepository;
    private readonly IRouteRepository _routeRepository;
    private readonly ILogger _logger;

    public ReferenceWordReport(
        ICarRepository carRepository,
        IDriverRepository driverRepository,
        IFuelStationRepository fuelStationRepository,
        IRouteRepository routeRepository,
        ILogger logger)
    {
        _carRepository = carRepository;
        _driverRepository = driverRepository;
        _fuelStationRepository = fuelStationRepository;
        _routeRepository = routeRepository;
        _logger = logger;
    }

    public void Generate(string filePath, bool includeCars, bool includeDrivers, bool includeStations, bool includeRoutes)
    {
        _logger.Information("Формирование Word-отчета по справочникам. Параметры: Cars={Cars}, Drivers={Drivers}, Stations={Stations}, Routes={Routes}",
            includeCars, includeDrivers, includeStations, includeRoutes);

        try
        {
            if (!includeCars && !includeDrivers && !includeStations && !includeRoutes)
                throw new InvalidOperationException("Выберите хотя бы один справочник для выгрузки.");

            var builder = new WordBuilder()
                .AddTitle("Выгрузка справочников системы ГСМ")
                .AddParagraph($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

            if (includeCars)
            {
                var rows = new List<string[]>
                {
                    new[] { "ID", "Марка", "Модель", "Тип ТС", "Категория прав", "Расход (л/100км)" }
                };
                rows.AddRange(_carRepository.ReadCars().Select(c => new[]
                {
                    c.Id.ToString(), c.Brand, c.Model, c.CarType.ToString(), c.LicenseType.ToString(), c.ConsumptionRate.ToString("F1")
                }));

                builder.AddTitle("Справочник: Автомобили")
                       .AddTable(rows);
            }

            if (includeDrivers)
            {
                var rows = new List<string[]>
                {
                    new[] { "ID", "Фамилия", "Имя", "Категория прав" }
                };
                rows.AddRange(_driverRepository.ReadDrivers().Select(d => new[]
                {
                    d.Id.ToString(), d.LastName, d.FirstName, d.LicenseType.ToString()
                }));

                builder.AddTitle("Справочник: Водители")
                       .AddTable(rows);
            }

            if (includeStations)
            {
                var rows = new List<string[]>
                {
                    new[] { "ID", "Название АЗС", "Тип топлива", "Цена за л (руб.)", "Остаток (л)" }
                };
                rows.AddRange(_fuelStationRepository.ReadFuelStations().Select(fs => new[]
                {
                    fs.Id.ToString(), fs.Name, fs.Type.ToString(), fs.PricePerLiter.ToString("F2"), fs.Amount.ToString("F1")
                }));

                builder.AddTitle("Справочник: АЗС")
                       .AddTable(rows);
            }

            if (includeRoutes)
            {
                var rows = new List<string[]>
                {
                    new[] { "ID", "Начальный пункт", "Конечный пункт", "Расстояние (км)" }
                };
                rows.AddRange(_routeRepository.ReadRoutes().Select(r => new[]
                {
                    r.Id.ToString(), r.StartPoint, r.EndPoint, r.Distance.ToString("F1")
                }));

                builder.AddTitle("Справочник: Маршруты")
                       .AddTable(rows);
            }

            builder.Save(filePath);
            _logger.Information("Word-отчет успешно сохранен: {FilePath}", filePath);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при формировании Word-отчета");
            throw;
        }
    }
}