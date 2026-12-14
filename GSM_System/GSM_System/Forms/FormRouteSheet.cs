using GSM_System.Entities;
using GSM_System.Repositories;
using GSM_System.Repositories.Implementations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GSM_System.Forms;

public partial class FormRouteSheet : Form
{
    private readonly IRouteSheetRepository _routeSheetRepository;
    public FormRouteSheet(IRouteSheetRepository routeSheetRepository, ICarRepository carRepository, IDriverRepository driverRepository, IRouteRepository routeRepository)
    {
        InitializeComponent();

        _routeSheetRepository = routeSheetRepository ?? throw new ArgumentNullException(nameof(routeSheetRepository));

        comboBoxCar.DataSource = carRepository.ReadCars();
        comboBoxCar.DisplayMember = "Brand";
        comboBoxCar.ValueMember = "Id";

        comboBoxDriver.DataSource = driverRepository.ReadDrivers();
        comboBoxDriver.DisplayMember = "FirstName";
        comboBoxDriver.ValueMember = "Id";

        ColumnStart.DataSource = routeRepository.ReadRoutes()
            .Select(r => new
            {
                r.Id,
                FullRoute = $"{r.StartPoint} — {r.EndPoint}"
            })
            .ToList();
        ColumnStart.DisplayMember = "FullRoute";
        ColumnStart.ValueMember = "Id";
    }

    private List<Trip> CreateListTripsFromDataGrid()
    {
        var list = new List<Trip>();
        foreach (DataGridViewRow row in dataGridViewRoute.Rows)
        {
            if (row.IsNewRow || row.Cells["ColumnStart"].Value == null)
                continue;

            list.Add(Trip.CreateElement(0, Convert.ToInt32(row.Cells["ColumnStart"].Value)));
        }
        return list;
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        try
        {
            var trips = CreateListTripsFromDataGrid();

            if (comboBoxCar.SelectedIndex < 0 || comboBoxDriver.SelectedIndex < 0 || trips.Count == 0 || numericUpDownConsumption.Value <= 0 || dateTimePickerStart.Value >= dateTimePickerEnd.Value)
            {
                throw new Exception("Имеются незаполненные поля");
            }

            if (trips.Select(t => t.RouteId).Distinct().Count() != trips.Count)
            {
                throw new Exception("Один и тот же маршрут нельзя выбрать дважды в одном маршрутном листе");
            }

            _routeSheetRepository.CreateTrip(RouteSheet.CreateOperation(
                0,
                dateTimePickerStart.Value,
                dateTimePickerEnd.Value,
                (float)numericUpDownConsumption.Value,
                (int)comboBoxCar.SelectedValue!,
                (int)comboBoxDriver.SelectedValue!,
                trips));

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object sender, EventArgs e) => Close();
}
