namespace GSM_System.Forms
{
    partial class FormRefill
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
            numericUpDownAmount = new NumericUpDown();
            comboBoxCar = new ComboBox();
            buttonCancel = new Button();
            buttonSave = new Button();
            labelCar = new Label();
            labelDate = new Label();
            labelAmount = new Label();
            labelTypeFuel = new Label();
            comboBoxFuelType = new ComboBox();
            dateTimePicker = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAmount).BeginInit();
            SuspendLayout();
            // 
            // numericUpDownAmount
            // 
            numericUpDownAmount.DecimalPlaces = 2;
            numericUpDownAmount.Location = new Point(190, 85);
            numericUpDownAmount.Name = "numericUpDownAmount";
            numericUpDownAmount.Size = new Size(181, 27);
            numericUpDownAmount.TabIndex = 21;
            // 
            // comboBoxCar
            // 
            comboBoxCar.FormattingEnabled = true;
            comboBoxCar.Location = new Point(190, 175);
            comboBoxCar.Name = "comboBoxCar";
            comboBoxCar.Size = new Size(181, 28);
            comboBoxCar.TabIndex = 20;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(247, 271);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 17;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(63, 271);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(94, 29);
            buttonSave.TabIndex = 16;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // labelCar
            // 
            labelCar.AutoSize = true;
            labelCar.Location = new Point(27, 178);
            labelCar.Name = "labelCar";
            labelCar.Size = new Size(68, 20);
            labelCar.TabIndex = 15;
            labelCar.Text = "Машина";
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(27, 130);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(41, 20);
            labelDate.TabIndex = 14;
            labelDate.Text = "Дата";
            // 
            // labelAmount
            // 
            labelAmount.AutoSize = true;
            labelAmount.Location = new Point(27, 87);
            labelAmount.Name = "labelAmount";
            labelAmount.Size = new Size(90, 20);
            labelAmount.TabIndex = 13;
            labelAmount.Text = "Количество";
            // 
            // labelTypeFuel
            // 
            labelTypeFuel.AutoSize = true;
            labelTypeFuel.Location = new Point(27, 39);
            labelTypeFuel.Name = "labelTypeFuel";
            labelTypeFuel.Size = new Size(96, 20);
            labelTypeFuel.TabIndex = 12;
            labelTypeFuel.Text = "Тип топлива";
            // 
            // comboBoxFuelType
            // 
            comboBoxFuelType.FormattingEnabled = true;
            comboBoxFuelType.Location = new Point(190, 31);
            comboBoxFuelType.Name = "comboBoxFuelType";
            comboBoxFuelType.Size = new Size(181, 28);
            comboBoxFuelType.TabIndex = 22;
            // 
            // dateTimePicker
            // 
            dateTimePicker.Location = new Point(190, 130);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(181, 27);
            dateTimePicker.TabIndex = 23;
            // 
            // FormRefill
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(413, 331);
            Controls.Add(dateTimePicker);
            Controls.Add(comboBoxFuelType);
            Controls.Add(numericUpDownAmount);
            Controls.Add(comboBoxCar);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(labelCar);
            Controls.Add(labelDate);
            Controls.Add(labelAmount);
            Controls.Add(labelTypeFuel);
            Name = "FormRefill";
            Text = "Заправка";
            ((System.ComponentModel.ISupportInitialize)numericUpDownAmount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericUpDownAmount;
        private ComboBox comboBoxCar;
        private Button buttonCancel;
        private Button buttonSave;
        private Label labelCar;
        private Label labelDate;
        private Label labelAmount;
        private Label labelTypeFuel;
        private ComboBox comboBoxFuelType;
        private DateTimePicker dateTimePicker;
    }
}