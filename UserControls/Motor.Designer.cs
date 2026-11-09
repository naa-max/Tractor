namespace TractorControl.UserControls
{
    partial class Motor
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.progressBarFrequency = new DevComponents.DotNetBar.Controls.ProgressBarX();
            this.progressBarValve = new DevComponents.DotNetBar.Controls.ProgressBarX();
            this.buttonClearFaults = new System.Windows.Forms.Button();
            this.buttonMotorOn = new System.Windows.Forms.Button();
            this.buttonValveOpen = new System.Windows.Forms.Button();
            this.buttonFrequency = new System.Windows.Forms.Button();
            this.buttonMotorOff = new System.Windows.Forms.Button();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.progressBarFrequency, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.progressBarValve, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.buttonClearFaults, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.buttonMotorOn, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.buttonValveOpen, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.buttonFrequency, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.buttonMotorOff, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.numericUpDown1, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.numericUpDown2, 2, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(387, 347);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // progressBarFrequency
            // 
            // 
            // 
            // 
            this.progressBarFrequency.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.progressBarFrequency.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressBarFrequency.Enabled = false;
            this.progressBarFrequency.Location = new System.Drawing.Point(131, 233);
            this.progressBarFrequency.Name = "progressBarFrequency";
            this.progressBarFrequency.Size = new System.Drawing.Size(123, 111);
            this.progressBarFrequency.TabIndex = 27;
            this.progressBarFrequency.TabStop = false;
            this.progressBarFrequency.Text = "23%";
            this.progressBarFrequency.TextVisible = true;
            this.progressBarFrequency.Value = 23;
            // 
            // progressBarValve
            // 
            // 
            // 
            // 
            this.progressBarValve.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.progressBarValve.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressBarValve.Enabled = false;
            this.progressBarValve.Location = new System.Drawing.Point(131, 118);
            this.progressBarValve.Name = "progressBarValve";
            this.progressBarValve.Size = new System.Drawing.Size(123, 109);
            this.progressBarValve.TabIndex = 26;
            this.progressBarValve.TabStop = false;
            this.progressBarValve.Text = "23%";
            this.progressBarValve.TextVisible = true;
            this.progressBarValve.Value = 23;
            // 
            // buttonClearFaults
            // 
            this.buttonClearFaults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonClearFaults.Location = new System.Drawing.Point(257, 0);
            this.buttonClearFaults.Margin = new System.Windows.Forms.Padding(0);
            this.buttonClearFaults.Name = "buttonClearFaults";
            this.buttonClearFaults.Size = new System.Drawing.Size(130, 115);
            this.buttonClearFaults.TabIndex = 25;
            this.buttonClearFaults.TabStop = false;
            this.buttonClearFaults.Text = "Clear faults";
            this.buttonClearFaults.UseVisualStyleBackColor = true;
            this.buttonClearFaults.Click += new System.EventHandler(this.clearFaults_Click);
            // 
            // buttonMotorOn
            // 
            this.buttonMotorOn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonMotorOn.Location = new System.Drawing.Point(0, 0);
            this.buttonMotorOn.Margin = new System.Windows.Forms.Padding(0);
            this.buttonMotorOn.Name = "buttonMotorOn";
            this.buttonMotorOn.Size = new System.Drawing.Size(128, 115);
            this.buttonMotorOn.TabIndex = 0;
            this.buttonMotorOn.TabStop = false;
            this.buttonMotorOn.Text = "Motor on";
            this.buttonMotorOn.UseVisualStyleBackColor = true;
            this.buttonMotorOn.Click += new System.EventHandler(this.buttonMotorOn_Click);
            // 
            // buttonValveOpen
            // 
            this.buttonValveOpen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonValveOpen.Location = new System.Drawing.Point(0, 115);
            this.buttonValveOpen.Margin = new System.Windows.Forms.Padding(0);
            this.buttonValveOpen.Name = "buttonValveOpen";
            this.buttonValveOpen.Size = new System.Drawing.Size(128, 115);
            this.buttonValveOpen.TabIndex = 1;
            this.buttonValveOpen.TabStop = false;
            this.buttonValveOpen.Text = "Valve open";
            this.buttonValveOpen.UseVisualStyleBackColor = true;
            this.buttonValveOpen.Click += new System.EventHandler(this.buttonValveOpen_Click);
            // 
            // buttonFrequency
            // 
            this.buttonFrequency.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonFrequency.Location = new System.Drawing.Point(0, 230);
            this.buttonFrequency.Margin = new System.Windows.Forms.Padding(0);
            this.buttonFrequency.Name = "buttonFrequency";
            this.buttonFrequency.Size = new System.Drawing.Size(128, 117);
            this.buttonFrequency.TabIndex = 2;
            this.buttonFrequency.TabStop = false;
            this.buttonFrequency.Text = "Freq.";
            this.buttonFrequency.UseVisualStyleBackColor = true;
            this.buttonFrequency.Click += new System.EventHandler(this.buttonFrequency_Click);
            // 
            // buttonMotorOff
            // 
            this.buttonMotorOff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonMotorOff.Location = new System.Drawing.Point(128, 0);
            this.buttonMotorOff.Margin = new System.Windows.Forms.Padding(0);
            this.buttonMotorOff.Name = "buttonMotorOff";
            this.buttonMotorOff.Size = new System.Drawing.Size(129, 115);
            this.buttonMotorOff.TabIndex = 6;
            this.buttonMotorOff.TabStop = false;
            this.buttonMotorOff.Text = "Motor off";
            this.buttonMotorOff.UseVisualStyleBackColor = true;
            this.buttonMotorOff.Click += new System.EventHandler(this.buttonMotorOff_Click);
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numericUpDown1.Location = new System.Drawing.Point(265, 159);
            this.numericUpDown1.Margin = new System.Windows.Forms.Padding(8);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(114, 26);
            this.numericUpDown1.TabIndex = 4;
            this.numericUpDown1.TabStop = false;
            this.numericUpDown1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numericUpDown2.Location = new System.Drawing.Point(265, 275);
            this.numericUpDown2.Margin = new System.Windows.Forms.Padding(8);
            this.numericUpDown2.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(114, 26);
            this.numericUpDown2.TabIndex = 5;
            this.numericUpDown2.TabStop = false;
            this.numericUpDown2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // Motor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "Motor";
            this.Size = new System.Drawing.Size(387, 347);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button buttonMotorOn;
        private System.Windows.Forms.Button buttonValveOpen;
        private System.Windows.Forms.Button buttonFrequency;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button buttonMotorOff;
        private System.Windows.Forms.Button buttonClearFaults;
        private DevComponents.DotNetBar.Controls.ProgressBarX progressBarFrequency;
        private DevComponents.DotNetBar.Controls.ProgressBarX progressBarValve;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
    }
}
