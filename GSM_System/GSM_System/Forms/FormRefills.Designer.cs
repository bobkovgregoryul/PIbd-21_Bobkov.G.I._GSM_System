namespace GSM_System.Forms
{
    partial class FormRefills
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRefills));
            dataGridViewRefills = new DataGridView();
            panel = new Panel();
            buttonDelete = new Button();
            buttonAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRefills).BeginInit();
            panel.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewRefills
            // 
            dataGridViewRefills.AllowUserToAddRows = false;
            dataGridViewRefills.AllowUserToDeleteRows = false;
            dataGridViewRefills.AllowUserToResizeColumns = false;
            dataGridViewRefills.AllowUserToResizeRows = false;
            dataGridViewRefills.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRefills.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRefills.Dock = DockStyle.Fill;
            dataGridViewRefills.Location = new Point(0, 0);
            dataGridViewRefills.MultiSelect = false;
            dataGridViewRefills.Name = "dataGridViewRefills";
            dataGridViewRefills.ReadOnly = true;
            dataGridViewRefills.RowHeadersVisible = false;
            dataGridViewRefills.RowHeadersWidth = 51;
            dataGridViewRefills.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRefills.Size = new Size(654, 450);
            dataGridViewRefills.TabIndex = 5;
            // 
            // panel
            // 
            panel.Controls.Add(buttonDelete);
            panel.Controls.Add(buttonAdd);
            panel.Dock = DockStyle.Right;
            panel.Location = new Point(654, 0);
            panel.Name = "panel";
            panel.Size = new Size(146, 450);
            panel.TabIndex = 4;
            // 
            // buttonDelete
            // 
            buttonDelete.BackColor = SystemColors.ButtonHighlight;
            buttonDelete.BackgroundImage = (Image)resources.GetObject("buttonDelete.BackgroundImage");
            buttonDelete.BackgroundImageLayout = ImageLayout.Stretch;
            buttonDelete.Location = new Point(27, 112);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 96);
            buttonDelete.TabIndex = 7;
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += ButtonDelete_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.BackgroundImage = (Image)resources.GetObject("buttonAdd.BackgroundImage");
            buttonAdd.BackgroundImageLayout = ImageLayout.Stretch;
            buttonAdd.Location = new Point(27, 12);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(94, 94);
            buttonAdd.TabIndex = 0;
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += ButtonAdd_Click;
            // 
            // FormRefills
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewRefills);
            Controls.Add(panel);
            Name = "FormRefills";
            Text = "Заправки";
            Load += FormRefills_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewRefills).EndInit();
            panel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewRefills;
        private Panel panel;
        private Button buttonAdd;
        private Button buttonDelete;
    }
}