using GSM_System.Builders;
using GSM_System.Repositories;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Reports;

public class RefillsPiePdfReport
{
    private readonly IRefillRepository _refillRepository;
    private readonly ILogger _logger;

    public RefillsPiePdfReport(IRefillRepository refillRepository, ILogger logger)
    {
        _refillRepository = refillRepository;
        _logger = logger;
    }

    public void Generate(string filePath, DateTime targetDate)
    {
        _logger.Information("Формирование PDF-отчета по заправкам на дату {Date:dd.MM.yyyy}", targetDate);

        try
        {
            var dayStart = targetDate.Date;
            var dayEnd = targetDate.Date.AddDays(1).AddTicks(-1);

            var slices = _refillRepository.ReadRefills(dayStart, dayEnd)
                .Where(r => r.Quantity > 0)
                .GroupBy(r => r.FuelStation != null ? $"{r.FuelStation.Name} ({r.FuelStation.Type})" : $"АЗС #{r.FuelStationId}")
                .Select(g => (Label: g.Key, Value: (double)g.Sum(r => r.Quantity)))
                .ToList();

            if (slices.Count == 0)
                throw new InvalidOperationException($"За {targetDate:dd.MM.yyyy} не найдено ни одной заправки для построения диаграммы.");

            double totalLiters = slices.Sum(s => s.Value);

            new PdfBuilder()
                .AddTitle($"Отчет по заправкам за {targetDate:dd.MM.yyyy}")
                .AddText($"Всего отпущено топлива за день: {totalLiters:F2} л.")
                .AddPieChart("Распределение объемов заправки по АЗС", slices)
                .Save(filePath);

            _logger.Information("PDF-отчет успешно сохранен: {FilePath}", filePath);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при формировании PDF-отчета");
            throw;
        }
    }
}