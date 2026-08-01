using System.Diagnostics;
using System.Text.Json;

namespace FlightCompanion
{
    public partial class MainForm : Form
    {
        private readonly Stopwatch flightStopwatch = new();

        private TimeSpan todayTotal = TimeSpan.Zero;
        private DateTime savedDate = DateTime.Today;

        private readonly string dataFolder;
        private readonly string dataFile;

        public MainForm()
        {
            InitializeComponent();

            dataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "FlightCompanion");

            dataFile = Path.Combine(dataFolder, "flight-data.json");

            LoadFlightData();

            lblTimer.Text = "00:00:00";
            lblStatus.Text = "Ready";

            UpdateTodayTotalDisplay();

            btnStop.Enabled = false;

            btnStart.Click += btnStart_Click;
            btnStop.Click += btnStop_Click;
            btnReset.Click += btnReset_Click;
            displayTimer.Tick += displayTimer_Tick;
        }

        private void btnStart_Click(object? sender, EventArgs e)
        {
            CheckForNewDay();

            if (flightStopwatch.IsRunning)
            {
                return;
            }

            flightStopwatch.Start();
            displayTimer.Start();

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

            CheckForNewDay();

            todayTotal += flightStopwatch.Elapsed;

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
            lblTimer.Text = FormatTime(flightStopwatch.Elapsed);
        }

        private void UpdateTodayTotalDisplay()
        {
            lblTodayTotal.Text = FormatTime(todayTotal);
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
            UpdateTodayTotalDisplay();
        }

        private void SaveFlightData()
        {
            try
            {
                Directory.CreateDirectory(dataFolder);

                FlightData data = new()
                {
                    Date = savedDate,
                    TodayTotalSeconds = todayTotal.TotalSeconds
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
    }
}