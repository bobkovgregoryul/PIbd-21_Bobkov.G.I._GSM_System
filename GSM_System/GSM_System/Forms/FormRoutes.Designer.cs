namespace GSM_System.Forms
{
    partial class FormRoutes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRoutes));
            panel = new Panel();
            buttonDelete = new Button();
            buttonUpdate = new Button();
            buttonAdd = new Button();
            dataGridViewRoutes = new DataGridView();
            panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRoutes).BeginInit();
            SuspendLayout();
            // 
            // panel
            // 
            panel.Controls.Add(buttonDelete);
            panel.Controls.Add(buttonUpdate);
            panel.Controls.Add(buttonAdd);
            panel.Dock = DockStyle.Right;
            panel.Location = new Point(663, 0);
            panel.Name = "panel";
            panel.Size = new Size(137, 450);
            panel.TabIndex = 5;
            // 
            // buttonDelete
            // 
            buttonDelete.BackColor = SystemColors.ButtonHighlight;
            buttonDelete.BackgroundImage = (Image)resources.GetObject("buttonDelete.BackgroundImage");
            buttonDelete.BackgroundImageLayout = ImageLayout.Stretch;
            buttonDelete.Location = new Point(22, 211);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 96);
            buttonDelete.TabIndex = 2;
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += ButtonDelete_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.BackgroundImage = (Image)resources.GetObject("buttonUpdate.BackgroundImage");
            buttonUpdate.BackgroundImageLayout = ImageLayout.Stretch;
            buttonUpdate.Location = new Point(22, 116);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(94, 89);
            buttonUpdate.TabIndex = 1;
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += ButtonUpdate_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.BackgroundImage = (Image)resources.GetObject("buttonAdd.BackgroundImage");
            buttonAdd.BackgroundImageLayout = ImageLayout.Stretch;
            buttonAdd.Location = new Point(22, 19);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(94, 91);
            buttonAdd.TabIndex = 0;
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += ButtonAdd_Click;
            // 
            // dataGridViewRoutes
            // 
            dataGridViewRoutes.AllowUserToAddRows = false;
            dataGridViewRoutes.AllowUserToDeleteRows = false;
            dataGridViewRoutes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRoutes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRoutes.Dock = DockStyle.Fill;
            dataGridViewRoutes.Location = new Point(0, 0);
            dataGridViewRoutes.MultiSelect = false;
            dataGridViewRoutes.Name = "dataGridViewRoutes";
            dataGridViewRoutes.ReadOnly = true;
            dataGridViewRoutes.RowHeadersVisible = false;
            dataGridViewRoutes.RowHeadersWidth = 51;
            dataGridViewRoutes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRoutes.Size = new Size(663, 450);
            dataGridViewRoutes.TabIndex = 6;
            // 
            // FormRoutes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewRoutes);
            Controls.Add(panel);
            Name = "FormRoutes";
            Text = "Маршруты";
            Load += FormRoutes_Load;
            panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewRoutes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel;
        private Button buttonDelete;
        private Button buttonUpdate;
        private Button buttonAdd;
        private DataGridView dataGridViewRoutes;
    }
}