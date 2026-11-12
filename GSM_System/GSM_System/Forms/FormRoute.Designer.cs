namespace GSM_System.Forms
{
    partial class FormRoute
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
            numericUpDownDistance = new NumericUpDown();
            labelDistance = new Label();
            textBoxEndP = new TextBox();
            textBoxStartP = new TextBox();
            labelEndP = new Label();
            labelStartP = new Label();
            buttonCancel = new Button();
            buttonSave = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDistance).BeginInit();
            SuspendLayout();
            // 
            // numericUpDownDistance
            // 
            numericUpDownDistance.DecimalPlaces = 2;
            numericUpDownDistance.Location = new Point(190, 157);
            numericUpDownDistance.Name = "numericUpDownDistance";
            numericUpDownDistance.Size = new Size(151, 27);
            numericUpDownDistance.TabIndex = 23;
            // 
            // labelDistance
            // 
            labelDistance.AutoSize = true;
            labelDistance.Location = new Point(27, 159);
            labelDistance.Name = "labelDistance";
            labelDistance.Size = new Size(57, 20);
            labelDistance.TabIndex = 22;
            labelDistance.Text = "Длина ";
            // 
            // textBoxEndP
            // 
            textBoxEndP.Location = new Point(190, 76);
            textBoxEndP.Name = "textBoxEndP";
            textBoxEndP.Size = new Size(151, 27);
            textBoxEndP.TabIndex = 27;
            // 
            // textBoxStartP
            // 
            textBoxStartP.Location = new Point(190, 28);
            textBoxStartP.Name = "textBoxStartP";
            textBoxStartP.Size = new Size(151, 27);
            textBoxStartP.TabIndex = 26;
            // 
            // labelEndP
            // 
            labelEndP.AutoSize = true;
            labelEndP.Location = new Point(27, 83);
            labelEndP.Name = "labelEndP";
            labelEndP.Size = new Size(53, 20);
            labelEndP.TabIndex = 25;
            labelEndP.Text = "Конец";
            // 
            // labelStartP
            // 
            labelStartP.AutoSize = true;
            labelStartP.Location = new Point(27, 35);
            labelStartP.Name = "labelStartP";
            labelStartP.Size = new Size(61, 20);
            labelStartP.TabIndex = 24;
            labelStartP.Text = "Начало";
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(231, 234);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 29;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(47, 234);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(94, 29);
            buttonSave.TabIndex = 28;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // FormRoute
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 300);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(textBoxEndP);
            Controls.Add(textBoxStartP);
            Controls.Add(labelEndP);
            Controls.Add(labelStartP);
            Controls.Add(numericUpDownDistance);
            Controls.Add(labelDistance);
            Name = "FormRoute";
            Text = "Маршрут";
            ((System.ComponentModel.ISupportInitialize)numericUpDownDistance).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericUpDownDistance;
        private Label labelDistance;
        private TextBox textBoxEndP;
        private TextBox textBoxStartP;
        private Label labelEndP;
        private Label labelStartP;
        private Button buttonCancel;
        private Button buttonSave;
    }
}