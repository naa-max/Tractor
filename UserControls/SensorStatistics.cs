using OpenTK.Audio.OpenAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TractorControl.UserControls
{
    public partial class SensorStatistics : UserControl
    {
        public class PollStatistics
        {
            string sensorName;
            double _totalReplies;
            double _noReplies;
            double _crcErrors;

            public double TotalReplies { get => _totalReplies; set => _totalReplies = value; }
            public double CRCErrors { get => _crcErrors; set => _crcErrors = value; }
            public double NoReplies { get => _noReplies; set => _noReplies = value; }
            public string SensorName { get => sensorName; set => sensorName = value; }
        }
        public const string strOilPressure = "StellarTech";
        public const string strMovementPressure = "Keller #1";
        public const string strWheelPressure = "Keller #2";
        public const string strYaskawaVT1000 = "Yaskawa";

        DataTable dt;
        Dictionary<string, PollStatistics> statistics;
        public SensorStatistics()
        {
            InitializeComponent();
            Init();
        }
        public void UpdateSensorData(SensorStatistics.PollStatistics sensor)
        {
            try
            {
                statistics[sensor.SensorName] = sensor;
            }
            catch { }
            
        }
        void AlternatingRows()
        {
            this.dataGridView1.DefaultCellStyle.SelectionBackColor = this.dataGridView1.DefaultCellStyle.BackColor;
            this.dataGridView1.DefaultCellStyle.SelectionForeColor = this.dataGridView1.DefaultCellStyle.ForeColor;
            this.dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.LightSkyBlue;
            Color nn = dataGridView1.AlternatingRowsDefaultCellStyle.BackColor;
            this.dataGridView1.AlternatingRowsDefaultCellStyle.SelectionBackColor = nn;
            Color n1 = dataGridView1.AlternatingRowsDefaultCellStyle.SelectionForeColor;
            this.dataGridView1.AlternatingRowsDefaultCellStyle.SelectionForeColor = n1;
        }
        void Init()
        {
            // Option 1: Resize all columns to fill the width of the control
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AlternatingRows();
            statistics = new Dictionary<string, PollStatistics>();
            statistics.Add(strMovementPressure, new PollStatistics());
            statistics.Add(strWheelPressure, new PollStatistics());
            statistics.Add(strYaskawaVT1000, new PollStatistics());

            // Option 2: Resize columns to fit their content (including headers)
            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Option 3: Resize columns based only on the contents of the *displayed* rows (better performance with large data sets)
            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            dt = new DataTable();
            dt.Columns.Add("Sensor name", typeof(string));
            dt.Columns.Add("Total polls", typeof(double));
            dt.Columns.Add("CRC errors", typeof(double));
            dt.Columns.Add("CRC error rate (%)", typeof(double));
            dt.Columns.Add("No replies", typeof(double));
            dataGridView1.RowTemplate.Height = 20;
            dataGridView1.DataSource = dt; // Binds the data to the grid
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.Columns["CRC error rate (%)"].DefaultCellStyle.Format = "F1";
        }
        public void UpdateTable()
        {
            Update(statistics);
        }

        void Update(Dictionary<string, PollStatistics> stats)
        {
            //if (!dataGridView1.IsHandleCreated)
            //{
            //    return;
            //}
            if (dataGridView1.InvokeRequired)
            {
                dataGridView1.BeginInvoke(new Action(() => Update(stats)));
                return;
            }

            Clear();
            //var sortertDict = stats.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);
            //try
            //{
            //    foreach (var key in sortertDict)
            //    {
            //        var value = key.Value;
            //        var name = key.Key;
            //        //double average = value.TotalPolls == 0 ? 0 : (double)value.TotalPolls / value.samples;
            //        dt.Rows.Add(name, value.TotalPolls, 100.0*(value.TotalFaults/value.TotalPolls));
            //    }
            //}
            
            
            try
            {
                foreach (var key in stats)
                {
                    var value = key.Value;
                    var name = key.Key;
                    double crcErrorRate = value.TotalReplies == 0 ? 0 : 100.0 * (double)value.CRCErrors / value.TotalReplies;
                    dt.Rows.Add(name, value.TotalReplies, value.CRCErrors, crcErrorRate, value.NoReplies);
                }
            }
            catch (Exception)
            {
            }
        }
        public void Clear()
        {
            dt.Rows.Clear();
        }
    }
}
