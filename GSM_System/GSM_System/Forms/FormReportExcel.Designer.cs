namespace GSM_System.Forms
{
    partial class FormReportExcel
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
            labelFrom = new Label();
            dateTimePickerFrom = new DateTimePicker();
            labelTo = new Label();
            dateTimePickerTo = new DateTimePicker();
            labelCar = new Label();
            comboBoxCar = new ComboBox();
            buttonGenerate = new Button();
            SuspendLayout();
            // 
            // labelFrom
            // 
            labelFrom.AutoSize = true;
            labelFrom.Location = new Point(24, 24);
            labelFrom.Name = "labelFrom";
            labelFrom.Size = new Size(55, 20);
            labelFrom.TabIndex = 6;
            labelFrom.Text = "Дата с:";
            // 
            // dateTimePickerFrom
            // 
            dateTimePickerFrom.Format = DateTimePickerFormat.Short;
            dateTimePickerFrom.Location = new Point(115, 20);
            dateTimePickerFrom.Name = "dateTimePickerFrom";
            dateTimePickerFrom.Size = new Size(205, 27);
            dateTimePickerFrom.TabIndex = 5;
            // 
            // labelTo
            // 
            labelTo.AutoSize = true;
            labelTo.Location = new Point(24, 62);
            labelTo.Name = "labelTo";
            labelTo.Size = new Size(66, 20);
            labelTo.TabIndex = 4;
            labelTo.Text = "Дата по:";
            // 
            // dateTimePickerTo
            // 
            dateTimePickerTo.Format = DateTimePickerFormat.Short;
            dateTimePickerTo.Location = new Point(115, 58);
            dateTimePickerTo.Name = "dateTimePickerTo";
            dateTimePickerTo.Size = new Size(205, 27);
            dateTimePickerTo.TabIndex = 3;
            // 
            // labelCar
            // 
            labelCar.AutoSize = true;
            labelCar.Location = new Point(24, 100);
            labelCar.Name = "labelCar";
            labelCar.Size = new Size(99, 20);
            labelCar.TabIndex = 2;
            labelCar.Text = "Автомобиль:";
            // 
            // comboBoxCar
            // 
            comboBoxCar.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCar.FormattingEnabled = true;
            comboBoxCar.Location = new Point(115, 96);
            comboBoxCar.Name = "comboBoxCar";
            comboBoxCar.Size = new Size(205, 28);
            comboBoxCar.TabIndex = 1;
            // 
            // buttonGenerate
            // 
            buttonGenerate.Location = new Point(24, 146);
            buttonGenerate.Name = "buttonGenerate";
            buttonGenerate.Size = new Size(296, 36);
            buttonGenerate.TabIndex = 0;
            buttonGenerate.Text = "Сформировать (.xlsx)";
            buttonGenerate.Click += ButtonGenerate_Click;
            // 
            // FormReportExcel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(344, 229);
            Controls.Add(buttonGenerate);
            Controls.Add(comboBoxCar);
            Controls.Add(labelCar);
            Controls.Add(dateTimePickerTo);
            Controls.Add(labelTo);
            Controls.Add(dateTimePickerFrom);
            Controls.Add(labelFrom);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReportExcel";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет в Excel — Операции по автомобилям";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFrom = null!;
        private DateTimePicker dateTimePickerFrom = null!;
        private Label labelTo = null!;
        private DateTimePicker dateTimePickerTo = null!;
        private Label labelCar = null!;
        private ComboBox comboBoxCar = null!;
        private Button buttonGenerate = null!;
    }
}