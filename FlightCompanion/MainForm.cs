using System.Diagnostics;
using System.Text.Json;

namespace FlightCompanion
{
    public partial class MainForm : Form
    {
        private readonly Stopwatch flightStopwatch = new();
        private TimeSpan recoveredFlightElapsed = TimeSpan.Zero;

        private TimeSpan todayTotal = TimeSpan.Zero;
        private DateTime savedDate = DateTime.Today;
        private DateTime? activeSessionStartUtc;

        private List<DailyResult> dailyResults = [];

        private readonly string dataFolder;
        private readonly string dataFile;

        public MainForm()
        {
            InitializeComponent();

            dataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "FlightCompanion");

            dataFile = Path.Combine(dataFolder, "flight-data.json");

            btnStop.Click += btnStop_Click;
            btnReset.Click += btnReset_Click;
            btnSaveDailyResults.Click += btnSaveDailyResults_Click;
            displayTimer.Tick += displayTimer_Tick;

            LoadFlightData();

            UpdateTimerDisplay();
            UpdateTodayTotalDisplay();
            LoadTodayDailyResult();
            UpdateDailyResultsDisplay();

            bool sessionActive = flightStopwatch.IsRunning;
            lblStatus.Text = sessionActive ? "Engine Running" : "Ready";
            btnStart.Enabled = !sessionActive;
            btnStop.Enabled = sessionActive;
            btnReset.Enabled = !sessionActive;
        }

        private void btnStart_Click(object? sender, EventArgs e)
        {
            CheckForNewDay();

            if (flightStopwatch.IsRunning)
            {
                return;
            }

            activeSessionStartUtc = DateTime.UtcNow;
            recoveredFlightElapsed = TimeSpan.Zero;
            flightStopwatch.Start();
            displayTimer.Start();
            SaveFlightData();

            lblStatus.Text = "Engine Running";

            btnStart.Enabled = false;
            btnStop.Enabled = true;
            btnReset.Enabled = false;
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            if (!flightStopwatch.IsRunning)
            {
                return;
            }

            flightStopwatch.Stop();
            displayTimer.Stop();

            DateTime sessionStartLocal = (activeSessionStartUtc ?? DateTime.UtcNow).ToLocalTime();
            TimeSpan elapsed = GetCurrentFlightElapsed();

            CheckForNewDay();

            todayTotal += GetTodayPortion(sessionStartLocal, elapsed);
            activeSessionStartUtc = null;
            recoveredFlightElapsed = TimeSpan.Zero;

            SaveFlightData();
            UpdateTodayTotalDisplay();

            flightStopwatch.Reset();
            UpdateTimerDisplay();

            lblStatus.Text = "Engine Stopped";

            btnStart.Enabled = true;
            btnStop.Enabled = false;
            btnReset.Enabled = true;
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            flightStopwatch.Reset();
            displayTimer.Stop();
            activeSessionStartUtc = null;
            recoveredFlightElapsed = TimeSpan.Zero;

            SaveFlightData();

            UpdateTimerDisplay();

            lblStatus.Text = "Ready";

            btnStart.Enabled = true;
            btnStop.Enabled = false;
            btnReset.Enabled = true;
        }

        private void displayTimer_Tick(object? sender, EventArgs e)
        {
            UpdateTimerDisplay();
        }

        private void UpdateTimerDisplay()
        {
            lblTimer.Text = FormatTime(GetCurrentFlightElapsed());
        }

        private TimeSpan GetCurrentFlightElapsed()
        {
            return recoveredFlightElapsed + flightStopwatch.Elapsed;
        }

        private static TimeSpan GetTodayPortion(DateTime sessionStartLocal, TimeSpan elapsed)
        {
            DateTime sessionEndLocal = sessionStartLocal + elapsed;

            if (sessionStartLocal.Date == sessionEndLocal.Date)
            {
                return elapsed;
            }

            // Session crossed one or more midnights; only credit today with the portion that fell on today.
            DateTime effectiveStart = sessionStartLocal.Date < DateTime.Today ? DateTime.Today : sessionStartLocal;
            TimeSpan todayPortion = sessionEndLocal - effectiveStart;

            return todayPortion > TimeSpan.Zero ? todayPortion : TimeSpan.Zero;
        }

