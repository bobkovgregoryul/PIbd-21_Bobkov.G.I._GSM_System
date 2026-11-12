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
using Unity;

namespace GSM_System.Forms;

public partial class FormRouteSheets : Form
{
    private readonly IUnityContainer _container;

    private readonly IRouteSheetRepository _routeSheetRepository;
    public FormRouteSheets(IUnityContainer container, IRouteSheetRepository routeSheetRepository)
    {
        InitializeComponent();

        _container = container ?? throw new ArgumentNullException(nameof(container));

        _routeSheetRepository = routeSheetRepository ?? throw new ArgumentNullException(nameof(routeSheetRepository));
    }

    private void LoadList() => dataGridViewRouteSheets.DataSource = _routeSheetRepository.ReadTrips();

    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormRouteSheet>().ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FormRouteSheets_Load(object sender, EventArgs e)
    {
        try
        {
            LoadList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private bool TryGetIdentifierFromSelectedRow(out int id)
    {
        id = 0;
        if (dataGridViewRouteSheets.SelectedRows.Count < 1)
        {
            MessageBox.Show("Нет выбранной записи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        id = Convert.ToInt32(dataGridViewRouteSheets.SelectedRows[0].Cells["Id"].Value);
        return true;
    }

    private void ButtonDelete_Click(object sender, EventArgs e)
    {
        {
            if (!TryGetIdentifierFromSelectedRow(out var findId))
                return;

            if (MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                _routeSheetRepository.DeleteTrip(findId);
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при удалении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
