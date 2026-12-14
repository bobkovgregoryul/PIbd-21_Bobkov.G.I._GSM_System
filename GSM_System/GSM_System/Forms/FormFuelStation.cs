using GSM_System.Entities;
using GSM_System.Entities.Enums;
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

public partial class FormFuelStation : Form
{
    private readonly IFuelStationRepository _fuelStationRepository;

    private int? _fuelStationId;

    [System.ComponentModel.DesignerSerializationVisibility(
    System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int Id
    {
        set
        {
            try
            {
                var fuelStation = _fuelStationRepository.ReadFuelStationById(value);
                if (fuelStation == null)
                {
                    throw new InvalidOperationException(nameof(fuelStation));
                }

                textBoxName.Text = fuelStation.Name;
                comboBoxType.SelectedItem = fuelStation.Type;
                numericUpDownCost.Value = (decimal)fuelStation.PricePerLiter;
                numericUpDownAmount.Value = (decimal)fuelStation.Amount;

                _fuelStationId = value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка получения данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
    public FormFuelStation(IFuelStationRepository fuelStationRepository)
    {
        InitializeComponent();
        _fuelStationRepository = fuelStationRepository ?? throw new ArgumentNullException(nameof(fuelStationRepository));

        comboBoxType.DataSource = Enum.GetValues(typeof(FuelType));
    }

    private FuelStation CreateFuelStation(int id)
    {
        return FuelStation.CreateEntity(id, textBoxName.Text, (FuelType)comboBoxType.SelectedItem!, (float)numericUpDownCost.Value, (float)numericUpDownAmount.Value);
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text) || comboBoxType.SelectedIndex < 1 || numericUpDownCost.Value <= 0 || numericUpDownAmount.Value <= 0)
            {
                throw new Exception("Есть незаполненные поля");
            }
            if (_fuelStationId.HasValue)
            {
                _fuelStationRepository.UpdateFuelStation(CreateFuelStation(_fuelStationId.Value));
            }
            else
            {
                _fuelStationRepository.CreateFuelStation(CreateFuelStation(0));
            }
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object sender, EventArgs e) => Close();
}
