using GSM_System.Forms;
using Unity;

namespace GSM_System;

public partial class FormGSM : Form
{
    private readonly IUnityContainer _container;
    public FormGSM(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
    }

    private void ToolStripMenuItemCar_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormCars>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Не удалось загрузить форму", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ToolStripMenuItemDriver_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormDrivers>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Не удалось загрузить форму", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ToolStripMenuItemFuelStation_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormFuelStations>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Не удалось загрузить форму", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ToolStripMenuItemRoute_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormRoutes>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Не удалось загрузить форму", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ToolStripMenuItemRefill_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormRefills>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Не удалось загрузить форму", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ToolStripMenuItemTrip_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormRouteSheets>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Не удалось загрузить форму", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void WordReportToolStripMenuItem_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormReportWord>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Не удалось загрузить форму", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OperationsExcelToolStripMenuItem_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormReportExcel>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Не удалось загрузить форму", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PDFToolStripMenuItem_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormReportPdf>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Не удалось загрузить форму", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExcelAdditionToolStripMenuItem_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormReportCarHistoryExcel>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
