using ScottPlot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TractorControl.UserControls
{
    public partial class SimplePlot : UserControl
    {
        private double windowSeconds = 20.0;    // default live window
        private double lastXOADate = double.NaN;
        // private double lastXOADate = DateTime.Now.ToOADate();
        //private Dictionary<int, ScottPlot.Plottables.DataLogger> keyValuePairs = new Dictionary<int, ScottPlot.Plottables.DataLogger>();
        private Dictionary<string, ScottPlot.Plottables.DataLogger> keyValuePairs = new Dictionary<string, ScottPlot.Plottables.DataLogger>();
        // Need to store the labels due to ScottPlot and how to hide the legend text per channel
        private Dictionary<string, string> channelLegendskeyValuePairs = new Dictionary<string, string>();
        public SimplePlot()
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
            catch (Exception)
            {

            }


        }
        public void PlotYAxis(string label)
        {
            formsPlot1.Plot.YLabel(label);
        }
        public void AddChannel(string ch, string channelId)
        {
            //var yAxisLoadCell = formsPlot1.Plot.Axes.AddLeftAxis();
            //yAxisLoadCell.LabelText = "Loadcell (kg)";

            keyValuePairs.Add(ch, formsPlot1.Plot.Add.DataLogger());
            //keyValuePairs[ch].Axes.YAxis = yAxisLoadCell;


            ScottPlot.Plottables.DataLogger xx = keyValuePairs[ch];
            //xx.LegendText = channelId;
            xx.LegendText = null;
            channelLegendskeyValuePairs.Add(ch, xx.LegendText);
            xx.ManageAxisLimits = false;

        }
        public void EnableChannel(bool enable, string ch)
        {
            //     formsPlot1.Plot.Axes.ReplaceNullAxesWithDefaults();
            try
            {
                if (keyValuePairs[ch] != null)
                {
                    ScottPlot.Plottables.DataLogger xx = keyValuePairs[ch];
                    xx.IsVisible = enable;
                    xx.LegendText = null; // NAA 28.10
                    //xx.Axes.YAxis.IsVisible = enable;
                    formsPlot1.Refresh();
                }
            }
            catch { }
        }
        private void SetupChartBackground()
        {
            // Ensure the inner plot wrapper matches this UserControl's container base
            formsPlot1.BackColor = this.BackColor;

            // Handle layout lifecycle: update color immediately or defer if parent isn't ready
            if (this.Parent != null)
            {
                MatchPlotToParentColor();
            }
            else
            {
                // Hook into the layout cycle to catch the container when it mounts
                this.ParentChanged += (s, e) => MatchPlotToParentColor();
            }
        }

        private void MatchPlotToParentColor()
        {
            // 1. Walk up the visual layout chain to discover the real layout background color
            System.Drawing.Color containerColor = GetRealContainerColor();

            // 2. Convert to ScottPlot color framework structure
            ScottPlot.Color scottColor = ScottPlot.Color.FromColor(containerColor);

            // 3. Override all nested container nodes and structural layers explicitly
            this.BackColor = containerColor;
            formsPlot1.BackColor = containerColor;

            formsPlot1.Plot.FigureBackground.Color = scottColor;
            formsPlot1.Plot.DataBackground.Color = scottColor;

            // 4. Force immediate graphic surface invalidation and canvas repaint
            formsPlot1.Refresh();
        }
        private System.Drawing.Color GetRealContainerColor()
        {
            Control parent = this.Parent;

            // Bubble up looking for a control that specifies an explicit background color
            while (parent != null)
            {
                // If the parent is a TabPage or standard Panel with an explicit theme color override, take it
                if (parent.BackColor != System.Drawing.Color.Empty && parent.BackColor != System.Drawing.Color.Transparent)
                {
                    return parent.BackColor;
                }
                parent = parent.Parent;
            }

            // Ultimate fallback option: query the top-most main Window container canvas background
            Form mainForm = this.FindForm();
            if (mainForm != null)
            {
                return mainForm.BackColor;
            }

            // Default OS System Window Control fallback property if no parent is drawn yet
            return System.Drawing.SystemColors.Control;
        }


        void InitPlot()
        {
            if (formsPlot1 != null)
            {
                var plt = formsPlot1.Plot;
          //      SetupChartBackground();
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

                    // Hide X-axis elements completely
                    plt.Axes.Bottom.TickLabelStyle.IsVisible = false;
                    plt.Axes.Bottom.MajorTickStyle.Length = 0;
                    plt.Axes.Bottom.MinorTickStyle.Length = 0;
                    plt.Axes.Bottom.FrameLineStyle.Width = 0;


                    // Extract the color from your Windows Form control background
                    System.Drawing.Color formColor = System.Drawing.SystemColors.Control;
                    ScottPlot.Color scottColor = ScottPlot.Color.FromSDColor(formColor);

                    // Assign the exact color values to the plot surfaces
                    //formsPlot1.Plot.FigureBackground.Color = scottColor;
                    //formsPlot1.Plot.DataBackground.Color = scottColor;

                    // 1. Force the physical WinForms Control container to be fully transparent
                    formsPlot1.BackColor = System.Drawing.Color.Transparent;

                    // 2. Force ScottPlot's inner rendering engine to be fully transparent
                    formsPlot1.Plot.FigureBackground.Color = ScottPlot.Colors.Transparent;
                    formsPlot1.Plot.DataBackground.Color = ScottPlot.Colors.Transparent;
                    formsPlot1.Plot.HideLegend();

                    // 3. Force a complete re-layout and render paint
                    formsPlot1.Refresh();

                    // If the user pans/zooms, pause Live follow (so we don't move their view)
                    //formsPlot1.MouseWheel += delegate { checkUpdate.Checked = false; };
                    //formsPlot1.MouseDown += delegate { checkUpdate.Checked = false; };
                }
                else
                {

                }
            }
        }
        public void AddXY(string channel, double value)
        {
            DateTime now = DateTime.Now;
            lastXOADate = now.ToOADate();
            if (keyValuePairs.ContainsKey(channel))
            {
                // Add point with true time on X
                keyValuePairs[channel].Add(lastXOADate, value);
                UpdatePlot();
            }
        }
        public void UpdatePlot()
        {

            // Keep X range fixed unless *you* change it:
            // If Live follow is on, we maintain a sliding window.
            //if (checkUpdate.Checked)
            //    SetLiveWindow(lastXOADate);

            ////  formsPlot.Plot.Axes.AutoScaleY();

            //if (checkUpdate.Checked)
            {
                formsPlot1.Refresh();
                formsPlot1.Plot.Axes.AutoScaleY();
                //formsPlot1.Plot.Axes.ContinuouslyAutoscale = true;// NAA 05.02

            }


        }
    }
}
