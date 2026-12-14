using GSM_System.Entities;
using GSM_System.Entities.Enums;
using GSM_System.Repositories;
using GSM_System.Repositories.Implementations;
using Microsoft.VisualBasic;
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

public partial class FormDriver : Form
{
    private readonly IDriverRepository _driverRepository;

    private int? _driverId;

    [System.ComponentModel.DesignerSerializationVisibility(
   System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int Id
    {
        set
        {
            try
            {
                var driver = _driverRepository.ReadDriverById(value);
                if (driver == null)
                {
                    throw new InvalidOperationException(nameof(driver));
                }

                foreach (LicenseType type in Enum.GetValues(typeof(LicenseType)))
                {
                    if (type == LicenseType.None) continue;
                    if ((type & driver.LicenseType) != 0)
                    {
                        checkedListBoxLType.SetItemChecked(checkedListBoxLType.Items.IndexOf(type), true);
                    }
                }

                textBoxFName.Text = driver.FirstName;
                textBoxLName.Text = driver.LastName;

                _driverId = value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка получения данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
    public FormDriver(IDriverRepository driverRepository)
    {
        InitializeComponent();
        _driverRepository = driverRepository ?? throw new ArgumentNullException(nameof(driverRepository));

        foreach (LicenseType type in Enum.GetValues(typeof(LicenseType)))
        {
            if (type == LicenseType.None) continue;
            checkedListBoxLType.Items.Add(type);
        }
    }

    private Driver CreateDriver(int id)
    {
        LicenseType license = LicenseType.None;
        foreach (var type in checkedListBoxLType.CheckedItems)
        {
            license |= (LicenseType)type;
        }

        return Driver.CreateEntity(id, textBoxFName.Text, textBoxLName.Text, license);
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxFName.Text) || string.IsNullOrWhiteSpace(textBoxLName.Text) || checkedListBoxLType.CheckedItems.Count == 0)
            {
                throw new Exception("Есть незаполненные поля");
            }
            if (_driverId.HasValue)
            {
                _driverRepository.UpdateDriver(CreateDriver(_driverId.Value));
            }
            else
            {
                _driverRepository.CreateDriver(CreateDriver(0));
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
