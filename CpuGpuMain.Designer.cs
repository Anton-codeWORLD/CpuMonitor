namespace CpuMonitor
{
    partial class CpuGpuMain
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CpuGpuMain));
            this.ChartCpuGpu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.StatusMenu = new System.Windows.Forms.StatusStrip();
            this.toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
            this.ButtonStopProgramm = new System.Windows.Forms.ToolStripMenuItem();
            this.ButtonExitProgramm = new System.Windows.Forms.ToolStripMenuItem();
            this.MainUser = new System.Windows.Forms.MenuStrip();
            this.ButtonProcessor = new System.Windows.Forms.ToolStripMenuItem();
            this.ButtonVideoCard = new System.Windows.Forms.ToolStripMenuItem();
            this.AboutProgramm = new System.Windows.Forms.ToolStripMenuItem();
            this.TimerCpu = new System.Windows.Forms.Timer(this.components);
            this.TimerGpu = new System.Windows.Forms.Timer(this.components);
            this.StatusWork = new System.Windows.Forms.ToolStripStatusLabel();
            this.ProgressLoad = new System.Windows.Forms.ToolStripProgressBar();
            this.LabelProcent = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.ChartCpuGpu)).BeginInit();
            this.StatusMenu.SuspendLayout();
            this.MainUser.SuspendLayout();
            this.SuspendLayout();
            // 
            // ChartCpuGpu
            // 
            chartArea1.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisX.LabelAutoFitMaxFontSize = 15;
            chartArea1.AxisX.LabelAutoFitStyle = ((System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles)(((((((System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.IncreaseFont | System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.DecreaseFont) 
            | System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.StaggeredLabels) 
            | System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.LabelsAngleStep30) 
            | System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.LabelsAngleStep45) 
            | System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.LabelsAngleStep90) 
            | System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.WordWrap)));
            chartArea1.AxisX.MaximumAutoSize = 0F;
            chartArea1.AxisY.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.Name = "ChartArea1";
            this.ChartCpuGpu.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.ChartCpuGpu.Legends.Add(legend1);
            this.ChartCpuGpu.Location = new System.Drawing.Point(0, 27);
            this.ChartCpuGpu.Name = "ChartCpuGpu";
            this.ChartCpuGpu.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Excel;
            series1.BackHatchStyle = System.Windows.Forms.DataVisualization.Charting.ChartHatchStyle.BackwardDiagonal;
            series1.BackSecondaryColor = System.Drawing.Color.White;
            series1.BorderColor = System.Drawing.Color.Transparent;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Color = System.Drawing.Color.Blue;
            series1.EmptyPointStyle.Color = System.Drawing.Color.Black;
            series1.Legend = "Legend1";
            series1.Name = "CPU";
            series1.YValuesPerPoint = 2;
            series2.BackHatchStyle = System.Windows.Forms.DataVisualization.Charting.ChartHatchStyle.BackwardDiagonal;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Area;
            series2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            series2.Legend = "Legend1";
            series2.Name = "GPU";
            this.ChartCpuGpu.Series.Add(series1);
            this.ChartCpuGpu.Series.Add(series2);
            this.ChartCpuGpu.Size = new System.Drawing.Size(839, 351);
            this.ChartCpuGpu.TabIndex = 0;
            this.ChartCpuGpu.Text = "chart1";
            // 
            // StatusMenu
            // 
            this.StatusMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripDropDownButton1,
            this.StatusWork,
            this.ProgressLoad,
            this.LabelProcent});
            this.StatusMenu.Location = new System.Drawing.Point(0, 381);
            this.StatusMenu.Name = "StatusMenu";
            this.StatusMenu.Size = new System.Drawing.Size(839, 22);
            this.StatusMenu.TabIndex = 3;
            this.StatusMenu.Text = "statusStrip1";
            // 
            // toolStripDropDownButton1
            // 
            this.toolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripDropDownButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ButtonStopProgramm,
            this.ButtonExitProgramm});
            this.toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            this.toolStripDropDownButton1.Size = new System.Drawing.Size(13, 20);
            this.toolStripDropDownButton1.Text = "toolStripDropDownButton1";
            // 
            // ButtonStopProgramm
            // 
            this.ButtonStopProgramm.Name = "ButtonStopProgramm";
            this.ButtonStopProgramm.Size = new System.Drawing.Size(248, 22);
            this.ButtonStopProgramm.Text = "Остановить работу программы";
            // 
            // ButtonExitProgramm
            // 
            this.ButtonExitProgramm.Name = "ButtonExitProgramm";
            this.ButtonExitProgramm.Size = new System.Drawing.Size(248, 22);
            this.ButtonExitProgramm.Text = "Выход";
            this.ButtonExitProgramm.Click += new System.EventHandler(this.ButtonExitProgramm_Click);
            // 
            // MainUser
            // 
            this.MainUser.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ButtonProcessor,
            this.ButtonVideoCard,
            this.AboutProgramm});
            this.MainUser.Location = new System.Drawing.Point(0, 0);
            this.MainUser.Name = "MainUser";
            this.MainUser.Size = new System.Drawing.Size(839, 24);
            this.MainUser.TabIndex = 4;
            this.MainUser.Text = "menuStrip1";
            // 
            // ButtonProcessor
            // 
            this.ButtonProcessor.Name = "ButtonProcessor";
            this.ButtonProcessor.Size = new System.Drawing.Size(136, 20);
            this.ButtonProcessor.Text = "Загрузка процессора";
            this.ButtonProcessor.Click += new System.EventHandler(this.ButtonProcessor_Click);
            // 
            // ButtonVideoCard
            // 
            this.ButtonVideoCard.Name = "ButtonVideoCard";
            this.ButtonVideoCard.Size = new System.Drawing.Size(135, 20);
            this.ButtonVideoCard.Text = "Загрузка видеокарты";
            this.ButtonVideoCard.Click += new System.EventHandler(this.ButtonVideoCard_Click);
            // 
            // AboutProgramm
            // 
            this.AboutProgramm.Name = "AboutProgramm";
            this.AboutProgramm.Size = new System.Drawing.Size(94, 20);
            this.AboutProgramm.Text = "О программе";
            this.AboutProgramm.Click += new System.EventHandler(this.AboutProgramm_Click);
            // 
            // TimerCpu
            // 
            this.TimerCpu.Interval = 300;
            this.TimerCpu.Tick += new System.EventHandler(this.TimerCpu_Tick);
            // 
            // TimerGpu
            // 
            this.TimerGpu.Interval = 400;
            this.TimerGpu.Tick += new System.EventHandler(this.TimerGpu_Tick);
            // 
            // StatusWork
            // 
            this.StatusWork.BackColor = System.Drawing.Color.Transparent;
            this.StatusWork.Name = "StatusWork";
            this.StatusWork.Size = new System.Drawing.Size(94, 17);
            this.StatusWork.Text = "CpuGpuMonitor";
            this.StatusWork.Click += new System.EventHandler(this.StatusWork_Click);
            // 
            // ProgressLoad
            // 
            this.ProgressLoad.Name = "ProgressLoad";
            this.ProgressLoad.Size = new System.Drawing.Size(100, 16);
            // 
            // LabelProcent
            // 
            this.LabelProcent.BackColor = System.Drawing.Color.Transparent;
            this.LabelProcent.Name = "LabelProcent";
            this.LabelProcent.Size = new System.Drawing.Size(17, 17);
            this.LabelProcent.Text = "%";
            // 
            // CpuGpuMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(839, 403);
            this.Controls.Add(this.StatusMenu);
            this.Controls.Add(this.MainUser);
            this.Controls.Add(this.ChartCpuGpu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.MainUser;
            this.MaximizeBox = false;
            this.Name = "CpuGpuMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CpuGpuMonitor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CpuGpuMain_FormClosing);
            this.Load += new System.EventHandler(this.CpuGpuMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ChartCpuGpu)).EndInit();
            this.StatusMenu.ResumeLayout(false);
            this.StatusMenu.PerformLayout();
            this.MainUser.ResumeLayout(false);
            this.MainUser.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataVisualization.Charting.Chart ChartCpuGpu;
        private System.Windows.Forms.StatusStrip StatusMenu;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;
        private System.Windows.Forms.MenuStrip MainUser;
        private System.Windows.Forms.ToolStripMenuItem ButtonProcessor;
        private System.Windows.Forms.ToolStripMenuItem ButtonVideoCard;
        private System.Windows.Forms.ToolStripMenuItem AboutProgramm;
        public System.Windows.Forms.Timer TimerCpu;
        private System.Windows.Forms.ToolStripMenuItem ButtonStopProgramm;
        private System.Windows.Forms.ToolStripMenuItem ButtonExitProgramm;
        private System.Windows.Forms.Timer TimerGpu;
        private System.Windows.Forms.ToolStripStatusLabel StatusWork;
        private System.Windows.Forms.ToolStripProgressBar ProgressLoad;
        private System.Windows.Forms.ToolStripStatusLabel LabelProcent;
    }
}

