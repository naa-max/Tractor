using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace TractorControl.CustomControls
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;

        public enum TextPosition
        {
            Left,
            Right,
            Center,
            Sliding,
            None
        }

        class RJProgressBar : ProgressBar
        {
            //Fields
            //-> Appearance
            private Color channelColor = Color.LightSteelBlue;
            private Color sliderColor = Color.RoyalBlue;
            private Color foreBackColor = Color.RoyalBlue;
            private int channelHeight = 6;
            private int sliderHeight = 6;
            private TextPosition showValue = TextPosition.Right;
            private string symbolBefore = "";
            private string symbolAfter = "";
            private bool showMaximun = false;

            //-> Others
            private bool paintedBack = false;
            private bool stopPainting = false;

            //Constructor
            public RJProgressBar()
            {
                this.SetStyle(ControlStyles.UserPaint, true);
                this.ForeColor = Color.White;

                // Make sure these styles are explicitly set in the constructor
                this.SetStyle(ControlStyles.UserPaint, true);
                this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
                this.SetStyle(ControlStyles.DoubleBuffer, true);
                this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
                this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);

                // Force default colors if they show up uninitialized
                this.BackColor = Color.White; // or whatever your form background color is

            }

            //Propertiesfff
            [Category("RJ Code Advance")]
            public Color ChannelColor
            {
                get { return channelColor; }
                set
                {
                    channelColor = value;
                    this.Invalidate();
                }
            }

            [Category("RJ Code Advance")]
            public Color SliderColor
            {
                get { return sliderColor; }
                set
                {
                    sliderColor = value;
                    this.Invalidate();
                }
            }

            [Category("RJ Code Advance")]
            public Color ForeBackColor
            {
                get { return foreBackColor; }
                set
                {
                    foreBackColor = value;
                    this.Invalidate();
                }
            }

            [Category("RJ Code Advance")]
            public int ChannelHeight
            {
                get { return channelHeight; }
                set
                {
                    channelHeight = value;
                    this.Invalidate();
                }
            }

            [Category("RJ Code Advance")]
            public int SliderHeight
            {
                get { return sliderHeight; }
                set
                {
                    sliderHeight = value;
                    this.Invalidate();
                }
            }

            [Category("RJ Code Advance")]
            public TextPosition ShowValue
            {
                get { return showValue; }
                set
                {
                    showValue = value;
                    this.Invalidate();
                }
            }

            [Category("RJ Code Advance")]
            public string SymbolBefore
            {
                get { return symbolBefore; }
                set
                {
                    symbolBefore = value;
                    this.Invalidate();
                }
            }

            [Category("RJ Code Advance")]
            public string SymbolAfter
            {
                get { return symbolAfter; }
                set
                {
                    symbolAfter = value;
                    this.Invalidate();
                }
            }

            [Category("RJ Code Advance")]
            public bool ShowMaximun
            {
                get { return showMaximun; }
                set
                {
                    showMaximun = value;
                    this.Invalidate();
                }
            }

            [Category("RJ Code Advance")]
            [Browsable(true)]
            [EditorBrowsable(EditorBrowsableState.Always)]
            public override Font Font
            {
                get { return base.Font; }
                set
                {
                    base.Font = value;
                }
            }

            [Category("RJ Code Advance")]
            public override Color ForeColor
            {
                get { return base.ForeColor; }
                set
                {
                    base.ForeColor = value;
                }
            }

            //-> Paint the background & channel
            protected override void OnPaintBackground(PaintEventArgs pevent)
            {
                if (stopPainting == false)
                {
                    if (paintedBack == false)
                    {
                        //Fields
                        Graphics graph = pevent.Graphics;
                        Rectangle rectChannel = new Rectangle(0, 0, this.Width, ChannelHeight);
                        using (var brushChannel = new SolidBrush(channelColor))
                        {
                            if (channelHeight >= sliderHeight)
                                rectChannel.Y = this.Height - channelHeight;
                            else rectChannel.Y = this.Height - ((channelHeight + sliderHeight) / 2);

                            //Painting
                            graph.Clear(this.Parent.BackColor);//Surface
                            graph.FillRectangle(brushChannel, rectChannel);//Channel

                            //Stop painting the back & Channel
                            if (this.DesignMode == false)
                                paintedBack = true;
                        }
                    }
                    //Reset painting the back & channel
                    if (this.Value == this.Maximum || this.Value == this.Minimum)
                        paintedBack = false;
                }
            }
            //-> Paint slider
            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics graph = e.Graphics;

                // Force the graphics canvas to smooth out and prevent clipping errors
                graph.SmoothingMode = SmoothingMode.AntiAlias;

                // MANDATORY FIX: Explicitly clear the entire control box to your BackColor 
                // before drawing the paths to wipe out the default black background layer
                using (SolidBrush clearBrush = new SolidBrush(this.BackColor))
                {
                    graph.FillRectangle(clearBrush, 0, 0, this.Width, this.Height);
                }

                if (stopPainting == false)
                {
                    //Fields
          //          Graphics graph = e.Graphics;
                    double scaleFactor = (((double)this.Value - this.Minimum) / ((double)this.Maximum - this.Minimum));
                    int sliderWidth = (int)(this.Width * scaleFactor);
                    Rectangle rectSlider = new Rectangle(0, 0, sliderWidth, sliderHeight);
                    using (var brushSlider = new SolidBrush(sliderColor))
                    {
                        if (sliderHeight >= channelHeight)
                            rectSlider.Y = this.Height - sliderHeight;
                        else rectSlider.Y = this.Height - ((sliderHeight + channelHeight) / 2);

                        //Painting
                        if (sliderWidth > 1) //Slider
                            graph.FillRectangle(brushSlider, rectSlider);
                        if (showValue != TextPosition.None) //Text
                            DrawValueText(graph, sliderWidth, rectSlider);
                    }
                }
                //if (this.Value == this.Maximum) stopPainting = true;//Stop painting
                //else stopPainting = false; //Keep painting
            }

            //-> Paint value text
            private void DrawValueText(Graphics graph, int sliderWidth, Rectangle rectSlider)
            {
                //Fields
                string text = symbolBefore + this.Value.ToString() + symbolAfter;
                if (showMaximun) text = text + "/" + symbolBefore + this.Maximum.ToString() + symbolAfter;
                var textSize = TextRenderer.MeasureText(text, this.Font);
                var rectText = new Rectangle(0, 0, textSize.Width, textSize.Height + 2);
                using (var brushText = new SolidBrush(this.ForeColor))
                using (var brushTextBack = new SolidBrush(foreBackColor))
                using (var textFormat = new StringFormat())
                {
                    switch (showValue)
                    {
                        case TextPosition.Left:
                            rectText.X = 0;
                            textFormat.Alignment = StringAlignment.Near;
                            break;

                        case TextPosition.Right:
                            rectText.X = this.Width - textSize.Width;
                            textFormat.Alignment = StringAlignment.Far;
                            break;

                        case TextPosition.Center:
                            rectText.X = (this.Width - textSize.Width) / 2;
                            textFormat.Alignment = StringAlignment.Center;
                            break;

                        case TextPosition.Sliding:
                            rectText.X = sliderWidth - textSize.Width;
                            textFormat.Alignment = StringAlignment.Center;
                            //Clean previous text surface
                            using (var brushClear = new SolidBrush(this.Parent.BackColor))
                            {
                                var rect = rectSlider;
                                rect.Y = rectText.Y;
                                rect.Height = rectText.Height;
                                graph.FillRectangle(brushClear, rect);
                            }
                            break;
                    }
                    //Painting
                    graph.FillRectangle(brushTextBack, rectText);
                    graph.DrawString(text, this.Font, brushText, rectText, textFormat);
                }
            }

            private void InitializeComponent()
            {
            this.SuspendLayout();
            // 
            // RJProgressBar
            // 
            this.Value = 50;
            this.ResumeLayout(false);

            }
        }
    }

    public sealed class SafeSerialClient : IDisposable
    {
        private readonly SerialPort _port;
        private readonly SemaphoreSlim _writeGate = new SemaphoreSlim(1, 1);
        private CancellationTokenSource _cts;
        private Task _rxTask;
        private Task _pollTask;

        public event Action<string> LineReceived;
        public event Action<Exception> SerialError;

        public SafeSerialClient(string portName, int baudRate = 115200)
        {
            _port = new SerialPort(portName, baudRate)
            {
                DataBits = 8,
                Parity = Parity.None,
                StopBits = StopBits.One,
                Handshake = Handshake.None,
                NewLine = "\r\n",
                ReadTimeout = 200,
                WriteTimeout = 200
            };
        }

        public void Start()
        {
            if (_port.IsOpen) return;

            _port.Open();
            _cts = new CancellationTokenSource();

            _rxTask = Task.Run(() => ReceiveLoop(_cts.Token), _cts.Token);
            _pollTask = Task.Run(() => PollLoop(_cts.Token), _cts.Token);
        }

        public async Task StopAsync()
        {
            if (_cts == null) return;

            _cts.Cancel();

            try { await Task.WhenAll(_rxTask, _pollTask).ConfigureAwait(false); }
            catch (OperationCanceledException) { }

            if (_port.IsOpen) _port.Close();
            _cts.Dispose();
            _cts = null;
        }

        public async Task SendLineAsync(string line, CancellationToken token = default)
        {
            await _writeGate.WaitAsync(token).ConfigureAwait(false);
            try
            {
                if (!_port.IsOpen) return;
                _port.WriteLine(line);
            }
            finally
            {
                _writeGate.Release();
            }
        }

        private async Task PollLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                // Example poll command
                await SendLineAsync("$1908ABCD", token).ConfigureAwait(false);
                await Task.Delay(200, token).ConfigureAwait(false);
            }
        }

        private void ReceiveLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var line = _port.ReadLine(); // blocking read on background thread
                    LineReceived?.Invoke(line);
                }
                catch (TimeoutException)
                {
                    // expected during idle periods
                }
                catch (Exception ex)
                {
                    SerialError?.Invoke(ex);
                }
            }
        }

        public void Dispose()
        {
            StopAsync().GetAwaiter().GetResult();
            _writeGate.Dispose();
            _port.Dispose();
        }
    }
