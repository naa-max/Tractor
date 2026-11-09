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
    public partial class LoadCell : UserControl
    {
        private readonly Label headerLabel;
        private readonly TableLayoutPanel outerTable;
        private readonly TableLayoutPanel innerTable;
        public LoadCell()
        {
            InitializeComponent();
            outerTable = new TableLayoutPanel();
            outerTable.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            headerLabel = new Label();
            innerTable = new TableLayoutPanel();
            innerTable.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;

            SuspendLayout();

            // Outer table: header + body
            outerTable.ColumnCount = 1;
            outerTable.RowCount = 2;
            outerTable.Dock = DockStyle.Fill;
            outerTable.Margin = new Padding(0);
            outerTable.Padding = new Padding(0);
            outerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            outerTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F)); // header height
            outerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Header
            headerLabel.Dock = DockStyle.Fill;
            headerLabel.Text = "Load cell";
            headerLabel.TextAlign = ContentAlignment.MiddleCenter;
            headerLabel.Font = new Font(Font.FontFamily, 12.0f, FontStyle.Bold);
            headerLabel.Margin = new Padding(0);
            headerLabel.BackColor = Color.SteelBlue;
            headerLabel.ForeColor = Color.White;

            // Inner table: 2 columns x 5 rows
            innerTable.ColumnCount = 2;
            innerTable.RowCount = 3;
            innerTable.Dock = DockStyle.Fill;
            innerTable.Margin = new Padding(0);
            innerTable.Padding = new Padding(0);
            innerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            innerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            for (int row = 0; row < 3; row++)
            {
                innerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            }

            Font xx = new Font(Font.FontFamily, 12.0f, FontStyle.Regular);
            int rowCount = 0;
            var loadCell1 = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Text = "Cell #1", Padding = new Padding(0, 0, 0, 0) };
            loadCell1.Font = xx;
            var loadCell2 = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Text = "Cell #2", Padding = new Padding(0, 0, 0, 0) };
            loadCell2.Font = xx;
            var dummy = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Text = "", Padding = new Padding(0, 0, 0, 0) };
            loadCell2.Font = xx;

            rowCount = 0;
            // Name column
            innerTable.Controls.Add(loadCell1, 0, rowCount++);
            innerTable.Controls.Add(loadCell2, 0, rowCount++);
            innerTable.Controls.Add(dummy, 0, rowCount++);

            xx = new Font(Font.FontFamily, 12.0f, FontStyle.Regular);
            rowCount = 0;
            var lc1 = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Text = "120", Padding = new Padding(0, 0, 0, 0) };
            lc1.Font = xx;
            var lc2 = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Text = "333", Padding = new Padding(0, 0, 0, 0) };
            lc2.Font = xx;
            
            
            // Value column
            rowCount = 0;
            innerTable.Controls.Add(lc1, 1, rowCount++);
            innerTable.Controls.Add(lc2, 1, rowCount++);

            SetLoadCell_1("999.1", true);
            SetLoadCell_2("5.2", false);

            outerTable.Controls.Add(headerLabel, 0, 0);
            outerTable.Controls.Add(innerTable, 0, 1);
            Controls.Add(outerTable);
            ResumeLayout(false);
        }
        public void SetLoadCell_1(string val, bool aboveLimit)
        {
            if (!innerTable.IsHandleCreated)
            {
                return;
            }
            if (innerTable.InvokeRequired)
            {
                innerTable.BeginInvoke(new Action(() => SetLoadCell_1(val, aboveLimit)));
                return;
            }
            SetCellText(0, 1, val);
            if (aboveLimit)
            {
                SetCellBackground(0, 1, Color.Red);
            }
            else
            {
                SetCellBackground(0, 1, Color.Transparent);
            }

        }
        public void SetLoadCell_2(string val, bool aboveLimit)
        {
            if (!innerTable.IsHandleCreated)
            {
                return;
            }
            if (innerTable.InvokeRequired)
            {
                innerTable.BeginInvoke(new Action(() => SetLoadCell_2(val, aboveLimit)));
                return;
            }
            SetCellText(1, 1, val);
            if (aboveLimit)
            {
                SetCellBackground(1, 1, Color.Red);
            }
            else
            {
                SetCellBackground(1, 1, Color.Transparent);
            }
        }
        public void SetCellText(int row, int col, string text)
        {
            if (row < 0 || row > 2 || col < 0 || col > 1)
            {
                return;
            }
            var control = innerTable.GetControlFromPosition(col, row) as Label;
            if (control != null)
            {
                control.Text = text;
            }
        }
        public void SetCellBackground(int row, int col, Color color)
        {
            if (row < 0 || row > 2 || col < 0 || col > 1)
            {
                return;
            }

            var control = innerTable.GetControlFromPosition(col, row) as Label;
            if (control != null)
            {
                control.BackColor = color;
            }
        }
    }

}
