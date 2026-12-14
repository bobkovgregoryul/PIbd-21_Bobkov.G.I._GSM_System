namespace GSM_System.Forms
{
    partial class FormReportPdf
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "FormPdfReport";
            labelDate = new Label();
            dateTimePickerDate = new DateTimePicker();
            buttonGenerate = new Button();
            SuspendLayout();

            labelDate.AutoSize = true;
            labelDate.Location = new Point(24, 26);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(106, 19);
            labelDate.Text = "Дата заправок:";

            dateTimePickerDate.Format = DateTimePickerFormat.Short;
            dateTimePickerDate.Location = new Point(136, 22);
            dateTimePickerDate.Name = "dateTimePickerDate";
            dateTimePickerDate.Size = new Size(184, 27);

            buttonGenerate.Location = new Point(24, 74);
            buttonGenerate.Name = "buttonGenerate";
            buttonGenerate.Size = new Size(296, 36);
            buttonGenerate.Text = "Сформировать (.pdf)";
            buttonGenerate.Click += ButtonGenerate_Click;

            ClientSize = new Size(344, 134);
            Controls.AddRange([buttonGenerate, dateTimePickerDate, labelDate]);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReportPdf";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет в PDF — Диаграмма заправок";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelDate = null!;
        private DateTimePicker dateTimePickerDate = null!;
        private Button buttonGenerate = null!;
    }
}