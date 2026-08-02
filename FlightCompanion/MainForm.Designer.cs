namespace FlightCompanion
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            lblTimer = new Label();
            lblStatus = new Label();
            btnStart = new Button();
            btnStop = new Button();
            btnReset = new Button();
            displayTimer = new System.Windows.Forms.Timer(components);
            lblTodayTitle = new Label();
            lblTodayTotal = new Label();
            lblCurrentTitle = new Label();
            grpDailyResults = new GroupBox();
            lblMsfsFlightTime = new Label();
            txtMsfsFlightTime = new TextBox();
            lblMsfsTimeFormat = new Label();
            lblPassiveIncome = new Label();
            txtPassiveIncome = new TextBox();
            lblPassiveIncomeUnits = new Label();
            lblInsurancePayout = new Label();
            txtInsurancePayout = new TextBox();
            lblInsurancePayoutUnits = new Label();
            btnSaveDailyResults = new Button();
            lblDailySaveStatus = new Label();
            grpDailySummary = new GroupBox();
            lblNetPassiveIncomeTitle = new Label();
            lblNetPassiveIncome = new Label();
            lblGrossCreditsPerHourTitle = new Label();
            lblGrossCreditsPerHour = new Label();
            lblNetCreditsPerHourTitle = new Label();
            lblNetCreditsPerHour = new Label();
            grpDailyResults.SuspendLayout();
            grpDailySummary.SuspendLayout();
            SuspendLayout();
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblTimer.ForeColor = SystemColors.ControlText;
            lblTimer.Location = new Point(78, 28);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(246, 72);
            lblTimer.TabIndex = 0;
            lblTimer.Text = "00:00:00";
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(129, 100);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(130, 23);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Engine Stopped";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(35, 145);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(100, 40);
            btnStart.TabIndex = 2;
            btnStart.Text = "Engine Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(145, 145);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(100, 40);
            btnStop.TabIndex = 3;
            btnStop.Text = "Engine Stop";
            btnStop.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(261, 150);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(100, 30);
            btnReset.TabIndex = 4;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            // 
            // displayTimer
            // 
            displayTimer.Interval = 250;
            // 
            // lblTodayTitle
            // 
            lblTodayTitle.AutoSize = true;
            lblTodayTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTodayTitle.Location = new Point(107, 188);
            lblTodayTitle.Name = "lblTodayTitle";
            lblTodayTitle.Size = new Size(175, 25);
            lblTodayTitle.TabIndex = 5;
            lblTodayTitle.Text = "Today's Flight Time";
            // 
            // lblTodayTotal
            // 
            lblTodayTotal.AutoSize = true;
            lblTodayTotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTodayTotal.Location = new Point(164, 222);
            lblTodayTotal.Name = "lblTodayTotal";
            lblTodayTotal.Size = new Size(82, 25);
            lblTodayTotal.TabIndex = 6;
            lblTodayTotal.Text = "00:00:00";
            // 
            // lblCurrentTitle
            // 
            lblCurrentTitle.AutoSize = true;
            lblCurrentTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentTitle.Location = new Point(129, 9);
            lblCurrentTitle.Name = "lblCurrentTitle";
            lblCurrentTitle.Size = new Size(144, 25);
            lblCurrentTitle.TabIndex = 7;
            lblCurrentTitle.Text = "Current Session";
            // 
            // grpDailyResults
            // 
            grpDailyResults.Controls.Add(lblMsfsFlightTime);
            grpDailyResults.Controls.Add(txtMsfsFlightTime);
            grpDailyResults.Controls.Add(lblMsfsTimeFormat);
            grpDailyResults.Controls.Add(lblPassiveIncome);
            grpDailyResults.Controls.Add(txtPassiveIncome);
            grpDailyResults.Controls.Add(lblPassiveIncomeUnits);
            grpDailyResults.Controls.Add(lblInsurancePayout);
            grpDailyResults.Controls.Add(txtInsurancePayout);
            grpDailyResults.Controls.Add(lblInsurancePayoutUnits);
            grpDailyResults.Controls.Add(btnSaveDailyResults);
            grpDailyResults.Controls.Add(lblDailySaveStatus);
            grpDailyResults.Location = new Point(20, 265);
            grpDailyResults.Name = "grpDailyResults";
            grpDailyResults.Size = new Size(382, 185);
            grpDailyResults.TabIndex = 8;
            grpDailyResults.TabStop = false;
            grpDailyResults.Text = "Enter Sim-Reported Results";
            // 
            // lblMsfsFlightTime
            // 
            lblMsfsFlightTime.AutoSize = true;
            lblMsfsFlightTime.Location = new Point(15, 34);
            lblMsfsFlightTime.Name = "lblMsfsFlightTime";
            lblMsfsFlightTime.Size = new Size(124, 20);
            lblMsfsFlightTime.TabIndex = 0;
            lblMsfsFlightTime.Text = "Sim-Reported Flight Time";
            // 
            // txtMsfsFlightTime
            // 
            txtMsfsFlightTime.Location = new Point(205, 30);
            txtMsfsFlightTime.Name = "txtMsfsFlightTime";
            txtMsfsFlightTime.Size = new Size(80, 27);
            txtMsfsFlightTime.TabIndex = 1;
            // 
            // lblMsfsTimeFormat
            // 
            lblMsfsTimeFormat.AutoSize = true;
            lblMsfsTimeFormat.ForeColor = Color.Gainsboro;
            lblMsfsTimeFormat.Location = new Point(292, 34);
            lblMsfsTimeFormat.Name = "lblMsfsTimeFormat";
            lblMsfsTimeFormat.Size = new Size(76, 20);
            lblMsfsTimeFormat.TabIndex = 2;
            lblMsfsTimeFormat.Text = "HH:MM";
            // 
            // lblPassiveIncome
            // 
            lblPassiveIncome.AutoSize = true;
            lblPassiveIncome.Location = new Point(15, 74);
            lblPassiveIncome.Name = "lblPassiveIncome";
            lblPassiveIncome.Size = new Size(110, 20);
            lblPassiveIncome.TabIndex = 3;
            lblPassiveIncome.Text = "Passive Income";
            // 
            // txtPassiveIncome
            // 
            txtPassiveIncome.Location = new Point(165, 70);
            txtPassiveIncome.Name = "txtPassiveIncome";
            txtPassiveIncome.Size = new Size(120, 27);
            txtPassiveIncome.TabIndex = 4;
            // 
            // lblPassiveIncomeUnits
            // 
            lblPassiveIncomeUnits.AutoSize = true;
            lblPassiveIncomeUnits.ForeColor = Color.Gainsboro;
            lblPassiveIncomeUnits.Location = new Point(292, 74);
            lblPassiveIncomeUnits.Name = "lblPassiveIncomeUnits";
            lblPassiveIncomeUnits.Size = new Size(56, 20);
            lblPassiveIncomeUnits.TabIndex = 5;
            lblPassiveIncomeUnits.Text = "Credits";
            // 
            // lblInsurancePayout
            // 
            lblInsurancePayout.AutoSize = true;
            lblInsurancePayout.Location = new Point(15, 114);
            lblInsurancePayout.Name = "lblInsurancePayout";
            lblInsurancePayout.Size = new Size(122, 20);
            lblInsurancePayout.TabIndex = 6;
            lblInsurancePayout.Text = "Insurance Payout";
            // 
            // txtInsurancePayout
            // 
            txtInsurancePayout.Location = new Point(165, 110);
            txtInsurancePayout.Name = "txtInsurancePayout";
            txtInsurancePayout.Size = new Size(120, 27);
            txtInsurancePayout.TabIndex = 7;
            // 
            // lblInsurancePayoutUnits
            // 
            lblInsurancePayoutUnits.AutoSize = true;
            lblInsurancePayoutUnits.ForeColor = Color.Gainsboro;
            lblInsurancePayoutUnits.Location = new Point(292, 114);
            lblInsurancePayoutUnits.Name = "lblInsurancePayoutUnits";
            lblInsurancePayoutUnits.Size = new Size(56, 20);
            lblInsurancePayoutUnits.TabIndex = 8;
            lblInsurancePayoutUnits.Text = "Credits";
            // 
            // btnSaveDailyResults
            // 
            btnSaveDailyResults.Location = new Point(20, 145);
            btnSaveDailyResults.Name = "btnSaveDailyResults";
            btnSaveDailyResults.Size = new Size(180, 30);
            btnSaveDailyResults.TabIndex = 9;
            btnSaveDailyResults.Text = "Add to Today's Results";
            btnSaveDailyResults.UseVisualStyleBackColor = true;
            // 
            // lblDailySaveStatus
            // 
            lblDailySaveStatus.AutoSize = true;
            lblDailySaveStatus.Location = new Point(210, 150);
            lblDailySaveStatus.Name = "lblDailySaveStatus";
            lblDailySaveStatus.Size = new Size(0, 20);
            lblDailySaveStatus.TabIndex = 10;
            // 
            // grpDailySummary
            // 
            grpDailySummary.Controls.Add(lblNetPassiveIncomeTitle);
            grpDailySummary.Controls.Add(lblNetPassiveIncome);
            grpDailySummary.Controls.Add(lblGrossCreditsPerHourTitle);
            grpDailySummary.Controls.Add(lblGrossCreditsPerHour);
            grpDailySummary.Controls.Add(lblNetCreditsPerHourTitle);
            grpDailySummary.Controls.Add(lblNetCreditsPerHour);
            grpDailySummary.Location = new Point(20, 465);
            grpDailySummary.Name = "grpDailySummary";
            grpDailySummary.Size = new Size(382, 135);
            grpDailySummary.TabIndex = 9;
            grpDailySummary.TabStop = false;
            grpDailySummary.Text = "Today's Summary";
            // 
            // lblNetPassiveIncomeTitle
            // 
            lblNetPassiveIncomeTitle.AutoSize = true;
            lblNetPassiveIncomeTitle.Location = new Point(15, 28);
            lblNetPassiveIncomeTitle.Name = "lblNetPassiveIncomeTitle";
            lblNetPassiveIncomeTitle.Size = new Size(142, 20);
            lblNetPassiveIncomeTitle.TabIndex = 0;
            lblNetPassiveIncomeTitle.Text = "Net Passive Income";
            // 
            // lblNetPassiveIncome
            // 
            lblNetPassiveIncome.AutoSize = true;
            lblNetPassiveIncome.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNetPassiveIncome.Location = new Point(205, 28);
            lblNetPassiveIncome.Name = "lblNetPassiveIncome";
            lblNetPassiveIncome.Size = new Size(19, 20);
            lblNetPassiveIncome.TabIndex = 1;
            lblNetPassiveIncome.Text = "--";
            // 
            // lblGrossCreditsPerHourTitle
            // 
            lblGrossCreditsPerHourTitle.AutoSize = true;
            lblGrossCreditsPerHourTitle.Location = new Point(15, 58);
            lblGrossCreditsPerHourTitle.Name = "lblGrossCreditsPerHourTitle";
            lblGrossCreditsPerHourTitle.Size = new Size(146, 20);
            lblGrossCreditsPerHourTitle.TabIndex = 2;
            lblGrossCreditsPerHourTitle.Text = "Gross Credits / Hour";
            // 
            // lblGrossCreditsPerHour
            // 
            lblGrossCreditsPerHour.AutoSize = true;
            lblGrossCreditsPerHour.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGrossCreditsPerHour.Location = new Point(205, 58);
            lblGrossCreditsPerHour.Name = "lblGrossCreditsPerHour";
            lblGrossCreditsPerHour.Size = new Size(19, 20);
            lblGrossCreditsPerHour.TabIndex = 3;
            lblGrossCreditsPerHour.Text = "--";
            // 
            // lblNetCreditsPerHourTitle
            // 
            lblNetCreditsPerHourTitle.AutoSize = true;
            lblNetCreditsPerHourTitle.Location = new Point(15, 88);
            lblNetCreditsPerHourTitle.Name = "lblNetCreditsPerHourTitle";
            lblNetCreditsPerHourTitle.Size = new Size(133, 20);
            lblNetCreditsPerHourTitle.TabIndex = 4;
            lblNetCreditsPerHourTitle.Text = "Net Credits / Hour";
            // 
            // lblNetCreditsPerHour
            // 
            lblNetCreditsPerHour.AutoSize = true;
            lblNetCreditsPerHour.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNetCreditsPerHour.Location = new Point(205, 88);
            lblNetCreditsPerHour.Name = "lblNetCreditsPerHour";
            lblNetCreditsPerHour.Size = new Size(19, 20);
            lblNetCreditsPerHour.TabIndex = 5;
            lblNetCreditsPerHour.Text = "--";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(422, 620);
            Controls.Add(grpDailySummary);
            Controls.Add(grpDailyResults);
            Controls.Add(lblCurrentTitle);
            Controls.Add(lblTodayTotal);
            Controls.Add(lblTodayTitle);
            Controls.Add(btnReset);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(lblStatus);
            Controls.Add(lblTimer);
            MaximizeBox = false;
            MinimumSize = new Size(438, 659);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Flight Companion";
            TopMost = true;
            grpDailyResults.ResumeLayout(false);
            grpDailyResults.PerformLayout();
            grpDailySummary.ResumeLayout(false);
            grpDailySummary.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTimer;
        private Label lblStatus;
        private Button btnStart;
        private Button btnStop;
        private Button btnReset;
        private System.Windows.Forms.Timer displayTimer;
        private Label lblTodayTitle;
        private Label lblTodayTotal;
        private Label lblCurrentTitle;
        private GroupBox grpDailyResults;
        private Label lblMsfsFlightTime;
        private TextBox txtMsfsFlightTime;
        private Label lblMsfsTimeFormat;
        private Label lblPassiveIncome;
        private TextBox txtPassiveIncome;
        private Label lblPassiveIncomeUnits;
        private Label lblInsurancePayout;
        private TextBox txtInsurancePayout;
        private Label lblInsurancePayoutUnits;
        private Button btnSaveDailyResults;
        private Label lblDailySaveStatus;
        private GroupBox grpDailySummary;
        private Label lblNetPassiveIncomeTitle;
        private Label lblNetPassiveIncome;
        private Label lblGrossCreditsPerHourTitle;
        private Label lblGrossCreditsPerHour;
        private Label lblNetCreditsPerHourTitle;
        private Label lblNetCreditsPerHour;
    }
}
