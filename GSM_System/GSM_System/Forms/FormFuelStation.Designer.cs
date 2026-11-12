namespace GSM_System.Forms
{
    partial class FormFuelStation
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
            labelName = new Label();
            labelType = new Label();
            labelCost = new Label();
            labelAmount = new Label();
            textBoxName = new TextBox();
            comboBoxType = new ComboBox();
            numericUpDownCost = new NumericUpDown();
            numericUpDownAmount = new NumericUpDown();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCost).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAmount).BeginInit();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(26, 30);
            labelName.Name = "labelName";
            labelName.Size = new Size(77, 20);
            labelName.TabIndex = 0;
            labelName.Text = "Название";
            // 
            // labelType
            // 
            labelType.AutoSize = true;
            labelType.Location = new Point(26, 84);
            labelType.Name = "labelType";
            labelType.Size = new Size(96, 20);
            labelType.TabIndex = 1;
            labelType.Text = "Тип топлива";
            // 
            // labelCost
            // 
            labelCost.AutoSize = true;
            labelCost.Location = new Point(26, 136);
            labelCost.Name = "labelCost";
            labelCost.Size = new Size(45, 20);
            labelCost.TabIndex = 2;
            labelCost.Text = "Цена";
            // 
            // labelAmount
            // 
            labelAmount.AutoSize = true;
            labelAmount.Location = new Point(26, 186);
            labelAmount.Name = "labelAmount";
            labelAmount.Size = new Size(90, 20);
            labelAmount.TabIndex = 3;
            labelAmount.Text = "Количество";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(155, 23);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(160, 27);
            textBoxName.TabIndex = 4;
            // 
            // comboBoxType
            // 
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Location = new Point(155, 76);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(160, 28);
            comboBoxType.TabIndex = 5;
            // 
            // numericUpDownCost
            // 
            numericUpDownCost.DecimalPlaces = 2;
            numericUpDownCost.Location = new Point(155, 129);
            numericUpDownCost.Name = "numericUpDownCost";
            numericUpDownCost.Size = new Size(160, 27);
            numericUpDownCost.TabIndex = 6;
            // 
            // numericUpDownAmount
            // 
            numericUpDownAmount.DecimalPlaces = 2;
            numericUpDownAmount.Location = new Point(155, 179);
            numericUpDownAmount.Name = "numericUpDownAmount";
            numericUpDownAmount.Size = new Size(160, 27);
            numericUpDownAmount.TabIndex = 7;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(64, 281);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(94, 29);
            buttonSave.TabIndex = 8;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(187, 281);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 9;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click;
            // 
            // FormFuelStation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(354, 347);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(numericUpDownAmount);
            Controls.Add(numericUpDownCost);
            Controls.Add(comboBoxType);
            Controls.Add(textBoxName);
            Controls.Add(labelAmount);
            Controls.Add(labelCost);
            Controls.Add(labelType);
            Controls.Add(labelName);
            Name = "FormFuelStation";
            Text = "Заправка";
            ((System.ComponentModel.ISupportInitialize)numericUpDownCost).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAmount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelName;
        private Label labelType;
        private Label labelCost;
        private Label labelAmount;
        private TextBox textBoxName;
        private ComboBox comboBoxType;
        private NumericUpDown numericUpDownCost;
        private NumericUpDown numericUpDownAmount;
        private Button buttonSave;
        private Button buttonCancel;
    }
}