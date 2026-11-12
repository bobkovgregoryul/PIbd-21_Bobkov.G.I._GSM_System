namespace GSM_System.Forms
{
    partial class FormDriver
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
            labelFName = new Label();
            labelLName = new Label();
            labelLType = new Label();
            textBoxFName = new TextBox();
            textBoxLName = new TextBox();
            checkedListBoxLType = new CheckedListBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labelFName
            // 
            labelFName.AutoSize = true;
            labelFName.Location = new Point(33, 38);
            labelFName.Name = "labelFName";
            labelFName.Size = new Size(39, 20);
            labelFName.TabIndex = 0;
            labelFName.Text = "Имя";
            // 
            // labelLName
            // 
            labelLName.AutoSize = true;
            labelLName.Location = new Point(33, 97);
            labelLName.Name = "labelLName";
            labelLName.Size = new Size(73, 20);
            labelLName.TabIndex = 1;
            labelLName.Text = "Фамилия";
            // 
            // labelLType
            // 
            labelLType.AutoSize = true;
            labelLType.Location = new Point(33, 160);
            labelLType.Name = "labelLType";
            labelLType.Size = new Size(119, 20);
            labelLType.TabIndex = 2;
            labelLType.Text = "Категория прав";
            // 
            // textBoxFName
            // 
            textBoxFName.Location = new Point(179, 31);
            textBoxFName.Name = "textBoxFName";
            textBoxFName.Size = new Size(173, 27);
            textBoxFName.TabIndex = 3;
            // 
            // textBoxLName
            // 
            textBoxLName.Location = new Point(179, 90);
            textBoxLName.Name = "textBoxLName";
            textBoxLName.Size = new Size(173, 27);
            textBoxLName.TabIndex = 4;
            // 
            // checkedListBoxLType
            // 
            checkedListBoxLType.FormattingEnabled = true;
            checkedListBoxLType.Location = new Point(179, 160);
            checkedListBoxLType.Name = "checkedListBoxLType";
            checkedListBoxLType.Size = new Size(173, 92);
            checkedListBoxLType.TabIndex = 5;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(73, 292);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(94, 29);
            buttonSave.TabIndex = 6;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(216, 292);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Отменить";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click;
            // 
            // FormDriver
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(396, 333);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(checkedListBoxLType);
            Controls.Add(textBoxLName);
            Controls.Add(textBoxFName);
            Controls.Add(labelLType);
            Controls.Add(labelLName);
            Controls.Add(labelFName);
            Name = "FormDriver";
            Text = "Водитель";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFName;
        private Label labelLName;
        private Label labelLType;
        private TextBox textBoxFName;
        private TextBox textBoxLName;
        private CheckedListBox checkedListBoxLType;
        private Button buttonSave;
        private Button buttonCancel;
    }
}