        private void UpdateTodayTotalDisplay()
        {
            lblTodayTotal.Text = FormatTime(todayTotal);
            UpdateDailyResultsDisplay();
        }

        private void btnSaveDailyResults_Click(object? sender, EventArgs e)
        {
            if (!TryParseFlightTime(txtMsfsFlightTime.Text, out TimeSpan msfsFlightTime))
            {
                ShowDailyResultsValidationError("Enter MSFS Flight Time as HH:MM or HH:MM:SS.");
                return;
            }

            if (!TryParseCredits(txtPassiveIncome.Text, out decimal passiveIncome))
            {
                ShowDailyResultsValidationError("Enter Passive Income as a valid non-negative number.");
                return;
            }

            if (!TryParseCredits(txtInsurancePayout.Text, out decimal insurancePayout))
            {
                ShowDailyResultsValidationError("Enter Insurance Payout as a valid non-negative number.");
                return;
            }

            DailyResult? result = dailyResults.FirstOrDefault(item => item.Date.Date == DateTime.Today);

            if (result == null)
            {
                result = new DailyResult { Date = DateTime.Today };
                dailyResults.Add(result);
            }

            result.MsfsFlightTimeSeconds += msfsFlightTime.TotalSeconds;
            result.PassiveIncome += passiveIncome;
            result.InsurancePayout += insurancePayout;
            UpdateDailyResultCalculations(result);

            SaveFlightData();
            UpdateDailyResultsDisplay();
            ClearDailyResultInputs();
            lblDailySaveStatus.Text = $"Added to {DateTime.Today:d}";
        }

        private static bool TryParseFlightTime(string value, out TimeSpan flightTime)
        {
            string[] formats = [@"h\:mm", @"hh\:mm", @"h\:mm\:ss", @"hh\:mm\:ss"];
            return TimeSpan.TryParseExact(value.Trim(), formats, null, out flightTime) && flightTime >= TimeSpan.Zero;
        }

        private static bool TryParseCredits(string value, out decimal credits)
        {
            return decimal.TryParse(
                value.Trim(),
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.CurrentCulture,
                out credits) && credits >= 0;
        }

        private static string FormatCredits(decimal credits)
        {
            return $"{credits:N0} Cr";
        }

