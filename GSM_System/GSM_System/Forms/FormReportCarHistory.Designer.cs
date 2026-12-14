namespace GSM_System.Forms
{
    partial class FormReportCarHistoryExcel
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            labelCar = new Label();
            comboBoxCar = new ComboBox();
            labelFrom = new Label();
            dateTimePickerFrom = new DateTimePicker();
            labelTo = new Label();
            dateTimePickerTo = new DateTimePicker();
            buttonGenerate = new Button();
            SuspendLayout();

            labelCar.AutoSize = true;
            labelCar.Location = new Point(24, 24);
            labelCar.Name = "labelCar";
            labelCar.Size = new Size(85, 19);
            labelCar.Text = "Автомобиль:";

            comboBoxCar.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCar.FormattingEnabled = true;
            comboBoxCar.Location = new Point(130, 20);
            comboBoxCar.Name = "comboBoxCar";
            comboBoxCar.Size = new Size(220, 27);

            labelFrom.AutoSize = true;
            labelFrom.Location = new Point(24, 62);
            labelFrom.Name = "labelFrom";
            labelFrom.Size = new Size(62, 19);
            labelFrom.Text = "Дата с:";

            dateTimePickerFrom.Format = DateTimePickerFormat.Short;
            dateTimePickerFrom.Location = new Point(130, 58);
            dateTimePickerFrom.Name = "dateTimePickerFrom";
            dateTimePickerFrom.Size = new Size(220, 27);

            labelTo.AutoSize = true;
            labelTo.Location = new Point(24, 100);
            labelTo.Name = "labelTo";
            labelTo.Size = new Size(71, 19);
            labelTo.Text = "Дата по:";

            dateTimePickerTo.Format = DateTimePickerFormat.Short;
            dateTimePickerTo.Location = new Point(130, 96);
            dateTimePickerTo.Name = "dateTimePickerTo";
            dateTimePickerTo.Size = new Size(220, 27);

            buttonGenerate.Location = new Point(24, 140);
            buttonGenerate.Name = "buttonGenerate";
            buttonGenerate.Size = new Size(326, 36);
            buttonGenerate.Text = "Сформировать (.xlsx)";
            buttonGenerate.UseVisualStyleBackColor = true;
            buttonGenerate.Click += ButtonGenerate_Click;

            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 196);
            Controls.AddRange(new Control[] { buttonGenerate, dateTimePickerTo, labelTo, dateTimePickerFrom, labelFrom, comboBoxCar, labelCar });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReportCarHistoryExcel";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет в Excel — История операций по автомобилю";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelCar = null!;
        private ComboBox comboBoxCar = null!;
        private Label labelFrom = null!;
        private DateTimePicker dateTimePickerFrom = null!;
        private Label labelTo = null!;
        private DateTimePicker dateTimePickerTo = null!;
        private Button buttonGenerate = null!;
    }
}