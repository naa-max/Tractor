using DevComponents.AdvTree;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TractorControl
{
    public class ApiPoller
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
        public event Action<string> OnRawMessage;
        public event Action<string> OnDebugMessage;
        // Task config
        public PollTaskConfig pingRefreshTaskConfig = new PollTaskConfig();
        public PollTaskConfig readSerialDataConfig = new PollTaskConfig();
        public PollTaskConfig relayStatusConfig = new PollTaskConfig();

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
        SerialPort serialPort;
        public ApiPoller(TractorWrapper api, SerialPort port)
        {
            tractorApi = api;
            serialPort = port;
            PollStatus = false;
            readSerialDataConfig.Delay = 50;
            Task.Run(() => PollAll());
        }

        private static readonly object lockObject = new object();
        public void LogMethodName(string info, [CallerMemberName] string methodName = "")
        {
            //System.Diagnostics.Debug.WriteLine($"Current Method Name: {methodName}" + " : " + info);
            System.Diagnostics.Debug.WriteLine($"{methodName}" + " : " + info);
        }
        public async Task RelayStatusTask(CancellationToken token)
        {
            relayStatusConfig.Delay = 5000;
            try
            {
                while (!token.IsCancellationRequested)
                {
                    if (relayStatusConfig.PollData)
                    {
                        token.ThrowIfCancellationRequested();
                        try
                        {
                            var reply = await tractorApi.GetRelayStatusAsync();
                            OnDebugMessage?.Invoke("Get relay status");
                        }
                        catch (System.TimeoutException)
                        {
                        }
                        catch (Exception)
                        {

                        }
                        await Task.Delay(relayStatusConfig.Delay, token);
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
        public async Task PingRefreshTask(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    if (pingRefreshTaskConfig.PollData)
                    {
                        token.ThrowIfCancellationRequested();
                        try
                        {
                            var reply = await tractorApi.SetPingRefreshAsync();
                            if (reply != null)
                            {
                                OnDebugMessage?.Invoke("Send ping refresh");
                            }
                            else
                            {
                                OnDebugMessage?.Invoke("Ping refresh failed");
                            }
                        }
                        catch (System.TimeoutException)
                        {
                            OnDebugMessage?.Invoke("Ping refresh timeout");
                        }
                        catch (Exception ex)
                        {
                            OnDebugMessage?.Invoke("Ping refresh exception: " + ex.Message);
                        }
                        await Task.Delay(pingRefreshTaskConfig.Delay, token);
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
        public async Task ReadSerialDataTask(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    if (readSerialDataConfig.PollData)
                    {
#if DEBUG
                        Random rdn = new Random();
                        int dc = rdn.Next(288, 309);
                        int current = rdn.Next(1, 18);

                        int power = dc * current / 10;

                        int op = rdn.Next(200 * 10000);
                        int ot = rdn.Next(120 * 1000);
                        int mp = rdn.Next(300 * 10000);
                        int wp = rdn.Next(300 * 10000);

                        int at = rdn.Next(99 * 1000);
                        int prop = rdn.Next(4095);
                        int freq = rdn.Next(50000);

                        int r80 = rdn.Next(2);
                        string debug = "F=" + freq.ToString() +",";

                        debug += "P=" + power.ToString();
                        debug += "," + "I=" + current.ToString();
                        debug += "," + "OP=" + op.ToString();
                        debug += "," + "OT=" + ot.ToString();
                        debug += "," + "MP=" + mp.ToString();
                        debug += "," + "WP=" + wp.ToString();
                        debug += "," + "DC=" + dc.ToString();
                        debug += "," + "AT=" + at.ToString();
                        debug += "," + "R80=" + r80.ToString();
                        debug += "," + "PROP=" + prop.ToString();


                        //AT=20,OT=15,OP=123,WP=E,MP=120,DC=100,PROP=55,R80=1";
                        OnRawMessage?.Invoke(debug);
                        await Task.Delay(3000, token);

#endif
                        token.ThrowIfCancellationRequested();
                        try
                        {
                            try
                            {
                                if (serialPort != null && serialPort.IsOpen)
                                {
                                    string message = serialPort.ReadLine();
                                    OnRawMessage?.Invoke(message);
                                    Console.WriteLine("Received: " + message);
                                }
                            }
                            catch (TimeoutException)
                            {
                                // Handle timeout if necessary
                            }
                            catch (InvalidOperationException)
                            {
                                // Port might be closed while reading
                                break;
                            }
                        }
                        catch (System.TimeoutException)
                        {
                        }
                        catch (Exception ex)
                        {
                            OnDebugMessage?.Invoke("Serial read exception: " + ex.Message);
                        }
                        await Task.Delay(readSerialDataConfig.Delay, token);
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
        public async Task PollAll()
        {
            Task t1 = PingRefreshTask(cts.Token);
            Task t2 = ReadSerialDataTask(cts.Token);
            Task t3 = RelayStatusTask(cts.Token);
            try
            {
                await Task.WhenAll(t1, t2, t3);
                //await Task.WhenAll(t1, t2, t3, t4, t5, t6, t7, t8, t9);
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
                LogMethodName("Finally, TRACTOR tasks completed = " + tasksCompleted.ToString());
                cts.Dispose();
            }
        }
    }
}
    
