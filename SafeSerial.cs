using System;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace TractorControl
{
    internal class SafeSerialClient : IDisposable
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
}