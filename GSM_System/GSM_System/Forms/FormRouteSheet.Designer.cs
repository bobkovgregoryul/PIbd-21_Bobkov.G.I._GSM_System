namespace GSM_System.Forms
{
    partial class FormRouteSheet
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
            dateTimePickerEnd = new DateTimePicker();
            comboBoxCar = new ComboBox();
            buttonCancel = new Button();
            buttonSave = new Button();
            labelCar = new Label();
            labelEnd = new Label();
            numericUpDownConsumption = new NumericUpDown();
            labelConsumption = new Label();
            dateTimePickerStart = new DateTimePicker();
            labelStart = new Label();
            comboBoxDriver = new ComboBox();
            labelDriver = new Label();
            dataGridViewRoute = new DataGridView();
            groupBoxData = new GroupBox();
            ColumnStart = new DataGridViewComboBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numericUpDownConsumption).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRoute).BeginInit();
            groupBoxData.SuspendLayout();
            SuspendLayout();
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.Location = new Point(180, 88);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.Size = new Size(181, 27);
            dateTimePickerEnd.TabIndex = 29;
            // 
            // comboBoxCar
            // 
            comboBoxCar.FormattingEnabled = true;
            comboBoxCar.Location = new Point(180, 257);
            comboBoxCar.Name = "comboBoxCar";
            comboBoxCar.Size = new Size(181, 28);
            comboBoxCar.TabIndex = 28;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(226, 508);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 27;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(42, 508);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(94, 29);
            buttonSave.TabIndex = 26;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // labelCar
            // 
            labelCar.AutoSize = true;
            labelCar.Location = new Point(17, 260);
            labelCar.Name = "labelCar";
            labelCar.Size = new Size(68, 20);
            labelCar.TabIndex = 25;
            labelCar.Text = "Машина";
            // 
            // labelEnd
            // 
            labelEnd.AutoSize = true;
            labelEnd.Location = new Point(17, 88);
            labelEnd.Name = "labelEnd";
            labelEnd.Size = new Size(114, 20);
            labelEnd.TabIndex = 24;
            labelEnd.Text = "Конец поездки";
            // 
            // numericUpDownConsumption
            // 
            numericUpDownConsumption.DecimalPlaces = 2;
            numericUpDownConsumption.Location = new Point(180, 143);
            numericUpDownConsumption.Name = "numericUpDownConsumption";
            numericUpDownConsumption.Size = new Size(181, 27);
            numericUpDownConsumption.TabIndex = 31;
            // 
            // labelConsumption
            // 
            labelConsumption.AutoSize = true;
            labelConsumption.Location = new Point(17, 145);
            labelConsumption.Name = "labelConsumption";
            labelConsumption.Size = new Size(117, 20);
            labelConsumption.TabIndex = 30;
            labelConsumption.Text = "Расход топлива";
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.Location = new Point(180, 33);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.Size = new Size(181, 27);
            dateTimePickerStart.TabIndex = 33;
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(17, 33);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(122, 20);
            labelStart.TabIndex = 32;
            labelStart.Text = "Начало поездки";
            // 
            // comboBoxDriver
            // 
            comboBoxDriver.FormattingEnabled = true;
            comboBoxDriver.Location = new Point(180, 198);
            comboBoxDriver.Name = "comboBoxDriver";
            comboBoxDriver.Size = new Size(181, 28);
            comboBoxDriver.TabIndex = 35;
            // 
            // labelDriver
            // 
            labelDriver.AutoSize = true;
            labelDriver.Location = new Point(17, 201);
            labelDriver.Name = "labelDriver";
            labelDriver.Size = new Size(74, 20);
            labelDriver.TabIndex = 34;
            labelDriver.Text = "Водитель";
            // 
            // dataGridViewRoute
            // 
            dataGridViewRoute.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRoute.Columns.AddRange(new DataGridViewColumn[] { ColumnStart });
            dataGridViewRoute.Dock = DockStyle.Fill;
            dataGridViewRoute.Location = new Point(3, 23);
            dataGridViewRoute.Name = "dataGridViewRoute";
            dataGridViewRoute.RowHeadersWidth = 51;
            dataGridViewRoute.Size = new Size(307, 150);
            dataGridViewRoute.TabIndex = 36;
            // 
            // groupBoxData
            // 
            groupBoxData.Controls.Add(dataGridViewRoute);
            groupBoxData.Location = new Point(31, 312);
            groupBoxData.Name = "groupBoxData";
            groupBoxData.Size = new Size(313, 176);
            groupBoxData.TabIndex = 37;
            groupBoxData.TabStop = false;
            groupBoxData.Text = "Маршрут";
            // 
            // ColumnStart
            // 
            ColumnStart.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnStart.HeaderText = "Начало маршрута";
            ColumnStart.MinimumWidth = 6;
            ColumnStart.Name = "ColumnStart";
            ColumnStart.Resizable = DataGridViewTriState.True;
            ColumnStart.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // FormRouteSheet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 570);
            Controls.Add(groupBoxData);
            Controls.Add(comboBoxDriver);
            Controls.Add(labelDriver);
            Controls.Add(dateTimePickerStart);
            Controls.Add(labelStart);
            Controls.Add(numericUpDownConsumption);
            Controls.Add(labelConsumption);
            Controls.Add(dateTimePickerEnd);
            Controls.Add(comboBoxCar);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(labelCar);
            Controls.Add(labelEnd);
            Name = "FormRouteSheet";
            Text = "Маршрут";
            ((System.ComponentModel.ISupportInitialize)numericUpDownConsumption).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRoute).EndInit();
            groupBoxData.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePickerEnd;
        private ComboBox comboBoxCar;
        private Button buttonCancel;
        private Button buttonSave;
        private Label labelCar;
        private Label labelEnd;
        private NumericUpDown numericUpDownConsumption;
        private Label labelConsumption;
        private DateTimePicker dateTimePickerStart;
        private Label labelStart;
        private ComboBox comboBoxDriver;
        private Label labelDriver;
        private DataGridView dataGridViewRoute;
        private GroupBox groupBoxData;
        private DataGridViewComboBoxColumn ColumnStart;
    }
}