using OpenTK.Audio.OpenAL;
using ScottPlot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TractorControl.UserControls
{
    public partial class BasePlot : UserControl
    {
        private double windowSeconds = 20.0;    // default live window
        private double lastXOADate = double.NaN;
        // private double lastXOADate = DateTime.Now.ToOADate();

        //private Dictionary<int, ScottPlot.Plottables.DataLogger> keyValuePairs = new Dictionary<int, ScottPlot.Plottables.DataLogger>();
        private Dictionary<string, ScottPlot.Plottables.DataLogger> keyValuePairs = new Dictionary<string, ScottPlot.Plottables.DataLogger>();
        
        // NEed to store the labels due to ScottPlot and how to hide the legend text per channel
        private Dictionary<string, string> channelLegendskeyValuePairs = new Dictionary<string, string>();

        public BasePlot()
        {
            InitializeComponent();
            InitPlot();
        }
        public void PlotTitle(string title)
        {
            formsPlot1.Plot.Title(title);
            string xx = formsPlot1.Plot.Axes.Title.Label.Text;

            formsPlot1.Plot.ShowLegend(Alignment.LowerLeft);
        }
        public void ChannelVisible(string channel, bool visible)
        {
            try
            {
                keyValuePairs[channel].IsVisible = visible;

                if (visible)
                {
                    keyValuePairs[channel].LegendText = channelLegendskeyValuePairs[channel];
                }
                else
                {
                    keyValuePairs[channel].LegendText = "";

                }
               
                formsPlot1.Refresh();
            }
            catch(Exception)
            { 

            }

           
        }
        public void PlotYAxis(string label)
        {
            formsPlot1.Plot.YLabel(label);
        }
        //public void AddChannel(int ch, string channelId)
        //{
        //    keyValuePairs.Add(ch, formsPlot1.Plot.Add.DataLogger());
        //    ScottPlot.Plottables.DataLogger xx = keyValuePairs[ch];
        //    xx.LegendText = channelId;
        //    xx.ManageAxisLimits = false;
        //}
        public void AddChannel(string ch, string channelId, string yAxisLabel, ScottPlot.Color col, bool rightAxis=false)
        {
            //var yAxisLoadCell = formsPlot1.Plot.Axes.AddLeftAxis();
            //yAxisLoadCell.LabelText = "Loadcell (kg)";

            keyValuePairs.Add(ch, formsPlot1.Plot.Add.DataLogger());
            //keyValuePairs[ch].Axes.YAxis = yAxisLoadCell;


            ScottPlot.Plottables.DataLogger xx = keyValuePairs[ch];
            xx.Color = col;
            if (rightAxis)
            {
                xx.Axes.YAxis = formsPlot1.Plot.Axes.Right;
                formsPlot1.Plot.Axes.Right.Label.Text = yAxisLabel;
            }
            else
            {
                xx.Axes.YAxis = formsPlot1.Plot.Axes.Left;

                // Set the label for the left Y-axis
                formsPlot1.Plot.Axes.Left.Label.Text = yAxisLabel;
            }

            xx.LegendText = channelId;
            channelLegendskeyValuePairs.Add(ch, xx.LegendText);
            xx.ManageAxisLimits = false;
        }
        public void SaveDataToFile(string logBaseName)
        {
            //string mCrawlerLogsDirectory = @"C:\Rosen\ExpansionCrawlerLogs\WorkshopTest";
            //string logDate = DateTime.Now.ToString("yyyy-MM-dd");
            //string subDir = @"DataLogs\" + logDate;
            //string yyy = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            //String filePath = Path.Combine(mCrawlerLogsDirectory, subDir);
            //try
            //{
            //    // Determine whether the directory exists.
            //    if (Directory.Exists(filePath))
            //    {
            //    }
            //    else
            //    {
            //        // Try to create the directory
            //        DirectoryInfo di = Directory.CreateDirectory(filePath);
            //    }
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine("The process failed: {0}", e.ToString());
            //}
            //finally { }



            //for (int i = 0; i < keyValuePairs.Count; i++)
            //{
            //    var dataPoints = keyValuePairs[i + 1].Data.Coordinates;
            //    string logName = logBaseName + " - Ch" + (i + 1).ToString() + ".csv";
            //    string fileName = filePath + @"/" + logName;
            //    try
            //    {
            //        using (var writer = new System.IO.StreamWriter(fileName))
            //        {
            //            writer.WriteLine("Time," + logBaseName); // CSV Header
            //            foreach (var point in dataPoints)
            //            {
            //                string y = (point.Y).ToString("F3", CultureInfo.InvariantCulture);
            //                DateTime x = DateTime.FromOADate(point.X);

            //                writer.WriteLine($"{x.ToString("HH:mm:ss")},{y}");
            //                //writer.WriteLine($"{x},{y}");
            //            }
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine($"An error occurred: {ex.Message}");
            //    }
            //}
        }
        private void SetLiveWindow(double xRightOADate)
        {
            double xLeft = DateTime.FromOADate(xRightOADate).AddSeconds(-windowSeconds).ToOADate();
            // This is the ONLY place X-limits change:
            formsPlot1.Plot.Axes.SetLimitsX(xLeft, xRightOADate);
        }
        public void SetSpanSeconds(int sec)
        {
            if (sec < Span.Maximum)
            {
                windowSeconds = sec;
                Span.Value = (decimal)windowSeconds;
                DateTime now = DateTime.Now;
                lastXOADate = now.ToOADate();
                UpdatePlot();
            }
        }
        public void StartUpdating()
        {
            // Just for debugging - 
            // timer1.Enabled = true;
        }
        void InitPlot()
        {
            if (formsPlot1 != null)
            {
                var plt = formsPlot1.Plot;
                //plt.Axes.ContinuouslyAutoscale = true; // NAA 05.02
                if (plt != null)
                {
                    plt.Legend.FontSize = 8;
                    plt.Legend.IsVisible = true;
                    plt.Title("Default title");
                    plt.Axes.Title.Label.FontSize = 9;
                    plt.Axes.Title.Label.FontName = "Courier";
                    plt.Axes.Title.Label.ForeColor = ScottPlot.Color.FromColor(System.Drawing.Color.Black);
                    // plt.XLabel("Time");
                    plt.YLabel("Default y-axis label");
                    plt.Axes.Left.Label.FontSize = 8;
                    plt.Axes.Right.Label.FontSize = 8;
                    // plt.Axes.Left.Label.Alignment = ScottPlot.Alignment.UpperLeft;

                    //plt.ShowLegend(ScottPlot.Edge.Right); // Outside plot area
                    // Date/time ticks on bottom axis
                    plt.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.DateTimeAutomatic();

                    var axis = plt.Axes.Bottom;
                    var tickGen = (ScottPlot.TickGenerators.DateTimeAutomatic)axis.TickGenerator;

                    // Define a custom function that formats the DateTime as a time string (e.g., "HH:mm:ss")
                    tickGen.LabelFormatter = (DateTime date) => date.ToString("HH:mm:ss");

                    // Fixed Y range (adjust to your signal)
                    plt.Axes.SetLimitsY(0, 60);

                    // If the user pans/zooms, pause Live follow (so we don't move their view)
                    formsPlot1.MouseWheel += delegate { checkUpdate.Checked = false; };
                    formsPlot1.MouseDown += delegate { checkUpdate.Checked = false; };
                }
                else
                {

                }
            }
        }
        public void AddXY(string channel, double value)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => AddXY(channel, value)));
                return;
            }
            DateTime now = DateTime.Now;
            lastXOADate = now.ToOADate();
            if (keyValuePairs.ContainsKey(channel))
            {
                // Add point with true time on X
                keyValuePairs[channel].Add(lastXOADate, value);
              UpdatePlot();
            }
        }
#if DEBUG
        double RandomData()
        {
            // Simulate a current signal (mA)
            Random rng = new Random();
            double noise = (rng.NextDouble() - 0.5) * 50.0;
            double ripple = 50.0 * Math.Sin(Environment.TickCount / 300.0);
            double value = noise + ripple;
            return value;
        }
#endif
        public void UpdatePlot()
        {

            // Keep X range fixed unless *you* change it:
            // If Live follow is on, we maintain a sliding window.
            if (checkUpdate.Checked)
                SetLiveWindow(lastXOADate);

            //  formsPlot.Plot.Axes.AutoScaleY();

            if (checkUpdate.Checked)
            {
                formsPlot1.Refresh();
                formsPlot1.Plot.Axes.AutoScaleY();
                //formsPlot1.Plot.Axes.ContinuouslyAutoscale = true;// NAA 05.02

            }


        }
        private void WindowSize_ValueChanged(object sender, EventArgs e)
        {

            windowSeconds = (double)Span.Value;
            if (!double.IsNaN(lastXOADate))
                SetLiveWindow(lastXOADate);
            //   if (checkUpdate.Checked)
            formsPlot1.Refresh();

        }
        private void timer1_Tick(object sender, EventArgs e)
        {

        }
    }
}
