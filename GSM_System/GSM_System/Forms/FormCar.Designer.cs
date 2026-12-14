namespace GSM_System.Forms
{
    partial class FormCar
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
            labelBrand = new Label();
            labelModel = new Label();
            labelType = new Label();
            labelCategory = new Label();
            labelConsumption = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            textBoxBrand = new TextBox();
            textBoxModel = new TextBox();
            comboBoxType = new ComboBox();
            checkedListBoxCategory = new CheckedListBox();
            numericUpDownConsumption = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numericUpDownConsumption).BeginInit();
            SuspendLayout();
            // 
            // labelBrand
            // 
            labelBrand.AutoSize = true;
            labelBrand.Location = new Point(27, 24);
            labelBrand.Name = "labelBrand";
            labelBrand.Size = new Size(54, 20);
            labelBrand.TabIndex = 0;
            labelBrand.Text = "Марка";
            // 
            // labelModel
            // 
            labelModel.AutoSize = true;
            labelModel.Location = new Point(27, 72);
            labelModel.Name = "labelModel";
            labelModel.Size = new Size(63, 20);
            labelModel.TabIndex = 1;
            labelModel.Text = "Модель";
            // 
            // labelType
            // 
            labelType.AutoSize = true;
            labelType.Location = new Point(27, 115);
            labelType.Name = "labelType";
            labelType.Size = new Size(35, 20);
            labelType.TabIndex = 2;
            labelType.Text = "Тип";
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(27, 161);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(81, 20);
            labelCategory.TabIndex = 3;
            labelCategory.Text = "Категория";
            // 
            // labelConsumption
            // 
            labelConsumption.AutoSize = true;
            labelConsumption.Location = new Point(27, 264);
            labelConsumption.Name = "labelConsumption";
            labelConsumption.Size = new Size(56, 20);
            labelConsumption.TabIndex = 4;
            labelConsumption.Text = "Расход";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(63, 314);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(94, 29);
            buttonSave.TabIndex = 5;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(247, 314);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 6;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click;
            // 
            // textBoxBrand
            // 
            textBoxBrand.Location = new Point(190, 17);
            textBoxBrand.Name = "textBoxBrand";
            textBoxBrand.Size = new Size(151, 27);
            textBoxBrand.TabIndex = 7;
            // 
            // textBoxModel
            // 
            textBoxModel.Location = new Point(190, 65);
            textBoxModel.Name = "textBoxModel";
            textBoxModel.Size = new Size(151, 27);
            textBoxModel.TabIndex = 8;
            // 
            // comboBoxType
            // 
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Location = new Point(190, 107);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(151, 28);
            comboBoxType.TabIndex = 9;
            // 
            // checkedListBoxCategory
            // 
            checkedListBoxCategory.FormattingEnabled = true;
            checkedListBoxCategory.Location = new Point(191, 161);
            checkedListBoxCategory.Name = "checkedListBoxCategory";
            checkedListBoxCategory.Size = new Size(150, 70);
            checkedListBoxCategory.TabIndex = 10;
            // 
            // numericUpDownConsumption
            // 
            numericUpDownConsumption.DecimalPlaces = 2;
            numericUpDownConsumption.Location = new Point(191, 257);
            numericUpDownConsumption.Name = "numericUpDownConsumption";
            numericUpDownConsumption.Size = new Size(150, 27);
            numericUpDownConsumption.TabIndex = 11;
            // 
            // FormCar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(428, 371);
            Controls.Add(numericUpDownConsumption);
            Controls.Add(checkedListBoxCategory);
            Controls.Add(comboBoxType);
            Controls.Add(textBoxModel);
            Controls.Add(textBoxBrand);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(labelConsumption);
            Controls.Add(labelCategory);
            Controls.Add(labelType);
            Controls.Add(labelModel);
            Controls.Add(labelBrand);
            Name = "FormCar";
            Text = "Машина";
            ((System.ComponentModel.ISupportInitialize)numericUpDownConsumption).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelBrand;
        private Label labelModel;
        private Label labelType;
        private Label labelCategory;
        private Label labelConsumption;
        private Button buttonSave;
        private Button buttonCancel;
        private TextBox textBoxBrand;
        private TextBox textBoxModel;
        private ComboBox comboBoxType;
        private CheckedListBox checkedListBoxCategory;
        private NumericUpDown numericUpDownConsumption;
    }
}