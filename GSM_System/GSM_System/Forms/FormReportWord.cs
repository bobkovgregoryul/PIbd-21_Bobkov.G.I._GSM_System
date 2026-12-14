using GSM_System.Reports;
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

public partial class FormReportWord : Form
{
    private readonly ReferenceWordReport _report;

    public FormReportWord(ReferenceWordReport report)
    {
        InitializeComponent();
        _report = report ?? throw new ArgumentNullException(nameof(report));
    }

    private void ButtonGenerate_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Документ Word (*.docx)|*.docx",
            FileName = $"Справочники_ГСМ_{DateTime.Now:yyyyMMdd}.docx"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            _report.Generate(
                dialog.FileName,
                checkBoxCars.Checked,
                checkBoxDrivers.Checked,
                checkBoxStations.Checked,
                checkBoxRoutes.Checked);

            MessageBox.Show("Отчет Word успешно сформирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
