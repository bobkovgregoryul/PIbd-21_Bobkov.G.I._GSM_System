namespace GSM_System.Forms
{
    partial class FormReportWord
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
            this.Text = "FormReportWord";
            checkBoxCars = new CheckBox();
            checkBoxDrivers = new CheckBox();
            checkBoxStations = new CheckBox();
            checkBoxRoutes = new CheckBox();
            buttonGenerate = new Button();
            SuspendLayout();

            // checkBoxCars
            checkBoxCars.AutoSize = true;
            checkBoxCars.Checked = true;
            checkBoxCars.CheckState = CheckState.Checked;
            checkBoxCars.Location = new Point(24, 20);
            checkBoxCars.Name = "checkBoxCars";
            checkBoxCars.Size = new Size(106, 23);
            checkBoxCars.TabIndex = 0;
            checkBoxCars.Text = "Автомобили";
            checkBoxCars.UseVisualStyleBackColor = true;

            // checkBoxDrivers
            checkBoxDrivers.AutoSize = true;
            checkBoxDrivers.Checked = true;
            checkBoxDrivers.CheckState = CheckState.Checked;
            checkBoxDrivers.Location = new Point(24, 50);
            checkBoxDrivers.Name = "checkBoxDrivers";
            checkBoxDrivers.Size = new Size(87, 23);
            checkBoxDrivers.TabIndex = 1;
            checkBoxDrivers.Text = "Водители";
            checkBoxDrivers.UseVisualStyleBackColor = true;

            // checkBoxStations
            checkBoxStations.AutoSize = true;
            checkBoxStations.Checked = true;
            checkBoxStations.CheckState = CheckState.Checked;
            checkBoxStations.Location = new Point(24, 80);
            checkBoxStations.Name = "checkBoxStations";
            checkBoxStations.Size = new Size(54, 23);
            checkBoxStations.TabIndex = 2;
            checkBoxStations.Text = "АЗС";
            checkBoxStations.UseVisualStyleBackColor = true;

            // checkBoxRoutes
            checkBoxRoutes.AutoSize = true;
            checkBoxRoutes.Checked = true;
            checkBoxRoutes.CheckState = CheckState.Checked;
            checkBoxRoutes.Location = new Point(24, 110);
            checkBoxRoutes.Name = "checkBoxRoutes";
            checkBoxRoutes.Size = new Size(92, 23);
            checkBoxRoutes.TabIndex = 3;
            checkBoxRoutes.Text = "Маршруты";
            checkBoxRoutes.UseVisualStyleBackColor = true;

            // buttonGenerate
            buttonGenerate.Location = new Point(24, 152);
            buttonGenerate.Name = "buttonGenerate";
            buttonGenerate.Size = new Size(295, 36);
            buttonGenerate.TabIndex = 4;
            buttonGenerate.Text = "Сформировать (.docx)";
            buttonGenerate.UseVisualStyleBackColor = true;
            buttonGenerate.Click += ButtonGenerate_Click;

            // FormReportWord
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(344, 211);
            Controls.Add(buttonGenerate);
            Controls.Add(checkBoxRoutes);
            Controls.Add(checkBoxStations);
            Controls.Add(checkBoxDrivers);
            Controls.Add(checkBoxCars);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReportWord";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет в Word — Выгрузка справочников";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxCars;
        private CheckBox checkBoxDrivers;
        private CheckBox checkBoxStations;
        private CheckBox checkBoxRoutes;
        private Button buttonGenerate;
    }
}