using GSM_System.Entities;
using GSM_System.Repositories;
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

public partial class FormRefill : Form
{
    private readonly IRefillRepository _refillRepository;
    public FormRefill(IRefillRepository refillRepository, IFuelStationRepository fuelStationRepository, ICarRepository carRepository)
    {
        InitializeComponent();

        _refillRepository = refillRepository ?? throw new ArgumentNullException(nameof(refillRepository));

        comboBoxFuelType.DataSource = fuelStationRepository.ReadFuelStations();
        comboBoxFuelType.DisplayMember = "Name";
        comboBoxFuelType.ValueMember = "Id";

        comboBoxCar.DataSource = carRepository.ReadCars();
        comboBoxCar.DisplayMember = "Brand";
        comboBoxCar.ValueMember = "Id";
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (comboBoxFuelType.SelectedIndex < 0 || comboBoxCar.SelectedIndex < 0 || numericUpDownAmount.Value <= 0)
                throw new Exception("Имеются незаполненные поля");

            _refillRepository.CreateRefill(Refill.CreateOperation(0, dateTimePicker.Value, (float)numericUpDownAmount.Value, (int)comboBoxFuelType.SelectedValue!, (int)comboBoxCar.SelectedValue!));
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при сохранении",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object sender, EventArgs e) => Close();
}
