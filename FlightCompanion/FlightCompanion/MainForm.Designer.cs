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
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(422, 293);
            Controls.Add(lblCurrentTitle);
            Controls.Add(lblTodayTotal);
            Controls.Add(lblTodayTitle);
            Controls.Add(btnReset);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(lblStatus);
            Controls.Add(lblTimer);
            MaximizeBox = false;
            MinimumSize = new Size(420, 250);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Flight Companion";
            TopMost = true;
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
    }
}
