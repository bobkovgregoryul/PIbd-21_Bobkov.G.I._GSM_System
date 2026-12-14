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

public partial class FormReportPdf : Form
{
    private readonly RefillsPiePdfReport _report;

    public FormReportPdf(RefillsPiePdfReport report)
    {
        InitializeComponent();
        _report = report ?? throw new ArgumentNullException(nameof(report));
    }

    private void ButtonGenerate_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Документ PDF (*.pdf)|*.pdf",
            FileName = $"Диаграмма_Заправки_{dateTimePickerDate.Value:yyyyMMdd}.pdf"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            _report.Generate(dialog.FileName, dateTimePickerDate.Value);
            MessageBox.Show("Отчет PDF сформирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
