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

public partial class FormRoute : Form
{
    private readonly IRouteRepository _routeRepository;

    private int? _routeId;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int Id
    {
        set
        {
            try
            {
                var route = _routeRepository.ReadRouteById(value);
                if (route == null)
                    throw new InvalidOperationException(nameof(route));

                textBoxStartP.Text = route.StartPoint;
                textBoxEndP.Text = route.EndPoint;
                numericUpDownDistance.Value = (decimal)route.Distance;

                _routeId = value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
    public FormRoute(IRouteRepository routeRepository)
    {
        InitializeComponent();

        _routeRepository = routeRepository ?? throw new ArgumentNullException(nameof(routeRepository));
    }
    private Route CreateRoute(int id)
    {
        return Route.CreateEntity(id, textBoxStartP.Text, textBoxEndP.Text, (float)numericUpDownDistance.Value);
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxStartP.Text) || string.IsNullOrWhiteSpace(textBoxEndP.Text) || numericUpDownDistance.Value <= 0)
            {
                throw new Exception("Имеются незаполненные поля");
            }

            if (_routeId.HasValue)
            {
                _routeRepository.UpdateRoute(CreateRoute(_routeId.Value));
            }

            else
            {
                _routeRepository.CreateRoute(CreateRoute(0));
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
