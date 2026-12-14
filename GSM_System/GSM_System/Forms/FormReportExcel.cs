using GSM_System.Repositories;
using GSM_System.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GSM_System.Forms;

public partial class FormReportExcel : Form
{
    private readonly CarOperationsExcelReport _report;

    public FormReportExcel(CarOperationsExcelReport report, ICarRepository carRepository)
    {
        InitializeComponent();
        _report = report ?? throw new ArgumentNullException(nameof(report));

        var cars = carRepository.ReadCars().ToList();

        var items = new List<CarFilterItem>
        {
            new CarFilterItem { Id = null, Display = "(Все автомобили)" }
        };
        items.AddRange(cars.Select(c => new CarFilterItem
        {
            Id = c.Id,
            Display = $"{c.Brand} {c.Model}"
        }));

        comboBoxCar.DataSource = items;
        comboBoxCar.DisplayMember = "Display";
        comboBoxCar.ValueMember = "Id";
    }

    private void ButtonGenerate_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Таблица Excel (*.xlsx)|*.xlsx",
            FileName = $"Операции_Авто_{dateTimePickerFrom.Value:yyyyMMdd}_{dateTimePickerTo.Value:yyyyMMdd}.xlsx"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var carId = comboBoxCar.SelectedValue as int?;
            _report.Generate(dialog.FileName, dateTimePickerFrom.Value, dateTimePickerTo.Value, carId);
            MessageBox.Show("Отчет Excel сформирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private sealed class CarFilterItem
    {
        public int? Id { get; init; }
        public string Display { get; init; } = string.Empty;
    }
}