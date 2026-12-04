using OpenTK.Audio.OpenAL;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TractorControl
{
    public class TractorWrapper
    {
        private class TractorApi
        {
            public class CheckSum
            {
                string mCheckSum;
                public bool IsValid(ref string sentence)
                {
                    try
                    {
                        //if (!((sentence.Length >= 16) && ('$' == sentence[0])))
                        //{

                        //    return false;
                        //}
                        mCheckSum = sentence.Substring(sentence.Length - 2);
                        sentence = sentence.Substring(1, sentence.Length - 3);
                        String cs = GetChecksum(sentence);
                        if (mCheckSum == cs)
                        {
                            return true;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    return false;
                }
                public string GetChecksum(string sentence)
                {
                    // Loop through all chars to get a checksum
                    int Checksum = 0;
                    foreach (char character in sentence)
                    {
                        // Is this the first value for the checksum?
                        if (Checksum == 0)
                        {
                            // Yes. Set the checksum to the value
                            Checksum = Convert.ToByte(character);
                        }
                        else
                        {
                            // No. XOR the checksum with this character's value
                            Checksum = Checksum ^ Convert.ToByte(character);
                        }
                    }
                    return Checksum.ToString("X2");
                }
            }
            SerialPort port;
            readonly CheckSum mCRC = new CheckSum();
            public TractorApi(SerialPort p)
            {
                port = p;
                port.NewLine = "\r\n";
            }
            public bool SetIO(int bits)
            {
                string msg = "$1B," + bits.ToString("X4");
                string naa = mCRC.GetChecksum(msg.Substring(1));
                msg += naa;
                try
                {
                    if (port == null || !port.IsOpen)
                    {
                        throw null;
                    }
                    // Add protocoll message here
                    port.WriteLine(msg);
                    return true;
                }
                catch
                {
                    throw null;
                }
            }
            public bool SetStartMotor()
            {
                string msg = "$0C,1006E";
                try
                {
                    if (port == null || !port.IsOpen)
                    {
                        throw null;
                    }
                    // Add protocoll message here
                    port.WriteLine(msg);
                    return true;
                }
                catch
                {
                    throw null;
                }
            }
            public bool SetStopMotor()
            {
                string msg = "$0C,06F";
                try
                {
                    if (port == null || !port.IsOpen)
                    {
                        if (!port.IsOpen)
                        {
                            Console.WriteLine("Port is closed");
                            return false;
                        }
                        if (port == null)
                        {
                            Console.WriteLine("Port not selected");
                            return false;
                        }
                    }
                    // Add protocoll message here
                    port.WriteLine(msg);
                    return true;
                }
                catch (NullReferenceException ex)
                {
                    Console.WriteLine($"Null reference: {ex.Message}");
                    return false;
                }
                catch
                {
                    throw null;
                }
                finally { }
            }
            public bool SetFrequency(int frequency)
            {
                string msg = "$09," + frequency.ToString();
                string crc = mCRC.GetChecksum(msg.Substring(1));
                msg += crc;
                try
                {
                    if (port == null || !port.IsOpen)
                    {
                        throw null;
                    }
                    // Add protocoll message here
                    port.WriteLine(msg);
                    return true;
                }
                catch
                {
                    throw null;
                }
            }
            public bool SetProportionalValve(int opening)
            {
                string msg = "$20," + opening.ToString();
                string crc = mCRC.GetChecksum(msg.Substring(1));
                msg += crc;
                try
                {
                    if (port == null || !port.IsOpen)
                    {
                        throw null;
                    }
                    // Add protocoll message here
                    port.WriteLine(msg);
                    return true;
                }
                catch
                {
                    throw null;
                }
            }
            public bool SetClearFaults()
            {
                string msg = "$29,1F,01,0859";
                try
                {
                    if (port == null || !port.IsOpen)
                    {
                        throw null;
                    }
                    // Add protocoll message here
                    port.WriteLine(msg);
                    return true;
                }
                catch
                {
                    throw null;
                }
            }
            public bool SetPingDuration(int pingDuration)
            {
                string msg = "$14," + pingDuration.ToString();
                string crc = mCRC.GetChecksum(msg.Substring(1));
                msg += crc;
                try
                {
                    if (port == null || !port.IsOpen)
                    {
                        throw null;
                    }
                    // Add protocoll message here
                    port.WriteLine(msg);
                    return true;
                }
                catch
                {
                    throw null;
                }
            }
            public bool SetPingRefresh()
            {   // MUst be sent to the tractor on a regular basis to avoid the tractor to stop
                string msg = "$1212";
                string naa = mCRC.GetChecksum(msg.Substring(1));
                msg += naa;
                try
                {
                    if (port == null || !port.IsOpen)
                    {
                        throw null;
                    }
                    // Add protocoll message here
                    port.WriteLine(msg);
                    return true;
                }
                catch
                {
                    throw null;
                }
            }
            public bool GetRelayStatus()
            {   // USed to update the UI relay buttons
                string msg = "$1908";
                string naa = mCRC.GetChecksum(msg.Substring(1));
                msg += naa;
                try
                {
                    if (port == null || !port.IsOpen)
                    {
                        throw null;
                    }
                    // Add protocoll message here
                    port.WriteLine(msg);
                    return true;
                }
                catch
                {
                    throw null;
                }
            }
            public bool GetFrequencyStatus()
            {   
                string msg = "$0707";
                string naa = mCRC.GetChecksum(msg.Substring(1));
                msg += naa;
                try
                {
                    if (port == null || !port.IsOpen)
                    {
                        throw null;
                    }
                    // Add protocoll message here
                    port.WriteLine(msg);
                    return true;
                }
                catch
                {
                    throw null;
                }
            }
            public bool GetProportionalValveStatus()
            {
                string msg = "$1E74";
                string naa = mCRC.GetChecksum(msg.Substring(1));
                msg += naa;
                try
                {
                    if (port == null || !port.IsOpen)
                    {
                        throw null;
                    }
                    // Add protocoll message here
                    port.WriteLine(msg);
                    return true;
                }
                catch
                {
                    throw null;
                }
            }
        }
        readonly TractorApi tractorApi;
        readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
        private SerialPort mSerialPort;
        public TractorWrapper(SerialPort port)
        {
            mSerialPort = port;
            InitSerialPort();
            tractorApi = new TractorApi(mSerialPort);
        }
        public void InitSerialPort()
        {
            try
            {
                mSerialPort.DataBits = 8;
                mSerialPort.Parity = Parity.None;
                mSerialPort.StopBits = StopBits.One;
                mSerialPort.Handshake = Handshake.None;
                mSerialPort.NewLine = "\r\n";
                mSerialPort.BaudRate = 115200;
                mSerialPort.ReadTimeout = 50;
                //mSerialPort.DataReceived += SerialPort_DataReceived;
            }
            catch (Exception)
            {
            }

            try
            {
                mSerialPort.Open();
            }
            catch (Exception)
            {
            }
        }
        public async Task<bool?> SetIOAsync(int bits)
        {
            await _semaphore.WaitAsync();
            try
            {
                var result = await Task.Run(() => tractorApi?.SetIO(bits));
                return result;
            }
            catch (Exception)
            {
                return null;
            }
            finally { _semaphore.Release(); }
        }
        public async Task<bool?> SetStartMotorAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var result = await Task.Run(() => tractorApi.SetStartMotor());
                return result;
            }
            catch (Exception)
            {
                return null;
            }
            finally { _semaphore.Release(); }
        }
        public async Task<bool?> SetStopMotorAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var result = await Task.Run(() => tractorApi.SetStopMotor());
                return result;
            }
            catch (Exception)
            {
                return null;
            }
            finally { _semaphore.Release(); }
        }
        public async Task<bool?> SetFrequencyAsync(int frequency)
        {
            await _semaphore.WaitAsync();
            try
            {
                var result = await Task.Run(() => tractorApi.SetFrequency(frequency));
                return result;
            }
            catch (Exception)
            {
                return null;
            }
            finally { _semaphore.Release(); }
        }
        public async Task<bool?> SetProportionalValveAsync(int opening)
        {
            await _semaphore.WaitAsync();
            try
            {
                var result = await Task.Run(() => tractorApi.SetProportionalValve(opening));
                return result;
            }
            catch (Exception)
            {
                return null;
            }
            finally { _semaphore.Release(); }
        }
        public async Task<bool?> SetClearFaultsAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var result = await Task.Run(() => tractorApi.SetClearFaults());
                return result;
            }
            catch (Exception)
            {
                return null;
            }
            finally { _semaphore.Release(); }
        }
        public async Task<bool?> SetPingDurationAsync(int duration)
        {
            await _semaphore.WaitAsync();
            try
            {
                var result = await Task.Run(() => tractorApi.SetPingDuration(duration));
                return result;
            }
            catch (Exception)
            {
                return null;
            }
            finally { _semaphore.Release(); }
        }
        public async Task<bool?> SetPingRefreshAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var result = await Task.Run(() => tractorApi.SetPingRefresh());
                return result;
            }
            catch (Exception)
            {
                return null;
            }
            finally { _semaphore.Release(); }
        }
        public async Task<bool?> GetRelayStatusAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var result = await Task.Run(() => tractorApi.GetRelayStatus());
                return result;
            }
            catch (Exception)
            {
                return null;
            }
            finally { _semaphore.Release(); }
        }
        public async Task<bool?> GetFrequencyStatusAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var result = await Task.Run(() => tractorApi.GetFrequencyStatus());
                return result;
            }
            catch (Exception)
            {
                return null;
            }
            finally { _semaphore.Release(); }
        }
        public async Task<bool?> GetProportionalValveStatusAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var result = await Task.Run(() => tractorApi.GetProportionalValveStatus());
                return result;
            }
            catch (Exception)
            {
                return null;
            }
            finally { _semaphore.Release(); }
        }
    }
}
