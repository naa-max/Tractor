using DevComponents.AdvTree;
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
    public partial class Motor : UserControl
    {
        public event Func<int, double, Task> OnSetFrequency;
        public event Func<int, double, Task> OnStartMotor;
        public event Func<int, double, Task> OnStopMotor;
        public event Func<Task> OnClearFaults;
        public event Func<int, double, Task> OnSetValve;

        public Motor()
        {
            InitializeComponent();
        }
        public void UpdateValveOpening(int value)
        {
            if (progressBarValve == null || progressBarValve.IsDisposed || !progressBarValve.IsHandleCreated)
            {
                return;
            }
            if (progressBarValve.InvokeRequired)
            {
                progressBarValve.BeginInvoke(new Action<int>(UpdateValveOpening), value);
                return;
            }
            if (value < progressBarValve.Minimum)
            {
                value = progressBarValve.Minimum;
            }
            else if (value > progressBarValve.Maximum)
            {
                value = progressBarValve.Maximum;
            }

            progressBarValve.Text = value.ToString() + " %";
            progressBarValve.Value = value;
        }
        public void SetFreqencyProgressBar(int value)
        {
            if (progressBarFrequency == null || progressBarFrequency.IsDisposed || !progressBarFrequency.IsHandleCreated)
            {
                return;
            }
            if (progressBarFrequency.InvokeRequired)
            {
                progressBarFrequency.BeginInvoke(new Action<int>(SetFreqencyProgressBar), value);
                return;
            }
            if (value < progressBarFrequency.Minimum)
            {
                value = progressBarFrequency.Minimum;
            }
            else if (value > progressBarFrequency.Maximum)
            {
                value = progressBarFrequency.Maximum;
            }

            progressBarFrequency.Text = value.ToString() + " Hz";
            progressBarFrequency.Value = value;
        }
        private static async Task InvokeAllAsync(Func<Task> handler)
        {
            if (handler == null)
            {
                return;
            }

            foreach (Func<Task> subscriber in handler.GetInvocationList())
            {
                await subscriber().ConfigureAwait(true);
            }
        }
        private static async Task InvokeAllAsync(Func<int, double, Task> handler, int arg1, double arg2)
        {
            if (handler == null)
            {
                return;
            }

            foreach (Func<int, double, Task> subscriber in handler.GetInvocationList())
            {
                await subscriber(arg1, arg2).ConfigureAwait(true);
            }
        }
        private async Task RunWithButtonDisabledAsync(Button button, Func<Task> action)
        {
            if (button == null || action == null)
            {
                return;
            }

            if (!button.Enabled)
            {
                return;
            }

            button.Enabled = false;
            try
            {
                await action().ConfigureAwait(true);
            }
            finally
            {
                button.Enabled = true;
            }
        }
        private async void clearFaults_Click(object sender, EventArgs e)
        {
            await RunWithButtonDisabledAsync(buttonClearFaults, () => InvokeAllAsync(OnClearFaults));
        }
        private async void buttonMotorOff_Click(object sender, EventArgs e)
        {
            await RunWithButtonDisabledAsync(buttonMotorOff, () => InvokeAllAsync(OnStopMotor, 0, 0));
        }
        private async void buttonMotorOn_Click(object sender, EventArgs e)
        {
            await RunWithButtonDisabledAsync(buttonMotorOn, () => InvokeAllAsync(OnStartMotor, 0, 0));
        }
        private async void buttonValveOpen_Click(object sender, EventArgs e)
        {
            int valveOpening = (int)numericUpDown1.Value;
            // Range from 0 to 4095
            // User sets % in the numericUpDown
            // x% = (val/4095)*100
            // ==> val = x * 4095/100
            int value = valveOpening * 4095 / 100;

            await RunWithButtonDisabledAsync(buttonValveOpen, () => InvokeAllAsync(OnSetValve, value, 0));
        }
        private async void buttonFrequency_Click(object sender, EventArgs e)
        {
            int frequency = (int)numericUpDown2.Value;
            // The frequency is in the range 0.000 to 60.000
            // User can only select from 0 - 60 Hz, so need to multiply by 1000
            frequency = frequency * 1000;  // Accuracy is with 3 decimals
            await RunWithButtonDisabledAsync(buttonFrequency, () => InvokeAllAsync(OnSetFrequency, frequency, 0));
        }
        public void SetFault(bool on)
        {
            if (buttonClearFaults.IsDisposed || !buttonClearFaults.IsHandleCreated)
            {
                return;
            }
            if (buttonClearFaults.InvokeRequired)
            {
                progressBarValve.BeginInvoke(new Action<bool>(SetFault), on);
                return;
            }
            Color backColor = Color.Transparent;
            if (on)
                backColor = Color.Red;
            buttonClearFaults.BackColor = backColor;
        }

    }
}