        private void ShowDailyResultsValidationError(string message)
        {
            MessageBox.Show(message, "Daily Results", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void LoadTodayDailyResult()
        {
            ClearDailyResultInputs();
        }

        private void ClearDailyResultInputs()
        {
            txtMsfsFlightTime.Text = "00:00";
            txtPassiveIncome.Text = "0";
            txtInsurancePayout.Text = "0";
        }

        private void UpdateDailyResultsDisplay()
        {
            DailyResult? result = dailyResults.FirstOrDefault(item => item.Date.Date == DateTime.Today);

            if (result == null)
            {
                lblNetPassiveIncome.Text = "--";
                lblGrossCreditsPerHour.Text = "--";
                lblNetCreditsPerHour.Text = "--";
                return;
            }

            lblNetPassiveIncome.Text = FormatCredits(result.NetPassiveIncome);
            lblGrossCreditsPerHour.Text = result.MsfsFlightTimeSeconds > 0
                ? $"{FormatCredits(result.GrossCreditsPerHour)}/hr"
                : "--";
            lblNetCreditsPerHour.Text = result.MsfsFlightTimeSeconds > 0
                ? $"{FormatCredits(result.NetCreditsPerHour)}/hr"
                : "--";
        }

        private void UpdateDailyResultCalculations(DailyResult result)
        {
            result.FlightCompanionTimeSeconds = todayTotal.TotalSeconds;
            result.NetPassiveIncome = result.PassiveIncome - result.InsurancePayout;

            if (result.MsfsFlightTimeSeconds <= 0)
            {
                result.GrossCreditsPerHour = 0;
                result.NetCreditsPerHour = 0;
                return;
            }

            decimal msfsHours = (decimal)TimeSpan.FromSeconds(result.MsfsFlightTimeSeconds).TotalHours;
            result.GrossCreditsPerHour = result.PassiveIncome / msfsHours;
            result.NetCreditsPerHour = result.NetPassiveIncome / msfsHours;
        }

        private static string FormatTime(TimeSpan time)
        {
            return $"{(int)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}";
        }

        private void CheckForNewDay()
        {
            if (savedDate.Date == DateTime.Today)
            {
                return;
            }

            savedDate = DateTime.Today;
            todayTotal = TimeSpan.Zero;

            SaveFlightData();
            LoadTodayDailyResult();
            lblDailySaveStatus.Text = string.Empty;
            UpdateTodayTotalDisplay();
        }

        private void SaveFlightData()
        {
            try
            {
                Directory.CreateDirectory(dataFolder);

                DailyResult? todayResult = dailyResults.FirstOrDefault(
                    item => item.Date.Date == DateTime.Today);
                if (todayResult != null)
                {
                    UpdateDailyResultCalculations(todayResult);
                }

                FlightData data = new()
                {
                    Date = savedDate,
                    TodayTotalSeconds = todayTotal.TotalSeconds,
                    ActiveSessionStartUtc = activeSessionStartUtc,
                    DailyResults = dailyResults
                };

                JsonSerializerOptions options = new()
                {
                    WriteIndented = true
                };

                string json = JsonSerializer.Serialize(data, options);

                File.WriteAllText(dataFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Flight data could not be saved.\n\n{ex.Message}",
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadFlightData()
        {
            try
            {
                if (!File.Exists(dataFile))
                {
                    savedDate = DateTime.Today;
                    todayTotal = TimeSpan.Zero;
                    return;
                }

                string json = File.ReadAllText(dataFile);

                FlightData? data = JsonSerializer.Deserialize<FlightData>(json);

                if (data == null)
                {
                    savedDate = DateTime.Today;
                    todayTotal = TimeSpan.Zero;
                    return;
                }

                if (data.Date.Date == DateTime.Today)
                {
                    savedDate = data.Date.Date;
                    todayTotal = TimeSpan.FromSeconds(data.TodayTotalSeconds);
                }
                else
                {
                    savedDate = DateTime.Today;
                    todayTotal = TimeSpan.Zero;
                }

                dailyResults = data.DailyResults ?? [];

                activeSessionStartUtc = data.ActiveSessionStartUtc;

                if (activeSessionStartUtc.HasValue)
                {
                    DialogResult result = MessageBox.Show(
                        "An unfinished flight session was found. Resume it?\n\nChoose No to discard it.",
                        "Resume Flight",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        TimeSpan elapsed = DateTime.UtcNow - activeSessionStartUtc.Value.ToUniversalTime();
                        recoveredFlightElapsed = elapsed > TimeSpan.Zero ? elapsed : TimeSpan.Zero;
                        flightStopwatch.Start();
                        displayTimer.Start();
                    }
                    else
                    {
                        activeSessionStartUtc = null;
                        recoveredFlightElapsed = TimeSpan.Zero;
                        SaveFlightData();
                    }
                }
                else if (data.Date.Date != DateTime.Today)
                {
                    SaveFlightData();
                }
            }
            catch (Exception ex)
            {
                savedDate = DateTime.Today;
                todayTotal = TimeSpan.Zero;

                MessageBox.Show(
                    $"Flight data could not be loaded.\n\n{ex.Message}",
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }

    public class FlightData
    {
        public DateTime Date { get; set; }

        public double TodayTotalSeconds { get; set; }

        public DateTime? ActiveSessionStartUtc { get; set; }

        public List<DailyResult> DailyResults { get; set; } = [];
    }

    public class DailyResult
    {
        public DateTime Date { get; set; }

        public double MsfsFlightTimeSeconds { get; set; }

        public double FlightCompanionTimeSeconds { get; set; }

        public decimal PassiveIncome { get; set; }

        public decimal InsurancePayout { get; set; }

        public decimal NetPassiveIncome { get; set; }

        public decimal GrossCreditsPerHour { get; set; }

        public decimal NetCreditsPerHour { get; set; }
    }
}
