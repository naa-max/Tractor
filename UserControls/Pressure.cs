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
    public partial class Pressure : UserControl
    {
        private readonly Label headerLabel;
        private readonly TableLayoutPanel outerTable;
        private readonly TableLayoutPanel innerTable;

        public Pressure()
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
            outerTable.Margin = new Padding(3);
            outerTable.Padding = new Padding(0);
            outerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            outerTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F)); // header height
            outerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Header
            headerLabel.Dock = DockStyle.Fill;
            headerLabel.Text = "NAA (bar)";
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
            var oilPressure = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Text = "Oil", Padding = new Padding(0, 0, 0, 0) };
            oilPressure.Font = xx;
            var wheelPressure =  new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Text = "Wheel", Padding = new Padding(0, 0, 0, 0) };
            wheelPressure.Font = xx;
            var movementPressure =  new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Text = "Movement", Padding = new Padding(0, 0, 0, 0) };
            movementPressure.Font = xx;


            rowCount = 0;
            // Name column
            innerTable.Controls.Add(oilPressure, 0, rowCount++);
            innerTable.Controls.Add(wheelPressure, 0, rowCount++);
            innerTable.Controls.Add(movementPressure, 0, rowCount++);

            xx = new Font(Font.FontFamily, 12.0f, FontStyle.Regular);
            rowCount = 0;
            var oilP = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Text = "123", Padding = new Padding(0, 0, 0, 0) };
            oilP.Font = xx;
            var wheelP = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Text = "111", Padding = new Padding(0, 0, 0, 0) };
            wheelP.Font = xx;
            var movementP = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Text = "3", Padding = new Padding(0, 0, 0, 0) };
            movementP.Font = xx;
            // Value column
            rowCount = 0;
            innerTable.Controls.Add(oilP, 1, rowCount++);
            innerTable.Controls.Add(wheelP, 1, rowCount++);
            innerTable.Controls.Add(movementP, 1, rowCount++);

            SetOilPressure("123.1");
            SetWheelPressure("45.2");
            SetMovementPressure("45.2");

            outerTable.Controls.Add(headerLabel, 0, 0);
            outerTable.Controls.Add(innerTable, 0, 1);
            Controls.Add(outerTable);
            ResumeLayout(false);

            //innerTable.CellPaint += MyTableLayoutPanel_CellPaint;
        }

        private void MyTableLayoutPanel_CellPaint(object sender, TableLayoutCellPaintEventArgs e)
        {
            // Skip painting if it's the header row (Row 0), if applicable
            //if (e.Row == 0) return;

            // Check if the row number is odd
            if (e.Row % 2 != 1)
            {
                // Use a solid brush to paint the background of the cell
                // Tip: Color.FromArgb lets you pick a soft, custom color so it's not blinding
                //using (var brush = new SolidBrush(Color.FromArgb(240, 240, 240)))
                using (var brush = new SolidBrush(Color.CornflowerBlue))

                {
                    e.Graphics.FillRectangle(brush, e.CellBounds);
                }
            }
            // Optional: You can add an 'else' here to force a specific color for even rows
        }
        public void SetOilPressure(string val)
        {
            if (!innerTable.IsHandleCreated)
            {
                return;
            }
            if (innerTable.InvokeRequired)
            {
                innerTable.BeginInvoke(new Action(() => SetOilPressure(val)));
                return;
            }
            SetCellText(0, 1, val);
        }
        public void SetWheelPressure(string val)
        {
            if (!innerTable.IsHandleCreated)
            {
                return;
            }
            if (innerTable.InvokeRequired)
            {
                innerTable.BeginInvoke(new Action(() => SetWheelPressure(val)));
                return;
            }
            SetCellText(1, 1, val);
        }
        public void SetMovementPressure(string val)
        {
            if (!innerTable.IsHandleCreated)
            {
                return;
            }
            if (innerTable.InvokeRequired)
            {
                innerTable.BeginInvoke(new Action(() => SetMovementPressure(val)));
                return;
            }
            SetCellText(2, 1, val);
        }
       
        public string HeaderText
        {
            get => headerLabel.Text;
            set => headerLabel.Text = value;
        }

        public void SetCellText(int row, int col, string text)
        {
            if (row < 0 || row > 4 || col < 0 || col > 1)
            {
                return;
            }

            var control = innerTable.GetControlFromPosition(col, row) as Label;
            if (control != null)
            {
                control.Text = text;
            }
        }
    }
}