using GSM_System.Entities;
using GSM_System.Entities.Enums;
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

public partial class FormCar : Form
{
    private readonly ICarRepository _carRepository;

    private int? _carId;

    [System.ComponentModel.DesignerSerializationVisibility(
    System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int Id
    {
        set
        {
            try
            {
                var car = _carRepository.ReadCarById(value);
                if (car == null)
                {
                    throw new InvalidOperationException(nameof(car));
                }

                foreach (LicenseType type in Enum.GetValues(typeof(LicenseType)))
                {
                    if (type == LicenseType.None) continue;
                    if ((type & car.LicenseType) != 0)
                    {
                        checkedListBoxCategory.SetItemChecked(checkedListBoxCategory.Items.IndexOf(type), true);
                    }
                }

                textBoxBrand.Text = car.Brand;
                textBoxModel.Text = car.Model;
                comboBoxType.SelectedItem = car.CarType;
                numericUpDownConsumption.Value = (decimal)car.ConsumptionRate;

                _carId = value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка получения данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
    public FormCar(ICarRepository carRepository)
    {
        InitializeComponent();
        _carRepository = carRepository ?? throw new ArgumentNullException(nameof(carRepository));

        foreach (LicenseType type in Enum.GetValues(typeof(LicenseType)))
        {
            if (type == LicenseType.None) continue;
            checkedListBoxCategory.Items.Add(type);
        }
        comboBoxType.DataSource = Enum.GetValues(typeof(CarType));
    }

    private Car CreateCar(int id)
    {
        LicenseType type = LicenseType.None;
        foreach (var licensetype in checkedListBoxCategory.CheckedItems)
        {
            type |= (LicenseType)licensetype;
        }

        return Car.CreateEntity(id, textBoxBrand.Text, textBoxModel.Text, (CarType)comboBoxType.SelectedItem!, type, (float)numericUpDownConsumption.Value);
    }

    private void ButtonSave_Click(object sender, EventArgs e) 
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxBrand.Text) || string.IsNullOrWhiteSpace(textBoxModel.Text) || comboBoxType.SelectedIndex < 1 || checkedListBoxCategory.CheckedItems.Count == 0 || numericUpDownConsumption.Value <= 0)
            {
                throw new Exception("Есть незаполненные поля");
            }
            if (_carId.HasValue)
            {
                _carRepository.UpdateCar(CreateCar(_carId.Value));
            }
            else
            {
                _carRepository.CreateCar(CreateCar(0));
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
