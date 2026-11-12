namespace GSM_System.Forms
{
    partial class FormRouteSheets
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRouteSheets));
            dataGridViewRouteSheets = new DataGridView();
            buttonAdd = new Button();
            panel = new Panel();
            buttonDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRouteSheets).BeginInit();
            panel.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewRouteSheets
            // 
            dataGridViewRouteSheets.AllowUserToAddRows = false;
            dataGridViewRouteSheets.AllowUserToDeleteRows = false;
            dataGridViewRouteSheets.AllowUserToResizeColumns = false;
            dataGridViewRouteSheets.AllowUserToResizeRows = false;
            dataGridViewRouteSheets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRouteSheets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRouteSheets.Dock = DockStyle.Fill;
            dataGridViewRouteSheets.Location = new Point(0, 0);
            dataGridViewRouteSheets.MultiSelect = false;
            dataGridViewRouteSheets.Name = "dataGridViewRouteSheets";
            dataGridViewRouteSheets.ReadOnly = true;
            dataGridViewRouteSheets.RowHeadersVisible = false;
            dataGridViewRouteSheets.RowHeadersWidth = 51;
            dataGridViewRouteSheets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRouteSheets.Size = new Size(654, 450);
            dataGridViewRouteSheets.TabIndex = 7;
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
            // panel
            // 
            panel.Controls.Add(buttonDelete);
            panel.Controls.Add(buttonAdd);
            panel.Dock = DockStyle.Right;
            panel.Location = new Point(654, 0);
            panel.Name = "panel";
            panel.Size = new Size(146, 450);
            panel.TabIndex = 6;
            // 
            // buttonDelete
            // 
            buttonDelete.BackColor = SystemColors.ButtonHighlight;
            buttonDelete.BackgroundImage = (Image)resources.GetObject("buttonDelete.BackgroundImage");
            buttonDelete.BackgroundImageLayout = ImageLayout.Stretch;
            buttonDelete.Location = new Point(27, 112);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 96);
            buttonDelete.TabIndex = 3;
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += ButtonDelete_Click;
            // 
            // FormRouteSheets
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewRouteSheets);
            Controls.Add(panel);
            Name = "FormRouteSheets";
            Text = "Маршрутные листы";
            Load += FormRouteSheets_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewRouteSheets).EndInit();
            panel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewRouteSheets;
        private Button buttonAdd;
        private Panel panel;
        private Button buttonDelete;
    }
}