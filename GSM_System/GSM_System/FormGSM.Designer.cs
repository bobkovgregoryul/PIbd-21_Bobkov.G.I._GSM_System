namespace GSM_System
{
    partial class FormGSM
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGSM));
            menuStrip = new MenuStrip();
            Data = new ToolStripMenuItem();
            toolStripMenuItemCar = new ToolStripMenuItem();
            toolStripMenuItemDriver = new ToolStripMenuItem();
            toolStripMenuItemFuelStation = new ToolStripMenuItem();
            toolStripMenuItemRoute = new ToolStripMenuItem();
            Operations = new ToolStripMenuItem();
            toolStripMenuItemRefill = new ToolStripMenuItem();
            toolStripMenuItemTrip = new ToolStripMenuItem();
            FinalDocument = new ToolStripMenuItem();
            WordReportToolStripMenuItem = new ToolStripMenuItem();
            OperationsExcelToolStripMenuItem = new ToolStripMenuItem();
            PDFToolStripMenuItem = new ToolStripMenuItem();
            ExcelAdditionToolStripMenuItem = new ToolStripMenuItem();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { Data, Operations, FinalDocument });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(800, 28);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // Data
            // 
            Data.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemCar, toolStripMenuItemDriver, toolStripMenuItemFuelStation, toolStripMenuItemRoute });
            Data.Name = "Data";
            Data.Size = new Size(117, 24);
            Data.Text = "Справочники";
            // 
            // toolStripMenuItemCar
            // 
            toolStripMenuItemCar.Name = "toolStripMenuItemCar";
            toolStripMenuItemCar.Size = new Size(157, 26);
            toolStripMenuItemCar.Text = "Машина";
            toolStripMenuItemCar.Click += ToolStripMenuItemCar_Click;
            // 
            // toolStripMenuItemDriver
            // 
            toolStripMenuItemDriver.Name = "toolStripMenuItemDriver";
            toolStripMenuItemDriver.Size = new Size(157, 26);
            toolStripMenuItemDriver.Text = "Водитель";
            toolStripMenuItemDriver.Click += ToolStripMenuItemDriver_Click;
            // 
            // toolStripMenuItemFuelStation
            // 
            toolStripMenuItemFuelStation.Name = "toolStripMenuItemFuelStation";
            toolStripMenuItemFuelStation.Size = new Size(157, 26);
            toolStripMenuItemFuelStation.Text = "АЗС";
            toolStripMenuItemFuelStation.Click += ToolStripMenuItemFuelStation_Click;
            // 
            // toolStripMenuItemRoute
            // 
            toolStripMenuItemRoute.Name = "toolStripMenuItemRoute";
            toolStripMenuItemRoute.Size = new Size(157, 26);
            toolStripMenuItemRoute.Text = "Маршрут";
            toolStripMenuItemRoute.Click += ToolStripMenuItemRoute_Click;
            // 
            // Operations
            // 
            Operations.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemRefill, toolStripMenuItemTrip });
            Operations.Name = "Operations";
            Operations.Size = new Size(95, 24);
            Operations.Text = "Операции";
            // 
            // toolStripMenuItemRefill
            // 
            toolStripMenuItemRefill.Name = "toolStripMenuItemRefill";
            toolStripMenuItemRefill.Size = new Size(221, 26);
            toolStripMenuItemRefill.Text = "Заправка машины";
            toolStripMenuItemRefill.Click += ToolStripMenuItemRefill_Click;
            // 
            // toolStripMenuItemTrip
            // 
            toolStripMenuItemTrip.Name = "toolStripMenuItemTrip";
            toolStripMenuItemTrip.Size = new Size(221, 26);
            toolStripMenuItemTrip.Text = "Выбор маршрута";
            toolStripMenuItemTrip.Click += ToolStripMenuItemTrip_Click;
            // 
            // FinalDocument
            // 
            FinalDocument.DropDownItems.AddRange(new ToolStripItem[] { WordReportToolStripMenuItem, OperationsExcelToolStripMenuItem, PDFToolStripMenuItem, ExcelAdditionToolStripMenuItem });
            FinalDocument.Name = "FinalDocument";
            FinalDocument.Size = new Size(73, 24);
            FinalDocument.Text = "Отчеты";
            // 
            // WordReportToolStripMenuItem
            // 
            WordReportToolStripMenuItem.Name = "WordReportToolStripMenuItem";
            WordReportToolStripMenuItem.Size = new Size(236, 26);
            WordReportToolStripMenuItem.Text = "Справочники (Word)";
            WordReportToolStripMenuItem.Click += WordReportToolStripMenuItem_Click;
            // 
            // OperationsExcelToolStripMenuItem
            // 
            OperationsExcelToolStripMenuItem.Name = "OperationsExcelToolStripMenuItem";
            OperationsExcelToolStripMenuItem.Size = new Size(236, 26);
            OperationsExcelToolStripMenuItem.Text = "Операции (Excel)";
            OperationsExcelToolStripMenuItem.Click += OperationsExcelToolStripMenuItem_Click;
            // 
            // PDFToolStripMenuItem
            // 
            PDFToolStripMenuItem.Name = "PDFToolStripMenuItem";
            PDFToolStripMenuItem.Size = new Size(236, 26);
            PDFToolStripMenuItem.Text = "Диаграмма (PDF)";
            PDFToolStripMenuItem.Click += PDFToolStripMenuItem_Click;
            // 
            // ExcelAdditionToolStripMenuItem
            // 
            ExcelAdditionToolStripMenuItem.Name = "ExcelAdditionToolStripMenuItem";
            ExcelAdditionToolStripMenuItem.Size = new Size(236, 26);
            ExcelAdditionToolStripMenuItem.Text = "Доп (Excel)";
            ExcelAdditionToolStripMenuItem.Click += ExcelAdditionToolStripMenuItem_Click;
            // 
            // FormGSM
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "FormGSM";
            Text = "ГСМ";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem Data;
        private ToolStripMenuItem Operations;
        private ToolStripMenuItem FinalDocument;
        private ToolStripMenuItem toolStripMenuItemCar;
        private ToolStripMenuItem toolStripMenuItemDriver;
        private ToolStripMenuItem toolStripMenuItemFuelStation;
        private ToolStripMenuItem toolStripMenuItemRoute;
        private ToolStripMenuItem toolStripMenuItemRefill;
        private ToolStripMenuItem toolStripMenuItemTrip;
        private ToolStripMenuItem WordReportToolStripMenuItem;
        private ToolStripMenuItem OperationsExcelToolStripMenuItem;
        private ToolStripMenuItem PDFToolStripMenuItem;
        private ToolStripMenuItem ExcelAdditionToolStripMenuItem;
    }
}
