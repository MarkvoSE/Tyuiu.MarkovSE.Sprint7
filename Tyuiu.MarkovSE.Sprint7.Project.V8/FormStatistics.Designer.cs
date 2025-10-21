namespace Tyuiu.MarkovSE.Sprint7.Project.V8
{
    partial class FormStatistics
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            chartMarkToSpeed_MSE = new System.Windows.Forms.DataVisualization.Charting.Chart();
            splitContainer_MSE = new SplitContainer();
            groupBoxGrid_MSE = new GroupBox();
            labelAquaRowCount_MSE = new Label();
            labelRedRowsCount_MSE = new Label();
            groupBoxAuto_MSE = new GroupBox();
            labelPopularMark_MSE = new Label();
            labelPopularLocation_MSE = new Label();
            labelAutoCondition_MSE = new Label();
            labelAutoCount_MSE = new Label();
            groupBoxAutoStats_MSE = new GroupBox();
            labelMaxFuel_MSE = new Label();
            labelMinLoad_MSE = new Label();
            labelAvgLoad_MSE = new Label();
            labelMinFuel_MSE = new Label();
            labelAvgSpeed_MSE = new Label();
            labelMinSpeed_MSE = new Label();
            labelAvgFuel_MSE = new Label();
            labelMaxLoad_MSE = new Label();
            labelMaxSpeed_MSE = new Label();
            groupBoxDrivers_MSE = new GroupBox();
            labelRichDriver_MSE = new Label();
            labelDriverCount_MSE = new Label();
            ((System.ComponentModel.ISupportInitialize)chartMarkToSpeed_MSE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer_MSE).BeginInit();
            splitContainer_MSE.Panel1.SuspendLayout();
            splitContainer_MSE.Panel2.SuspendLayout();
            splitContainer_MSE.SuspendLayout();
            groupBoxGrid_MSE.SuspendLayout();
            groupBoxAuto_MSE.SuspendLayout();
            groupBoxAutoStats_MSE.SuspendLayout();
            groupBoxDrivers_MSE.SuspendLayout();
            SuspendLayout();
            // 
            // chartMarkToSpeed_MSE
            // 
            chartArea1.Name = "ChartArea1";
            chartMarkToSpeed_MSE.ChartAreas.Add(chartArea1);
            chartMarkToSpeed_MSE.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartMarkToSpeed_MSE.Legends.Add(legend1);
            chartMarkToSpeed_MSE.Location = new Point(0, 0);
            chartMarkToSpeed_MSE.Name = "chartMarkToSpeed_MSE";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Range;
            series1.IsVisibleInLegend = false;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            series1.YValuesPerPoint = 2;
            chartMarkToSpeed_MSE.Series.Add(series1);
            chartMarkToSpeed_MSE.Size = new Size(400, 450);
            chartMarkToSpeed_MSE.TabIndex = 0;
            title1.Name = "Соотношение марок и колчиества";
            chartMarkToSpeed_MSE.Titles.Add(title1);
            // 
            // splitContainer_MSE
            // 
            splitContainer_MSE.Dock = DockStyle.Fill;
            splitContainer_MSE.Location = new Point(0, 0);
            splitContainer_MSE.Name = "splitContainer_MSE";
            // 
            // splitContainer_MSE.Panel1
            // 
            splitContainer_MSE.Panel1.Controls.Add(groupBoxGrid_MSE);
            splitContainer_MSE.Panel1.Controls.Add(groupBoxAuto_MSE);
            splitContainer_MSE.Panel1.Controls.Add(groupBoxAutoStats_MSE);
            splitContainer_MSE.Panel1.Controls.Add(groupBoxDrivers_MSE);
            // 
            // splitContainer_MSE.Panel2
            // 
            splitContainer_MSE.Panel2.Controls.Add(chartMarkToSpeed_MSE);
            splitContainer_MSE.Size = new Size(1069, 450);
            splitContainer_MSE.SplitterDistance = 665;
            splitContainer_MSE.TabIndex = 1;
            // 
            // groupBoxGrid_MSE
            // 
            groupBoxGrid_MSE.Controls.Add(labelAquaRowCount_MSE);
            groupBoxGrid_MSE.Controls.Add(labelRedRowsCount_MSE);
            groupBoxGrid_MSE.Location = new Point(364, 143);
            groupBoxGrid_MSE.Name = "groupBoxGrid_MSE";
            groupBoxGrid_MSE.Size = new Size(298, 284);
            groupBoxGrid_MSE.TabIndex = 0;
            groupBoxGrid_MSE.TabStop = false;
            groupBoxGrid_MSE.Text = "Таблица";
            // 
            // labelAquaRowCount_MSE
            // 
            labelAquaRowCount_MSE.AutoSize = true;
            labelAquaRowCount_MSE.Location = new Point(6, 201);
            labelAquaRowCount_MSE.Name = "labelAquaRowCount_MSE";
            labelAquaRowCount_MSE.Size = new Size(233, 20);
            labelAquaRowCount_MSE.TabIndex = 0;
            labelAquaRowCount_MSE.Text = "Количество добавленных строк:";
            // 
            // labelRedRowsCount_MSE
            // 
            labelRedRowsCount_MSE.AutoSize = true;
            labelRedRowsCount_MSE.Location = new Point(6, 51);
            labelRedRowsCount_MSE.Name = "labelRedRowsCount_MSE";
            labelRedRowsCount_MSE.Size = new Size(214, 20);
            labelRedRowsCount_MSE.TabIndex = 0;
            labelRedRowsCount_MSE.Text = "Количество удаленных строк:";
            // 
            // groupBoxAuto_MSE
            // 
            groupBoxAuto_MSE.Controls.Add(labelPopularMark_MSE);
            groupBoxAuto_MSE.Controls.Add(labelPopularLocation_MSE);
            groupBoxAuto_MSE.Controls.Add(labelAutoCondition_MSE);
            groupBoxAuto_MSE.Controls.Add(labelAutoCount_MSE);
            groupBoxAuto_MSE.Location = new Point(223, 12);
            groupBoxAuto_MSE.Name = "groupBoxAuto_MSE";
            groupBoxAuto_MSE.Size = new Size(439, 125);
            groupBoxAuto_MSE.TabIndex = 0;
            groupBoxAuto_MSE.TabStop = false;
            groupBoxAuto_MSE.Text = "Машины";
            // 
            // labelPopularMark_MSE
            // 
            labelPopularMark_MSE.AutoSize = true;
            labelPopularMark_MSE.Location = new Point(6, 32);
            labelPopularMark_MSE.Name = "labelPopularMark_MSE";
            labelPopularMark_MSE.Size = new Size(191, 20);
            labelPopularMark_MSE.TabIndex = 0;
            labelPopularMark_MSE.Text = "Самая популярная марка:";
            // 
            // labelPopularLocation_MSE
            // 
            labelPopularLocation_MSE.AutoSize = true;
            labelPopularLocation_MSE.Location = new Point(6, 72);
            labelPopularLocation_MSE.Name = "labelPopularLocation_MSE";
            labelPopularLocation_MSE.Size = new Size(191, 20);
            labelPopularLocation_MSE.TabIndex = 0;
            labelPopularLocation_MSE.Text = "Самое популярное место:";
            // 
            // labelAutoCondition_MSE
            // 
            labelAutoCondition_MSE.AutoSize = true;
            labelAutoCondition_MSE.Location = new Point(6, 52);
            labelAutoCondition_MSE.Name = "labelAutoCondition_MSE";
            labelAutoCondition_MSE.Size = new Size(241, 20);
            labelAutoCondition_MSE.TabIndex = 0;
            labelAutoCondition_MSE.Text = "Подавляющее состояние машин:";
            // 
            // labelAutoCount_MSE
            // 
            labelAutoCount_MSE.AutoSize = true;
            labelAutoCount_MSE.Location = new Point(6, 92);
            labelAutoCount_MSE.Name = "labelAutoCount_MSE";
            labelAutoCount_MSE.Size = new Size(146, 20);
            labelAutoCount_MSE.TabIndex = 0;
            labelAutoCount_MSE.Text = "Количество машин:";
            // 
            // groupBoxAutoStats_MSE
            // 
            groupBoxAutoStats_MSE.Controls.Add(labelMaxFuel_MSE);
            groupBoxAutoStats_MSE.Controls.Add(labelMinLoad_MSE);
            groupBoxAutoStats_MSE.Controls.Add(labelAvgLoad_MSE);
            groupBoxAutoStats_MSE.Controls.Add(labelMinFuel_MSE);
            groupBoxAutoStats_MSE.Controls.Add(labelAvgSpeed_MSE);
            groupBoxAutoStats_MSE.Controls.Add(labelMinSpeed_MSE);
            groupBoxAutoStats_MSE.Controls.Add(labelAvgFuel_MSE);
            groupBoxAutoStats_MSE.Controls.Add(labelMaxLoad_MSE);
            groupBoxAutoStats_MSE.Controls.Add(labelMaxSpeed_MSE);
            groupBoxAutoStats_MSE.Location = new Point(12, 143);
            groupBoxAutoStats_MSE.Name = "groupBoxAutoStats_MSE";
            groupBoxAutoStats_MSE.Size = new Size(346, 284);
            groupBoxAutoStats_MSE.TabIndex = 0;
            groupBoxAutoStats_MSE.TabStop = false;
            groupBoxAutoStats_MSE.Text = "Характеристики машин";
            // 
            // labelMaxFuel_MSE
            // 
            labelMaxFuel_MSE.AutoSize = true;
            labelMaxFuel_MSE.Location = new Point(6, 201);
            labelMaxFuel_MSE.Name = "labelMaxFuel_MSE";
            labelMaxFuel_MSE.Size = new Size(206, 20);
            labelMaxFuel_MSE.TabIndex = 0;
            labelMaxFuel_MSE.Text = "Максимум расхода топлива:";
            // 
            // labelMinLoad_MSE
            // 
            labelMinLoad_MSE.AutoSize = true;
            labelMinLoad_MSE.Location = new Point(6, 141);
            labelMinLoad_MSE.Name = "labelMinLoad_MSE";
            labelMinLoad_MSE.Size = new Size(185, 20);
            labelMinLoad_MSE.TabIndex = 0;
            labelMinLoad_MSE.Text = "Минимум грузоподъема:";
            // 
            // labelAvgLoad_MSE
            // 
            labelAvgLoad_MSE.AutoSize = true;
            labelAvgLoad_MSE.Location = new Point(6, 171);
            labelAvgLoad_MSE.Name = "labelAvgLoad_MSE";
            labelAvgLoad_MSE.Size = new Size(169, 20);
            labelAvgLoad_MSE.TabIndex = 0;
            labelAvgLoad_MSE.Text = "Средний грузоподъем:";
            // 
            // labelMinFuel_MSE
            // 
            labelMinFuel_MSE.AutoSize = true;
            labelMinFuel_MSE.Location = new Point(6, 231);
            labelMinFuel_MSE.Name = "labelMinFuel_MSE";
            labelMinFuel_MSE.Size = new Size(202, 20);
            labelMinFuel_MSE.TabIndex = 0;
            labelMinFuel_MSE.Text = "Минимум расхода топлива:";
            // 
            // labelAvgSpeed_MSE
            // 
            labelAvgSpeed_MSE.AutoSize = true;
            labelAvgSpeed_MSE.Location = new Point(6, 81);
            labelAvgSpeed_MSE.Name = "labelAvgSpeed_MSE";
            labelAvgSpeed_MSE.Size = new Size(137, 20);
            labelAvgSpeed_MSE.TabIndex = 0;
            labelAvgSpeed_MSE.Text = "Средняя скорость:";
            // 
            // labelMinSpeed_MSE
            // 
            labelMinSpeed_MSE.AutoSize = true;
            labelMinSpeed_MSE.Location = new Point(6, 51);
            labelMinSpeed_MSE.Name = "labelMinSpeed_MSE";
            labelMinSpeed_MSE.Size = new Size(178, 20);
            labelMinSpeed_MSE.TabIndex = 0;
            labelMinSpeed_MSE.Text = "Минимальная скорость:";
            // 
            // labelAvgFuel_MSE
            // 
            labelAvgFuel_MSE.AutoSize = true;
            labelAvgFuel_MSE.Location = new Point(6, 261);
            labelAvgFuel_MSE.Name = "labelAvgFuel_MSE";
            labelAvgFuel_MSE.Size = new Size(186, 20);
            labelAvgFuel_MSE.TabIndex = 0;
            labelAvgFuel_MSE.Text = "Средний расход топлива:";
            // 
            // labelMaxLoad_MSE
            // 
            labelMaxLoad_MSE.AutoSize = true;
            labelMaxLoad_MSE.Location = new Point(6, 111);
            labelMaxLoad_MSE.Name = "labelMaxLoad_MSE";
            labelMaxLoad_MSE.Size = new Size(189, 20);
            labelMaxLoad_MSE.TabIndex = 0;
            labelMaxLoad_MSE.Text = "Максимум грузоподъема:";
            // 
            // labelMaxSpeed_MSE
            // 
            labelMaxSpeed_MSE.AutoSize = true;
            labelMaxSpeed_MSE.Location = new Point(6, 21);
            labelMaxSpeed_MSE.Name = "labelMaxSpeed_MSE";
            labelMaxSpeed_MSE.Size = new Size(182, 20);
            labelMaxSpeed_MSE.TabIndex = 0;
            labelMaxSpeed_MSE.Text = "Максимальная скорость:";
            // 
            // groupBoxDrivers_MSE
            // 
            groupBoxDrivers_MSE.Controls.Add(labelRichDriver_MSE);
            groupBoxDrivers_MSE.Controls.Add(labelDriverCount_MSE);
            groupBoxDrivers_MSE.Location = new Point(12, 12);
            groupBoxDrivers_MSE.Name = "groupBoxDrivers_MSE";
            groupBoxDrivers_MSE.Size = new Size(205, 125);
            groupBoxDrivers_MSE.TabIndex = 0;
            groupBoxDrivers_MSE.TabStop = false;
            groupBoxDrivers_MSE.Text = "Водители";
            // 
            // labelRichDriver_MSE
            // 
            labelRichDriver_MSE.AutoSize = true;
            labelRichDriver_MSE.Location = new Point(6, 75);
            labelRichDriver_MSE.Name = "labelRichDriver_MSE";
            labelRichDriver_MSE.Size = new Size(122, 20);
            labelRichDriver_MSE.TabIndex = 0;
            labelRichDriver_MSE.Text = "Самый богатый:";
            // 
            // labelDriverCount_MSE
            // 
            labelDriverCount_MSE.AutoSize = true;
            labelDriverCount_MSE.Location = new Point(6, 35);
            labelDriverCount_MSE.Name = "labelDriverCount_MSE";
            labelDriverCount_MSE.Size = new Size(93, 20);
            labelDriverCount_MSE.TabIndex = 0;
            labelDriverCount_MSE.Text = "Количество:";
            // 
            // FormStatistics
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1069, 450);
            Controls.Add(splitContainer_MSE);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormStatistics";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Статистика";
            Load += FormStatistics_Load;
            ((System.ComponentModel.ISupportInitialize)chartMarkToSpeed_MSE).EndInit();
            splitContainer_MSE.Panel1.ResumeLayout(false);
            splitContainer_MSE.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer_MSE).EndInit();
            splitContainer_MSE.ResumeLayout(false);
            groupBoxGrid_MSE.ResumeLayout(false);
            groupBoxGrid_MSE.PerformLayout();
            groupBoxAuto_MSE.ResumeLayout(false);
            groupBoxAuto_MSE.PerformLayout();
            groupBoxAutoStats_MSE.ResumeLayout(false);
            groupBoxAutoStats_MSE.PerformLayout();
            groupBoxDrivers_MSE.ResumeLayout(false);
            groupBoxDrivers_MSE.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartMarkToSpeed_MSE;
        private SplitContainer splitContainer_MSE;
        private GroupBox groupBoxGrid_MSE;
        private GroupBox groupBoxAuto_MSE;
        private GroupBox groupBoxAutoStats_MSE;
        private GroupBox groupBoxDrivers_MSE;
        private Label labelRichDriver_MSE;
        private Label labelDriverCount_MSE;
        private Label labelPopularMark_MSE;
        private Label labelPopularLocation_MSE;
        private Label labelAutoCondition_MSE;
        private Label labelAutoCount_MSE;
        private Label labelMaxFuel_MSE;
        private Label labelMinLoad_MSE;
        private Label labelAvgLoad_MSE;
        private Label labelMinFuel_MSE;
        private Label labelAvgSpeed_MSE;
        private Label labelMinSpeed_MSE;
        private Label labelAvgFuel_MSE;
        private Label labelMaxLoad_MSE;
        private Label labelMaxSpeed_MSE;
        private Label labelAquaRowCount_MSE;
        private Label labelRedRowsCount_MSE;
    }
}