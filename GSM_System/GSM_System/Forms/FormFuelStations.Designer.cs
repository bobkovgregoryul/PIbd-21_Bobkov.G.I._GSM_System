namespace GSM_System.Forms
{
    partial class FormFuelStations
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormFuelStations));
            panel = new Panel();
            buttonDelete = new Button();
            buttonUpdate = new Button();
            buttonAdd = new Button();
            dataGridViewFuelStations = new DataGridView();
            panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFuelStations).BeginInit();
            SuspendLayout();
            // 
            // panel
            // 
            panel.Controls.Add(buttonDelete);
            panel.Controls.Add(buttonUpdate);
            panel.Controls.Add(buttonAdd);
            panel.Dock = DockStyle.Right;
            panel.Location = new Point(653, 0);
            panel.Name = "panel";
            panel.Size = new Size(147, 450);
            panel.TabIndex = 0;
            // 
            // buttonDelete
            // 
            buttonDelete.BackgroundImage = (Image)resources.GetObject("buttonDelete.BackgroundImage");
            buttonDelete.BackgroundImageLayout = ImageLayout.Stretch;
            buttonDelete.Location = new Point(28, 257);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 94);
            buttonDelete.TabIndex = 5;
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += ButtonDelete_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.BackgroundImage = (Image)resources.GetObject("buttonUpdate.BackgroundImage");
            buttonUpdate.BackgroundImageLayout = ImageLayout.Stretch;
            buttonUpdate.Location = new Point(28, 138);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(94, 94);
            buttonUpdate.TabIndex = 4;
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += ButtonUpdate_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.BackgroundImage = (Image)resources.GetObject("buttonAdd.BackgroundImage");
            buttonAdd.BackgroundImageLayout = ImageLayout.Stretch;
            buttonAdd.Location = new Point(28, 25);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(94, 94);
            buttonAdd.TabIndex = 3;
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += ButtonAdd_Click;
            // 
            // dataGridViewFuelStations
            // 
            dataGridViewFuelStations.AllowUserToAddRows = false;
            dataGridViewFuelStations.AllowUserToDeleteRows = false;
            dataGridViewFuelStations.AllowUserToResizeColumns = false;
            dataGridViewFuelStations.AllowUserToResizeRows = false;
            dataGridViewFuelStations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewFuelStations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFuelStations.Dock = DockStyle.Fill;
            dataGridViewFuelStations.Location = new Point(0, 0);
            dataGridViewFuelStations.MultiSelect = false;
            dataGridViewFuelStations.Name = "dataGridViewFuelStations";
            dataGridViewFuelStations.ReadOnly = true;
            dataGridViewFuelStations.RowHeadersVisible = false;
            dataGridViewFuelStations.RowHeadersWidth = 51;
            dataGridViewFuelStations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewFuelStations.Size = new Size(653, 450);
            dataGridViewFuelStations.TabIndex = 3;
            // 
            // FormFuelStations
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewFuelStations);
            Controls.Add(panel);
            Name = "FormFuelStations";
            Text = "Заправки";
            Load += FormFuelStations_Load;
            panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewFuelStations).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel;
        private DataGridView dataGridViewFuelStations;
        private Button buttonDelete;
        private Button buttonUpdate;
        private Button buttonAdd;
    }
}