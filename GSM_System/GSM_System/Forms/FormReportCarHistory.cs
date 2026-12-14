using GSM_System.Repositories;
using GSM_System.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GSM_System.Forms;

public partial class FormReportCarHistoryExcel : Form
{
    private readonly CarOperationsHistoryExcelReport _report;

    public FormReportCarHistoryExcel(CarOperationsHistoryExcelReport report, ICarRepository carRepository)
    {
        InitializeComponent();
        _report = report ?? throw new ArgumentNullException(nameof(report));

        var cars = carRepository.ReadCars()
            .OrderBy(c => c.Brand).ThenBy(c => c.Model)
            .ToList();

        var items = cars.Select(c => new CarItem
        {
            Id = c.Id,
            Display = $"{c.Brand} {c.Model}"
        }).ToList();

        comboBoxCar.DataSource = items;
        comboBoxCar.DisplayMember = "Display";
        comboBoxCar.ValueMember = "Id";
    }

    private void ButtonGenerate_Click(object sender, EventArgs e)
    {
        if (comboBoxCar.SelectedValue is not int carId)
        {
            MessageBox.Show("Выберите автомобиль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Таблица Excel (*.xlsx)|*.xlsx",
            FileName = $"История_операций_Авто_{carId}_{dateTimePickerFrom.Value:yyyyMMdd}_{dateTimePickerTo.Value:yyyyMMdd}.xlsx"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            _report.Generate(dialog.FileName, carId, dateTimePickerFrom.Value, dateTimePickerTo.Value);
            MessageBox.Show("Отчет Excel сформирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private sealed class CarItem
    {
        public int Id { get; init; }
        public string Display { get; init; } = string.Empty;
    }
}