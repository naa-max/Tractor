namespace TractorControl.UserControls
{
    partial class Odometers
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.lblInclination = new System.Windows.Forms.Label();
            this.lbToolRotation = new System.Windows.Forms.Label();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.tabControl3 = new System.Windows.Forms.TabControl();
            this.tabPage10 = new System.Windows.Forms.TabPage();
            this.checkBoxRadPerSecond = new System.Windows.Forms.CheckBox();
            this.label14 = new System.Windows.Forms.Label();
            this.WheelDiameter = new System.Windows.Forms.NumericUpDown();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.OdometerThreshold = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.OdometerAlarm = new System.Windows.Forms.CheckBox();
            this.checkBoxShowLargest = new System.Windows.Forms.CheckBox();
            this.tabPage8 = new System.Windows.Forms.TabPage();
            this.checkBoxUpdateInclination = new System.Windows.Forms.CheckBox();
            this.UpdatePlots = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
            this.SampleDelay = new System.Windows.Forms.NumericUpDown();
            this.checkBoxCh6 = new System.Windows.Forms.CheckBox();
            this.checkBoxCh5 = new System.Windows.Forms.CheckBox();
            this.checkBoxCh4 = new System.Windows.Forms.CheckBox();
            this.checkBoxCh3 = new System.Windows.Forms.CheckBox();
            this.checkBoxCh2 = new System.Windows.Forms.CheckBox();
            this.checkBoxCh1 = new System.Windows.Forms.CheckBox();
            this.tabPage9 = new System.Windows.Forms.TabPage();
            this.LoggingActive = new System.Windows.Forms.CheckBox();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.checkBoxSound = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.BeepFrequency = new System.Windows.Forms.NumericUpDown();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.labelWheelSpinning = new System.Windows.Forms.Label();
            this.labelRadPerSecond = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSpeedCH5 = new System.Windows.Forms.TextBox();
            this.txtSpeedCH4 = new System.Windows.Forms.TextBox();
            this.txtSpeedCH3 = new System.Windows.Forms.TextBox();
            this.txtSpeedCH2 = new System.Windows.Forms.TextBox();
            this.txtSpeedCH1 = new System.Windows.Forms.TextBox();
            this.txtSpeedCH0 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.cbDevices = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnStartStream = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.averageOdometerPlot = new TractorControl.UserControls.BasePlot();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.wheelSpeedPlot = new TractorControl.UserControls.BasePlot();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.rotationPlot = new TractorControl.UserControls.BasePlot();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.tabControl3.SuspendLayout();
            this.tabPage10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.WheelDiameter)).BeginInit();
            this.tabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.OdometerThreshold)).BeginInit();
            this.tabPage8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SampleDelay)).BeginInit();
            this.tabPage9.SuspendLayout();
            this.tabPage7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BeepFrequency)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tabControl2);
            this.splitContainer1.Size = new System.Drawing.Size(1038, 811);
            this.splitContainer1.SplitterDistance = 323;
            this.splitContainer1.TabIndex = 0;
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage4);
            this.tabControl2.Controls.Add(this.tabPage5);
            this.tabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2.Location = new System.Drawing.Point(0, 0);
            this.tabControl2.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(1038, 323);
            this.tabControl2.TabIndex = 1;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.splitContainer2);
            this.tabPage4.Controls.Add(this.lblInclination);
            this.tabPage4.Controls.Add(this.lbToolRotation);
            this.tabPage4.Location = new System.Drawing.Point(4, 29);
            this.tabPage4.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage4.Size = new System.Drawing.Size(1030, 290);
            this.tabPage4.TabIndex = 0;
            this.tabPage4.Text = "Status";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // lblInclination
            // 
            this.lblInclination.AutoSize = true;
            this.lblInclination.Location = new System.Drawing.Point(471, 103);
            this.lblInclination.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInclination.Name = "lblInclination";
            this.lblInclination.Size = new System.Drawing.Size(14, 20);
            this.lblInclination.TabIndex = 46;
            this.lblInclination.Text = "-";
            // 
            // lbToolRotation
            // 
            this.lbToolRotation.AutoSize = true;
            this.lbToolRotation.Location = new System.Drawing.Point(471, 73);
            this.lbToolRotation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbToolRotation.Name = "lbToolRotation";
            this.lbToolRotation.Size = new System.Drawing.Size(14, 20);
            this.lbToolRotation.TabIndex = 44;
            this.lbToolRotation.Text = "-";
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.tabControl3);
            this.tabPage5.Location = new System.Drawing.Point(4, 29);
            this.tabPage5.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage5.Size = new System.Drawing.Size(1030, 290);
            this.tabPage5.TabIndex = 1;
            this.tabPage5.Text = "Configuration";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // tabControl3
            // 
            this.tabControl3.Controls.Add(this.tabPage10);
            this.tabControl3.Controls.Add(this.tabPage6);
            this.tabControl3.Controls.Add(this.tabPage8);
            this.tabControl3.Controls.Add(this.tabPage9);
            this.tabControl3.Controls.Add(this.tabPage7);
            this.tabControl3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl3.Location = new System.Drawing.Point(4, 4);
            this.tabControl3.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl3.Name = "tabControl3";
            this.tabControl3.SelectedIndex = 0;
            this.tabControl3.Size = new System.Drawing.Size(1022, 282);
            this.tabControl3.TabIndex = 0;
            // 
            // tabPage10
            // 
            this.tabPage10.Controls.Add(this.btnStartStream);
            this.tabPage10.Controls.Add(this.btnConnect);
            this.tabPage10.Controls.Add(this.cbDevices);
            this.tabPage10.Controls.Add(this.label1);
            this.tabPage10.Controls.Add(this.checkBoxRadPerSecond);
            this.tabPage10.Controls.Add(this.label14);
            this.tabPage10.Controls.Add(this.WheelDiameter);
            this.tabPage10.Location = new System.Drawing.Point(4, 29);
            this.tabPage10.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage10.Name = "tabPage10";
            this.tabPage10.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage10.Size = new System.Drawing.Size(1014, 249);
            this.tabPage10.TabIndex = 4;
            this.tabPage10.Text = "Odometer";
            this.tabPage10.UseVisualStyleBackColor = true;
            // 
            // checkBoxRadPerSecond
            // 
            this.checkBoxRadPerSecond.AutoSize = true;
            this.checkBoxRadPerSecond.Checked = true;
            this.checkBoxRadPerSecond.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxRadPerSecond.Location = new System.Drawing.Point(77, 63);
            this.checkBoxRadPerSecond.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxRadPerSecond.Name = "checkBoxRadPerSecond";
            this.checkBoxRadPerSecond.Size = new System.Drawing.Size(235, 24);
            this.checkBoxRadPerSecond.TabIndex = 2;
            this.checkBoxRadPerSecond.Text = "Show as radians per second";
            this.checkBoxRadPerSecond.UseVisualStyleBackColor = true;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(73, 22);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(101, 20);
            this.label14.TabIndex = 1;
            this.label14.Text = "Diameter (m)";
            // 
            // WheelDiameter
            // 
            this.WheelDiameter.DecimalPlaces = 3;
            this.WheelDiameter.Location = new System.Drawing.Point(187, 20);
            this.WheelDiameter.Margin = new System.Windows.Forms.Padding(4);
            this.WheelDiameter.Name = "WheelDiameter";
            this.WheelDiameter.Size = new System.Drawing.Size(80, 26);
            this.WheelDiameter.TabIndex = 0;
            this.WheelDiameter.Value = new decimal(new int[] {
            40,
            0,
            0,
            196608});
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.OdometerThreshold);
            this.tabPage6.Controls.Add(this.label4);
            this.tabPage6.Controls.Add(this.OdometerAlarm);
            this.tabPage6.Controls.Add(this.checkBoxShowLargest);
            this.tabPage6.Location = new System.Drawing.Point(4, 29);
            this.tabPage6.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage6.Size = new System.Drawing.Size(1014, 249);
            this.tabPage6.TabIndex = 0;
            this.tabPage6.Text = "Alarm";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // OdometerThreshold
            // 
            this.OdometerThreshold.DecimalPlaces = 1;
            this.OdometerThreshold.Location = new System.Drawing.Point(184, 15);
            this.OdometerThreshold.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.OdometerThreshold.Name = "OdometerThreshold";
            this.OdometerThreshold.Size = new System.Drawing.Size(65, 26);
            this.OdometerThreshold.TabIndex = 29;
            this.OdometerThreshold.Value = new decimal(new int[] {
            2,
            0,
            0,
            65536});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(60, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 20);
            this.label4.TabIndex = 28;
            this.label4.Text = "Alarm threshold";
            // 
            // OdometerAlarm
            // 
            this.OdometerAlarm.AutoSize = true;
            this.OdometerAlarm.Checked = true;
            this.OdometerAlarm.CheckState = System.Windows.Forms.CheckState.Checked;
            this.OdometerAlarm.Location = new System.Drawing.Point(294, 16);
            this.OdometerAlarm.Margin = new System.Windows.Forms.Padding(4);
            this.OdometerAlarm.Name = "OdometerAlarm";
            this.OdometerAlarm.Size = new System.Drawing.Size(151, 24);
            this.OdometerAlarm.TabIndex = 23;
            this.OdometerAlarm.Text = "Odometer Alarm";
            this.OdometerAlarm.UseVisualStyleBackColor = true;
            // 
            // checkBoxShowLargest
            // 
            this.checkBoxShowLargest.AutoSize = true;
            this.checkBoxShowLargest.Checked = true;
            this.checkBoxShowLargest.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxShowLargest.Location = new System.Drawing.Point(453, 16);
            this.checkBoxShowLargest.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxShowLargest.Name = "checkBoxShowLargest";
            this.checkBoxShowLargest.Size = new System.Drawing.Size(362, 24);
            this.checkBoxShowLargest.TabIndex = 22;
            this.checkBoxShowLargest.Text = "Show odometers with largest speed difference";
            this.checkBoxShowLargest.UseVisualStyleBackColor = true;
            // 
            // tabPage8
            // 
            this.tabPage8.Controls.Add(this.checkBoxUpdateInclination);
            this.tabPage8.Controls.Add(this.UpdatePlots);
            this.tabPage8.Controls.Add(this.label9);
            this.tabPage8.Controls.Add(this.SampleDelay);
            this.tabPage8.Controls.Add(this.checkBoxCh6);
            this.tabPage8.Controls.Add(this.checkBoxCh5);
            this.tabPage8.Controls.Add(this.checkBoxCh4);
            this.tabPage8.Controls.Add(this.checkBoxCh3);
            this.tabPage8.Controls.Add(this.checkBoxCh2);
            this.tabPage8.Controls.Add(this.checkBoxCh1);
            this.tabPage8.Location = new System.Drawing.Point(4, 29);
            this.tabPage8.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage8.Name = "tabPage8";
            this.tabPage8.Size = new System.Drawing.Size(1014, 249);
            this.tabPage8.TabIndex = 2;
            this.tabPage8.Text = "Plots";
            this.tabPage8.UseVisualStyleBackColor = true;
            // 
            // checkBoxUpdateInclination
            // 
            this.checkBoxUpdateInclination.AutoSize = true;
            this.checkBoxUpdateInclination.Checked = true;
            this.checkBoxUpdateInclination.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxUpdateInclination.Location = new System.Drawing.Point(412, 74);
            this.checkBoxUpdateInclination.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxUpdateInclination.Name = "checkBoxUpdateInclination";
            this.checkBoxUpdateInclination.Size = new System.Drawing.Size(181, 24);
            this.checkBoxUpdateInclination.TabIndex = 10;
            this.checkBoxUpdateInclination.Text = "Update pitch and roll";
            this.checkBoxUpdateInclination.UseVisualStyleBackColor = true;
            // 
            // UpdatePlots
            // 
            this.UpdatePlots.AutoSize = true;
            this.UpdatePlots.Checked = true;
            this.UpdatePlots.CheckState = System.Windows.Forms.CheckState.Checked;
            this.UpdatePlots.Location = new System.Drawing.Point(280, 74);
            this.UpdatePlots.Margin = new System.Windows.Forms.Padding(4);
            this.UpdatePlots.Name = "UpdatePlots";
            this.UpdatePlots.Size = new System.Drawing.Size(126, 24);
            this.UpdatePlots.TabIndex = 9;
            this.UpdatePlots.Text = "Update plots";
            this.UpdatePlots.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(277, 19);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(143, 20);
            this.label9.TabIndex = 8;
            this.label9.Text = "Sample delay (ms):";
            // 
            // SampleDelay
            // 
            this.SampleDelay.Location = new System.Drawing.Point(412, 16);
            this.SampleDelay.Margin = new System.Windows.Forms.Padding(4);
            this.SampleDelay.Maximum = new decimal(new int[] {
            4000,
            0,
            0,
            0});
            this.SampleDelay.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.SampleDelay.Name = "SampleDelay";
            this.SampleDelay.Size = new System.Drawing.Size(96, 26);
            this.SampleDelay.TabIndex = 7;
            this.SampleDelay.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // checkBoxCh6
            // 
            this.checkBoxCh6.AutoSize = true;
            this.checkBoxCh6.Checked = true;
            this.checkBoxCh6.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxCh6.Location = new System.Drawing.Point(170, 74);
            this.checkBoxCh6.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxCh6.Name = "checkBoxCh6";
            this.checkBoxCh6.Size = new System.Drawing.Size(72, 24);
            this.checkBoxCh6.TabIndex = 5;
            this.checkBoxCh6.Text = "Ch. 6";
            this.checkBoxCh6.UseVisualStyleBackColor = true;
            // 
            // checkBoxCh5
            // 
            this.checkBoxCh5.AutoSize = true;
            this.checkBoxCh5.Checked = true;
            this.checkBoxCh5.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxCh5.Location = new System.Drawing.Point(170, 46);
            this.checkBoxCh5.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxCh5.Name = "checkBoxCh5";
            this.checkBoxCh5.Size = new System.Drawing.Size(72, 24);
            this.checkBoxCh5.TabIndex = 4;
            this.checkBoxCh5.Text = "Ch. 5";
            this.checkBoxCh5.UseVisualStyleBackColor = true;
            // 
            // checkBoxCh4
            // 
            this.checkBoxCh4.AutoSize = true;
            this.checkBoxCh4.Checked = true;
            this.checkBoxCh4.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxCh4.Location = new System.Drawing.Point(170, 17);
            this.checkBoxCh4.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxCh4.Name = "checkBoxCh4";
            this.checkBoxCh4.Size = new System.Drawing.Size(72, 24);
            this.checkBoxCh4.TabIndex = 3;
            this.checkBoxCh4.Text = "Ch. 4";
            this.checkBoxCh4.UseVisualStyleBackColor = true;
            // 
            // checkBoxCh3
            // 
            this.checkBoxCh3.AutoSize = true;
            this.checkBoxCh3.Checked = true;
            this.checkBoxCh3.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxCh3.Location = new System.Drawing.Point(70, 74);
            this.checkBoxCh3.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxCh3.Name = "checkBoxCh3";
            this.checkBoxCh3.Size = new System.Drawing.Size(72, 24);
            this.checkBoxCh3.TabIndex = 2;
            this.checkBoxCh3.Text = "Ch. 3";
            this.checkBoxCh3.UseVisualStyleBackColor = true;
            // 
            // checkBoxCh2
            // 
            this.checkBoxCh2.AutoSize = true;
            this.checkBoxCh2.Checked = true;
            this.checkBoxCh2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxCh2.Location = new System.Drawing.Point(70, 46);
            this.checkBoxCh2.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxCh2.Name = "checkBoxCh2";
            this.checkBoxCh2.Size = new System.Drawing.Size(72, 24);
            this.checkBoxCh2.TabIndex = 1;
            this.checkBoxCh2.Text = "Ch. 2";
            this.checkBoxCh2.UseVisualStyleBackColor = true;
            // 
            // checkBoxCh1
            // 
            this.checkBoxCh1.AutoSize = true;
            this.checkBoxCh1.Checked = true;
            this.checkBoxCh1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxCh1.Location = new System.Drawing.Point(70, 17);
            this.checkBoxCh1.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxCh1.Name = "checkBoxCh1";
            this.checkBoxCh1.Size = new System.Drawing.Size(72, 24);
            this.checkBoxCh1.TabIndex = 0;
            this.checkBoxCh1.Text = "Ch. 1";
            this.checkBoxCh1.UseVisualStyleBackColor = true;
            // 
            // tabPage9
            // 
            this.tabPage9.Controls.Add(this.LoggingActive);
            this.tabPage9.Location = new System.Drawing.Point(4, 29);
            this.tabPage9.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage9.Name = "tabPage9";
            this.tabPage9.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage9.Size = new System.Drawing.Size(1014, 249);
            this.tabPage9.TabIndex = 3;
            this.tabPage9.Text = "Data logging";
            this.tabPage9.UseVisualStyleBackColor = true;
            // 
            // LoggingActive
            // 
            this.LoggingActive.AutoSize = true;
            this.LoggingActive.Checked = true;
            this.LoggingActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.LoggingActive.Location = new System.Drawing.Point(70, 17);
            this.LoggingActive.Margin = new System.Windows.Forms.Padding(4);
            this.LoggingActive.Name = "LoggingActive";
            this.LoggingActive.Size = new System.Drawing.Size(137, 24);
            this.LoggingActive.TabIndex = 0;
            this.LoggingActive.Text = "Logging active";
            this.LoggingActive.UseVisualStyleBackColor = true;
            // 
            // tabPage7
            // 
            this.tabPage7.Controls.Add(this.checkBoxSound);
            this.tabPage7.Controls.Add(this.label3);
            this.tabPage7.Controls.Add(this.BeepFrequency);
            this.tabPage7.Location = new System.Drawing.Point(4, 29);
            this.tabPage7.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage7.Size = new System.Drawing.Size(1014, 249);
            this.tabPage7.TabIndex = 1;
            this.tabPage7.Text = "Sound";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // checkBoxSound
            // 
            this.checkBoxSound.AutoSize = true;
            this.checkBoxSound.Location = new System.Drawing.Point(268, 16);
            this.checkBoxSound.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBoxSound.Name = "checkBoxSound";
            this.checkBoxSound.Size = new System.Drawing.Size(104, 24);
            this.checkBoxSound.TabIndex = 30;
            this.checkBoxSound.Text = "Sound on";
            this.checkBoxSound.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(60, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 20);
            this.label3.TabIndex = 29;
            this.label3.Text = "Beep frequency";
            // 
            // BeepFrequency
            // 
            this.BeepFrequency.Location = new System.Drawing.Point(174, 15);
            this.BeepFrequency.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.BeepFrequency.Maximum = new decimal(new int[] {
            1500,
            0,
            0,
            0});
            this.BeepFrequency.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.BeepFrequency.Name = "BeepFrequency";
            this.BeepFrequency.Size = new System.Drawing.Size(60, 26);
            this.BeepFrequency.TabIndex = 28;
            this.BeepFrequency.Value = new decimal(new int[] {
            440,
            0,
            0,
            0});
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(4, 4);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.labelWheelSpinning);
            this.splitContainer2.Panel1.Controls.Add(this.labelRadPerSecond);
            this.splitContainer2.Panel1.Controls.Add(this.label11);
            this.splitContainer2.Panel1.Controls.Add(this.label10);
            this.splitContainer2.Panel1.Controls.Add(this.label8);
            this.splitContainer2.Panel1.Controls.Add(this.label7);
            this.splitContainer2.Panel1.Controls.Add(this.label6);
            this.splitContainer2.Panel1.Controls.Add(this.label5);
            this.splitContainer2.Panel1.Controls.Add(this.txtSpeedCH5);
            this.splitContainer2.Panel1.Controls.Add(this.txtSpeedCH4);
            this.splitContainer2.Panel1.Controls.Add(this.txtSpeedCH3);
            this.splitContainer2.Panel1.Controls.Add(this.txtSpeedCH2);
            this.splitContainer2.Panel1.Controls.Add(this.txtSpeedCH1);
            this.splitContainer2.Panel1.Controls.Add(this.txtSpeedCH0);
            this.splitContainer2.Panel1.Controls.Add(this.label2);
            this.splitContainer2.Panel1.Controls.Add(this.label13);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.tabControl1);
            this.splitContainer2.Size = new System.Drawing.Size(1022, 282);
            this.splitContainer2.SplitterDistance = 518;
            this.splitContainer2.TabIndex = 47;
            // 
            // labelWheelSpinning
            // 
            this.labelWheelSpinning.AutoSize = true;
            this.labelWheelSpinning.ForeColor = System.Drawing.Color.ForestGreen;
            this.labelWheelSpinning.Location = new System.Drawing.Point(15, 144);
            this.labelWheelSpinning.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelWheelSpinning.Name = "labelWheelSpinning";
            this.labelWheelSpinning.Size = new System.Drawing.Size(174, 20);
            this.labelWheelSpinning.TabIndex = 83;
            this.labelWheelSpinning.Text = "No wheel spin detected";
            // 
            // labelRadPerSecond
            // 
            this.labelRadPerSecond.AutoSize = true;
            this.labelRadPerSecond.Location = new System.Drawing.Point(87, 10);
            this.labelRadPerSecond.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelRadPerSecond.Name = "labelRadPerSecond";
            this.labelRadPerSecond.Size = new System.Drawing.Size(103, 20);
            this.labelRadPerSecond.TabIndex = 80;
            this.labelRadPerSecond.Text = "Speed [rad/s]";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(210, 108);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(57, 20);
            this.label11.TabIndex = 79;
            this.label11.Text = "Rear 3";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(210, 74);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(57, 20);
            this.label10.TabIndex = 78;
            this.label10.Text = "Rear 2";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(210, 34);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(57, 20);
            this.label8.TabIndex = 77;
            this.label8.Text = "Rear 1";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(4, 105);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(60, 20);
            this.label7.TabIndex = 76;
            this.label7.Text = "Front 3";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(4, 69);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 20);
            this.label6.TabIndex = 75;
            this.label6.Text = "Front 2";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(4, 37);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 20);
            this.label5.TabIndex = 74;
            this.label5.Text = "Front 1";
            // 
            // txtSpeedCH5
            // 
            this.txtSpeedCH5.Location = new System.Drawing.Point(293, 105);
            this.txtSpeedCH5.Margin = new System.Windows.Forms.Padding(4);
            this.txtSpeedCH5.Name = "txtSpeedCH5";
            this.txtSpeedCH5.Size = new System.Drawing.Size(84, 26);
            this.txtSpeedCH5.TabIndex = 73;
            // 
            // txtSpeedCH4
            // 
            this.txtSpeedCH4.Location = new System.Drawing.Point(293, 71);
            this.txtSpeedCH4.Margin = new System.Windows.Forms.Padding(4);
            this.txtSpeedCH4.Name = "txtSpeedCH4";
            this.txtSpeedCH4.Size = new System.Drawing.Size(84, 26);
            this.txtSpeedCH4.TabIndex = 72;
            // 
            // txtSpeedCH3
            // 
            this.txtSpeedCH3.Location = new System.Drawing.Point(293, 31);
            this.txtSpeedCH3.Margin = new System.Windows.Forms.Padding(4);
            this.txtSpeedCH3.Name = "txtSpeedCH3";
            this.txtSpeedCH3.Size = new System.Drawing.Size(84, 26);
            this.txtSpeedCH3.TabIndex = 71;
            // 
            // txtSpeedCH2
            // 
            this.txtSpeedCH2.Location = new System.Drawing.Point(103, 105);
            this.txtSpeedCH2.Margin = new System.Windows.Forms.Padding(4);
            this.txtSpeedCH2.Name = "txtSpeedCH2";
            this.txtSpeedCH2.Size = new System.Drawing.Size(86, 26);
            this.txtSpeedCH2.TabIndex = 70;
            // 
            // txtSpeedCH1
            // 
            this.txtSpeedCH1.Location = new System.Drawing.Point(104, 71);
            this.txtSpeedCH1.Margin = new System.Windows.Forms.Padding(4);
            this.txtSpeedCH1.Name = "txtSpeedCH1";
            this.txtSpeedCH1.Size = new System.Drawing.Size(86, 26);
            this.txtSpeedCH1.TabIndex = 69;
            // 
            // txtSpeedCH0
            // 
            this.txtSpeedCH0.Location = new System.Drawing.Point(103, 37);
            this.txtSpeedCH0.Margin = new System.Windows.Forms.Padding(4);
            this.txtSpeedCH0.Name = "txtSpeedCH0";
            this.txtSpeedCH0.Size = new System.Drawing.Size(87, 26);
            this.txtSpeedCH0.TabIndex = 68;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(398, 74);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 20);
            this.label2.TabIndex = 67;
            this.label2.Text = "Inclination [°]:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(398, 31);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(118, 20);
            this.label13.TabIndex = 66;
            this.label13.Text = "Tool rotation [°]:";
            // 
            // cbDevices
            // 
            this.cbDevices.FormattingEnabled = true;
            this.cbDevices.Location = new System.Drawing.Point(362, 61);
            this.cbDevices.Margin = new System.Windows.Forms.Padding(4);
            this.cbDevices.Name = "cbDevices";
            this.cbDevices.Size = new System.Drawing.Size(245, 28);
            this.cbDevices.TabIndex = 84;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(358, 37);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 20);
            this.label1.TabIndex = 83;
            this.label1.Text = "Devices";
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(362, 97);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(4);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(112, 39);
            this.btnConnect.TabIndex = 85;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            // 
            // btnStartStream
            // 
            this.btnStartStream.Location = new System.Drawing.Point(362, 144);
            this.btnStartStream.Margin = new System.Windows.Forms.Padding(4);
            this.btnStartStream.Name = "btnStartStream";
            this.btnStartStream.Size = new System.Drawing.Size(112, 39);
            this.btnStartStream.TabIndex = 86;
            this.btnStartStream.Text = "Stream";
            this.btnStartStream.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(500, 282);
            this.tabControl1.TabIndex = 3;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.averageOdometerPlot);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage1.Size = new System.Drawing.Size(492, 249);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Last values";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // averageOdometerPlot
            // 
            this.averageOdometerPlot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.averageOdometerPlot.Location = new System.Drawing.Point(4, 4);
            this.averageOdometerPlot.Name = "averageOdometerPlot";
            this.averageOdometerPlot.Size = new System.Drawing.Size(484, 241);
            this.averageOdometerPlot.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.wheelSpeedPlot);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage2.Size = new System.Drawing.Size(1030, 451);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Speed trend";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // wheelSpeedPlot
            // 
            this.wheelSpeedPlot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.wheelSpeedPlot.Location = new System.Drawing.Point(4, 4);
            this.wheelSpeedPlot.Name = "wheelSpeedPlot";
            this.wheelSpeedPlot.Size = new System.Drawing.Size(1022, 443);
            this.wheelSpeedPlot.TabIndex = 1;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.rotationPlot);
            this.tabPage3.Location = new System.Drawing.Point(4, 29);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage3.Size = new System.Drawing.Size(1030, 451);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Tool rotation & inclination";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // rotationPlot
            // 
            this.rotationPlot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rotationPlot.Location = new System.Drawing.Point(4, 4);
            this.rotationPlot.Name = "rotationPlot";
            this.rotationPlot.Size = new System.Drawing.Size(1022, 443);
            this.rotationPlot.TabIndex = 1;
            // 
            // Odometers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "Odometers";
            this.Size = new System.Drawing.Size(1038, 811);
            this.splitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.tabControl3.ResumeLayout(false);
            this.tabPage10.ResumeLayout(false);
            this.tabPage10.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.WheelDiameter)).EndInit();
            this.tabPage6.ResumeLayout(false);
            this.tabPage6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.OdometerThreshold)).EndInit();
            this.tabPage8.ResumeLayout(false);
            this.tabPage8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SampleDelay)).EndInit();
            this.tabPage9.ResumeLayout(false);
            this.tabPage9.PerformLayout();
            this.tabPage7.ResumeLayout(false);
            this.tabPage7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BeepFrequency)).EndInit();
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Label lblInclination;
        private System.Windows.Forms.Label lbToolRotation;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TabControl tabControl3;
        private System.Windows.Forms.TabPage tabPage10;
        private System.Windows.Forms.CheckBox checkBoxRadPerSecond;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown WheelDiameter;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.NumericUpDown OdometerThreshold;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox OdometerAlarm;
        private System.Windows.Forms.CheckBox checkBoxShowLargest;
        private System.Windows.Forms.TabPage tabPage8;
        private System.Windows.Forms.CheckBox checkBoxUpdateInclination;
        private System.Windows.Forms.CheckBox UpdatePlots;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown SampleDelay;
        private System.Windows.Forms.CheckBox checkBoxCh6;
        private System.Windows.Forms.CheckBox checkBoxCh5;
        private System.Windows.Forms.CheckBox checkBoxCh4;
        private System.Windows.Forms.CheckBox checkBoxCh3;
        private System.Windows.Forms.CheckBox checkBoxCh2;
        private System.Windows.Forms.CheckBox checkBoxCh1;
        private System.Windows.Forms.TabPage tabPage9;
        private System.Windows.Forms.CheckBox LoggingActive;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.CheckBox checkBoxSound;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown BeepFrequency;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Label labelWheelSpinning;
        private System.Windows.Forms.Label labelRadPerSecond;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSpeedCH5;
        private System.Windows.Forms.TextBox txtSpeedCH4;
        private System.Windows.Forms.TextBox txtSpeedCH3;
        private System.Windows.Forms.TextBox txtSpeedCH2;
        private System.Windows.Forms.TextBox txtSpeedCH1;
        private System.Windows.Forms.TextBox txtSpeedCH0;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnStartStream;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.ComboBox cbDevices;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private BasePlot averageOdometerPlot;
        private System.Windows.Forms.TabPage tabPage2;
        private BasePlot wheelSpeedPlot;
        private System.Windows.Forms.TabPage tabPage3;
        private BasePlot rotationPlot;
    }
}
