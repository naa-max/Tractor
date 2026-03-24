using OpenTK.Audio.OpenAL;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TractorControl
{
    public class LoadCellApiPoller
    {
        public class PollTaskConfig
        {
            private int _delay = 2000;
            private bool _pollData = true;
            public int Delay
            {
                get => _delay;
                set
                {
                    lock (lockObject)
                    {
                        _delay = value;
                    }
                }
            }
            public bool PollData
            {
                get => _pollData;
                set
                {
                    lock (lockObject)
                    {
                        _pollData = value;
                    }
                }
            }
        }
        // Define the publisher events which the UI-thread can subscribe to
        public event Action<int, int> OnLoadCell;
        public event Action<string> OnDebugMessage;
        // Task config
        public PollTaskConfig anyTaskConfig = new PollTaskConfig();
        public PollTaskConfig loadCellConfig = new PollTaskConfig();
        readonly TractorWrapper tractorApi;
        readonly CancellationTokenSource cts = new CancellationTokenSource();
        public void CancelAll()
        {
            cts.Cancel();
        }
        public bool IsCancelled()
        {
            return cts.IsCancellationRequested;
        }

        public bool PollStatus
        { get; set; }

        int tasksCompleted = 0;
        readonly SerialPort serialPortLoadCell1;
        readonly SerialPort serialPortLoadCell2;

        public LoadCellApiPoller(TractorWrapper api, SerialPort port1, SerialPort port2)
        {
            tractorApi = api;
            serialPortLoadCell1 = port1;
            serialPortLoadCell2 = port2;
            serialPortLoadCell1.BaudRate = 9600;
            serialPortLoadCell2.BaudRate = 9600;
            serialPortLoadCell1.NewLine = "\r\n";
            serialPortLoadCell2.NewLine = "\r\n";
            serialPortLoadCell1.ReadTimeout = 200;
            serialPortLoadCell2.ReadTimeout = 200;
            PollStatus = false;
            loadCellConfig.Delay = 2000;
            Task.Run(() => PollAll());
        }

        private static readonly object lockObject = new object();

        public void LogMethodName(string info, [CallerMemberName] string methodName = "")
        {
            //System.Diagnostics.Debug.WriteLine($"Current Method Name: {methodName}" + " : " + info);
            System.Diagnostics.Debug.WriteLine($"{methodName}" + " : " + info);
        }
        public async Task PollAll()
        {
            Task t1 = LoadCellTask(cts.Token, serialPortLoadCell1, 1);
            Task t2 = LoadCellTask(cts.Token, serialPortLoadCell2, 2);

            try
            {
                await Task.WhenAll(t1, t2);
                //await Task.WhenAll(t1);
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("One or more tasks were cancelled.");
            }
            catch (AggregateException ex)
            {
                // WhenAll can throw AggregateException if multiple tasks fail/cancel
                ex.Handle(innerEx =>
                {
                    if (innerEx is TaskCanceledException)
                    {
                        Console.WriteLine("A task was cancelled within WhenAll.");
                        return true; // Mark as handled
                    }
                    return false; // Re-throw other exceptions
                });
            }
            finally
            {
                LogMethodName("finally, LOAD CELL task completed = " + tasksCompleted.ToString());
                cts.Dispose();
            }
        }
        public async Task LoadCellTask(CancellationToken token, SerialPort port, int loadCellNumber)
        {
            double kg = 0;
            if (port == null)
            {
                OnDebugMessage("Serialport for loadcell " + loadCellNumber.ToString() + " is null");
            }
            if (port?.IsOpen == false)
            {
                OnDebugMessage("Serialport for loadcell " + loadCellNumber.ToString() + " is closed");
            }
            IFormatProvider format = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                while (!token.IsCancellationRequested)
                {
                    if (loadCellConfig.PollData && port != null && port.IsOpen)
                    {
                        token.ThrowIfCancellationRequested();
                        try
                        {
                            string garbage = port.ReadExisting();
                            port.WriteLine("L");
                            string val = port.ReadLine();
                            string[] words = val.Split('=');
                            if (words.Length == 2)
                            {
                                if (words[1] == "ERR")
                                {
                                    OnDebugMessage("Loadcell :" + loadCellNumber.ToString() + " ERR");
                                }
                                else
                                {
                                    try
                                    {
                                       kg = double.Parse(words[1], format);
                                       OnLoadCell((int)kg, loadCellNumber);
                                    }
                                    catch (Exception)
                                    {
                                       OnDebugMessage("PARSE ERR Loadcell: " + loadCellNumber.ToString() + words[1]);
                                    }
                                }
                            }
                        }
                        catch (System.TimeoutException)
                        {
                        }
                        catch (Exception)
                        {
                        }
                        await Task.Delay(loadCellConfig.Delay, token);
                    }

                    if ( (port == null) || ( port != null && port.IsOpen == false) )
                    {
                        await Task.Delay(1000, token);  // Just idle the task
                    }
                    token.ThrowIfCancellationRequested();
                }
            }
            catch (OperationCanceledException)
            {
                LogMethodName("OperationCanceledException");
                throw;
            }
            finally
            {
                LogMethodName("Finally");
                //tasksCompleted++;
            }
        }
    }
}