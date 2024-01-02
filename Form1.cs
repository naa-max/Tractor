using System;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Reflection;
using System.IO;
using System.IO.Ports;
using System.Collections.Specialized;
using System.Configuration;

namespace TractorControl
{

    public partial class Form1 : Form
    {
       
        Communication.Transceiver mTranceiver;
        Communication.CheckSum mCRC;
        DataLogger mDataLogger = new DataLogger();

        bool mConnected = false;
        int mPollPeriod = 100;
       
        // Variables for communication with front tractor
        // string mFrontTractorIPaddress = "127.0.0.1";
        string mFrontTractorIPaddress = "192.168.0.50";
        bool mConnectionFrontTractor = false;
        bool mConnectionRearTractor = false;

        // A command is sent to the server (TS7500) over the "client" port and a reply is sent to the same port
        // The server (TS7500) will periodically send status and debug information on the "server" port
        
        int UDP_PORT_CLIENT = 11000;
        int UDP_PORT_SERVER = 11001;

        Socket mSocketFrontTractor;
        Thread mFrontTractorClient;
        bool mDataOverEthernet = false;

        //DCDC system handling
        bool mUpdateIO = true;
        ThreadReduceMotorFrequencyBeforeIO mReduceMotorFrequencyBeforeIOThread;

        Thread mServer;

        Thread mLoadCell_1;
        Thread mLoadCell_2;

        #region LOADCELL
        void PollLoadCell(SerialPort port, string portName, int ch, int sampleRateHz)
        {
            port.NewLine = "\r\n";
            port.BaudRate = 9600;
            //  port.PortName = Properties.Settings.Default.SerialPortLoadCell1;
            port.PortName = portName;
            port.ReadTimeout = 200;
            int msPollPeriod = 1000/sampleRateHz;
        
            if ( port.PortName == null)
            {
                MessageBox.Show("serialPortLoadCell.PortName==" + portName + " == null");
                return;
            }
            string xx = port.PortName;
            bool nn = SerialPort.GetPortNames().Any(x => x == xx);
            if ( nn == false)
            {
                MessageBox.Show("Port " + xx + " not available");
            }
        
            port.Open();
            float kgf = 0.0f;
            IFormatProvider format = System.Globalization.CultureInfo.InvariantCulture;
            while (true)
            {
                try
                {
                    string garbage = port.ReadExisting();
                    port.WriteLine("L");         
               //     Thread.Sleep(2000);  // removed 21.6 

                    string val = port.ReadLine();
                    string[] words = val.Split('=');
                    if (words.Length == 2)
                    {
                        SendToTerm2(words[1]);
                        Thread.Sleep(msPollPeriod);
                        if (words[1] == "ERR")
                        {
#if DEBUG
                            SendToTerm2("ERR");
#endif
                        }
                        else
                        {
                            try
                            {
                                kgf = float.Parse(words[1], format);
                                {
                                    LoadCellData(ch, (int)kgf, DateTime.Now);
#if DEBUG
                                    SendToTerm2(val);
#endif
                                }

                            }
                            catch
                            {
#if DEBUG
                                SendToTerm2(val + " PARSE ERR LC1");
#endif
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    SendToTerm2("Exception : " + e.ToString());
                }
            }
        }
        private void LoadCellData(int ch, int val, DateTime nn)
        {
            if (this.InvokeRequired)
            {
                try
                {
                    // CurrentCallback d = new CurrentCallback(Current);
                    this.Invoke(new Action<int, int, DateTime>(this.LoadCellData), ch, val, nn);
                }
                catch
                { }
            }
            else
            {
                string strCh = "LOADCELL";           
                if (ch >= 1 && ch <= 2)
                {
                    strCh += ch.ToString();
                    plot1.Channels[strCh].AddXY(nn, (double)val);
                    if (ch==1)
                    {
                        textBoxLoadCell1.Text = val.ToString();
                    }
                    else
                    if (ch == 2)
                    {
                        textBoxLoadCell2.Text = val.ToString();
                    }
                    mDataLogger.SaveLogData("LOADCELL" + ch.ToString(), val.ToString());

                }
            }
        }
        void ToSerial(string msg, SerialPort port)
        {
            msg += "\r";
            if (port.IsOpen)
            {
                try
                {
                    port.Write(msg);
                }
                catch (Exception ex)
                {

                }
            }
        }
        void ReadLoadCellData(SerialPort port)
        {
            try
            {
                DateTime naa = DateTime.Now;
                //L	X{0..1000}	L=xxx or L=ERR	Gives load in kg or sensor error message.

                //Random rnd = new Random();
                //int val = rnd.Next(2000);
                //OnLoadCell(val);

                string rcv = port.ReadLine();

                // Check if it is a name value par with L=<number> or L=ERR
                string[] words = rcv.Split('=');
                int kg = 0;
                float kgf = 0.0f;
                IFormatProvider nn = System.Globalization.CultureInfo.InvariantCulture;


                if (words.Length == 2)
                {
                    if (words[1] == "ERR")
                    {
                        //             OnLoadCell(-1);
                    }
                    else
                    try
                    {
                        kgf = float.Parse(words[1], nn);
                        {
                            // OnLoadCell(kg);
                            LoadCellData(1, (int)kgf, DateTime.Now);

                        }
                    }
                    catch
                    {

                    }
                }
            }
            catch (FormatException f)
            { }
            catch (ArgumentException e)
            { }
            catch 
            {

            }

        }

        #endregion
        #region UDP_CODE
        public void StartUDP()
        {
            mServer = new Thread(ReceiveNonePolledData);
            mServer.Start();
        }
        void TestNAA_UDP(string msg)
        {
            UdpClient udpCLient = new UdpClient();
            Byte[] sendBytes = Encoding.ASCII.GetBytes(msg);
            try
            {
                udpCLient.Send(sendBytes, sendBytes.Length, "192.168.0.50", 11000);
            }
            catch (Exception e)
            {

            }
        }
        private void SendOverUDP(string msg)
        {
            //TestNAA_UDP(msg);
            //return;


            // FUngerer i TestUDPCode
            Byte[] sendBytes = Encoding.ASCII.GetBytes(msg);
            var client = new UdpClient(11000);
            client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            client.Client.ReceiveTimeout = 1000;
            try
            {
                IPEndPoint ep = new IPEndPoint(IPAddress.Parse("192.168.0.50"), 11000); // endpoint where server is listening

                client.Connect(ep);
                client.Send(sendBytes, sendBytes.Length);
                // We skip waiting for the response as this is sent from the "client" side of TS7500
                
                                IPEndPoint RemoteIpEndPoint = new IPEndPoint(IPAddress.Any, 0);
                                Byte[] receiveBytes = client.Receive(ref RemoteIpEndPoint);
                                string returnData = Encoding.ASCII.GetString(receiveBytes);

                                DecodeServerDATA(returnData.ToString());

                                Console.WriteLine("TS7500 - ACK: " + returnData.ToString());
                
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            finally
            {
                client.Close();
            }
        }

        private void SendOverUDP(string ipAddress, string msg)
        {
            if (mDataOverEthernet == false)
            {
                return;
            }
            SendOverUDP(msg + "\r\n");  // NB!
        }

        /*
                private void TestReceive()
                {
                    //Creates a UdpClient for reading incoming data.
                    UdpClient receivingUdpClient = new UdpClient(11001);

                    //Creates an IPEndPoint to record the IP Address and port number of the sender.
                    // The IPEndPoint will allow you to read datagrams sent from any source.
                    IPEndPoint RemoteIpEndPoint = new IPEndPoint(IPAddress.Any, 0);

                    while (true)
                    {
                        try
                        {
                            // Blocks until a message returns on this socket from a remote host.
                            Byte[] receiveBytes = receivingUdpClient.Receive(ref RemoteIpEndPoint);
                            string reply = Encoding.ASCII.GetString(receiveBytes);
                            DecodeServerDATA(reply);
                           // Console.WriteLine("This is the message you received " + returnData.ToString());
                           // Console.WriteLine("This message was sent from " + RemoteIpEndPoint.Address.ToString() +
                           //                " on their port number " + RemoteIpEndPoint.Port.ToString());
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.ToString());
                        }
                    }
                }
          */
        private void ReceiveNonePolledData()        
        {
            Console.WriteLine("ReceiveNonePolledData()");
            //Creates a UdpClient for reading incoming data.
            UdpClient client = null;
            try
            {
                client = new UdpClient();
                //  Console.Beep(500, 1000);
            }
            catch (SocketException e)
            {
                Console.Beep(100, 1000);
                MessageBox.Show(e.ToString());
                DecodeServerDATA(e.ToString());
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
            
            client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            IPEndPoint localpt = new IPEndPoint(IPAddress.Any, UDP_PORT_SERVER);
            client.Client.Bind(localpt);

            Random rnd = new Random();
            while (true)
            {
                try
                {
                    int freq = rnd.Next(1000) + 200;
                    freq = 1000;
               //     Console.Beep(freq, 500);
                    IPEndPoint RemoteIpEndPoint = new IPEndPoint(IPAddress.Any, 0);
                    // Blocks until a message returns on this socket from a remote host.

                    toolStripStatusLabel2.Text = "Receiving";
                    Byte[] receiveBytes = client.Receive(ref RemoteIpEndPoint);
                    string reply = Encoding.ASCII.GetString(receiveBytes);
                    Console.Beep(freq+500, 1500);

                    //       toolStripStatusLabel3.Text = freq.ToString();
                    //Console.WriteLine(reply);   
                    toolStripStatusLabel2.Text = "RX="+ reply;
                    DecodeServerDATA(reply);

                    //     Console.WriteLine("TS7500 - STATUS: (IP={0}, Port={1}, Data= {2})", RemoteIpEndPoint.Address.ToString(),
                    //         RemoteIpEndPoint.Port.ToString(), reply.ToString());
                }
                
                catch (Exception e)
                {
                    Console.Beep(200, 2000);
                    Console.WriteLine(e.ToString());
                }
                finally
                {
                    //           receivingUdpClient.Close();
                }
            }
        }

        #endregion
        public class ThreadReduceMotorFrequencyBeforeIO
        {
            private UpdateIOCallback ioCallback;
            private SetFrequencyCallback frequencyCallback;
            private EnableButtonCallback enableCallback;

            private int mOldFrequency;
            private int mNewFrequency;
            private int mDelayDuringFrequencyReduction;
            private int mDelayAfterFrequencyReduction;
          
            public ThreadReduceMotorFrequencyBeforeIO(UpdateIOCallback io, SetFrequencyCallback freq, EnableButtonCallback eb, int oldF, int newF, int delay1, int delay2)
            {         
                ioCallback = io;
                frequencyCallback = freq;
                enableCallback = eb;
                mOldFrequency = oldF;
                mNewFrequency = newF;
                mDelayDuringFrequencyReduction = delay1;
                mDelayAfterFrequencyReduction = delay2;
                
            }
           public void ThreadProc()
           {
               // Reduce frequency
                frequencyCallback(mNewFrequency);
                Thread.Sleep(mDelayDuringFrequencyReduction);
                // Execute the "delayed" button pressed (example; DIFF_LOCK either ON or OFF)
                if (ioCallback != null)
                {
                    ioCallback();
                }
                // Wait
                Thread.Sleep(mDelayAfterFrequencyReduction);
                // Restore to the previuos frequency
                frequencyCallback(mOldFrequency);
                // Enable the button again
                enableCallback();
            }
        }
        public delegate void UpdateIOCallback();
        public delegate void SetFrequencyCallback(int freq);
        public delegate void EnableButtonCallback();
        public delegate void TerminalCallback(string xx);

        // Variables for communication with rear tractor
        string mRearTractorIPaddress = "";
 
        // Variables for communication with winch
        Socket mSocketWinch;
        string mWinchIPAddress = "192.168.2.1";
        int WINCH_UDP_PORT_RECEIVE = 5006;
        int WINCH_UDP_PORT_SEND = 6010;
        Thread mWinchClient;

        DateTime mPrevDateTime =  DateTime.Now;

        string strHydraulicBlock = "System has new version of hydraulic block";

     
        const int MASK_HIGHGEAR             = 0x0001;
        const int MASK_FRONT_BACKWARD       = 0x0002;
        const int MASK_REAR_BACKWARD        = 0x0004;
        const int MASK_EXPAND_FRONTWHEELS   = 0x0008;
        const int MASK_EXPAND_BACKWHEELS    = 0x0010;
        const int MASK_DIFF_LOCK            = 0x0020;
        const int MASK_IO0_6                = 0x0040;
        const int MASK_IO0_7                = 0x0080;
        const int MASK_FRONT_FORWARD        = 0x0100;
        const int MASK_REAR_FORWARD         = 0x0200;
        const int MASK_RETURN_LINE          = 0x0400;





        #region DELEGATES
        delegate void StringArgReturningVoidDelegate(string text);
        delegate void SendToTerm2CallBack(string text);
        private void SendToTerm2(string text)
        {
            if (this.terminal2.InvokeRequired)
            {
                try
                {
                    SendToTerm2CallBack d = new SendToTerm2CallBack(SendToTerm2);
                    this.Invoke(d, new object[] { text });
                }
                catch
                { }

            }
            else
            {
                terminal2.Text += text;



            }
        }

        delegate void SetTextCallback(string text);

        delegate void SetValveCallback(string text);
        private void SetValve(string text)
        {
            if (this.progressBarValve.InvokeRequired)
            {
                try
                {
                    SetValveCallback d = new SetValveCallback(SetValve);
                    this.Invoke(d, new object[] { text });
                }
                catch
                { }

            }
            else
            {
                this.progressBarValve.Text = text;
            }
        }
        delegate void SetOilTemperatureCallback(string text);
        private void SetOilTemperature(string text)
        {
            if (this.textBoxOilTemp.InvokeRequired)
            {
                try
                {
                    SetOilTemperatureCallback d = new SetOilTemperatureCallback(SetOilTemperature);
                    this.Invoke(d, new object[] { text });
                }
                catch
                { }

            }
            else
            {
                this.textBoxOilTemp.Text = text;
            }
        }
        delegate void SetCPUTemperatureCallback(string text);
        private void SetCPUTemperature(string text)
        {
            if (this.textBoxCPUTemp.InvokeRequired)
            {
                try
                {
                    SetCPUTemperatureCallback d = new SetCPUTemperatureCallback(SetCPUTemperature);
                    this.Invoke(d, new object[] { text });
                }
                catch { }
            }
            else
            {
                this.textBoxCPUTemp.Text = text;
            }
        }
        delegate void SetWheelPressureCallback(string text);
        private void SetWheelPressure(string text)
        {
            if (this.textBoxWheelPressure.InvokeRequired)
            {
                SetWheelPressureCallback d = new SetWheelPressureCallback(SetWheelPressure);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.textBoxWheelPressure.Text = text;
            }
        }
        delegate void SetOilPressureCallback(string text);
        private void SetOilPressure(string text)
        {
            try
            {
                if (this.textBoxOilPressure.InvokeRequired)
                {
                    SetOilPressureCallback d = new SetOilPressureCallback(SetOilPressure);
                    this.Invoke(d, new object[] { text });
                }
                else
                {
                    this.textBoxOilPressure.Text = text;
                }
            }
            catch { }
        }
        delegate void SetMovementPressureCallback(string text);
        private void SetMovementPressure(string text)
        {
            if (this.textBoxMovementPressure.InvokeRequired)
            {
                SetMovementPressureCallback d = new SetMovementPressureCallback(SetMovementPressure);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.textBoxMovementPressure.Text = text;
            }
        }
        delegate void SetDcBusCallback(string text);
        private void SetDcBus(string text)
        {
            if (this.textBoxDcBus.InvokeRequired)
            {
                SetDcBusCallback d = new SetDcBusCallback(SetDcBus);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.textBoxDcBus.Text = text;
            }
        }
        delegate void SetCurrentCallback(string text);
        private void SetCurrent(string text)
        {
            if (this.textBoxCurrent.InvokeRequired)
            {
                SetCurrentCallback d = new SetCurrentCallback(SetCurrent);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.textBoxCurrent.Text = text;
            }
        }
        delegate void SetPowerCallback(string text);
        private void SetPower(string text)
        {
            if (this.textBoxPower.InvokeRequired)
            {
                SetPowerCallback d = new SetPowerCallback(SetPower);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                this.textBoxPower.Text = text;
            }
        }
        delegate void SetFrequencyProgressBarCallback(string text, int value);
        private void SetFreqencyProgressBar(string text, int value)
        {
            try
            {
                if (this.progressBarFrequency.InvokeRequired)
                {
                    SetFrequencyProgressBarCallback d = new SetFrequencyProgressBarCallback(SetFreqencyProgressBar);
                    this.Invoke(d, new object[] { text, value });
                }
                else
                {
                    this.progressBarFrequency.Text = text;
                    this.progressBarFrequency.Value = value;
                }
            }
            catch { }
        }
        delegate void SetValveProgressBarCallback(string text, int value);
        private void SetValveProgressBar(string text, int value)
        {
            try
            {
                if (this.progressBarValve.InvokeRequired)
                {
                    SetValveProgressBarCallback d = new SetValveProgressBarCallback(SetValveProgressBar);
                    this.Invoke(d, new object[] { text, value });
                }
                else
                {
                    this.progressBarValve.Text = text;
                    this.progressBarValve.Value = value;
                }
            }
            catch
            {

            }
        }

        delegate void SetIOCallback(string text, uint value);
        private void SetIO(string text, uint value)
        {
            try
            {
                bool invokeRequired = checkBoxFrontBackward.InvokeRequired || checkBoxFrontForward.InvokeRequired ||
                                      checkBoxRearBackward.InvokeRequired || checkBoxRearForward.InvokeRequired ||
                                      checkBoxDiffLock.InvokeRequired || checkBoxExpandBackWheels.InvokeRequired || checkBoxExpandFrontWheels.InvokeRequired;
                if (invokeRequired)
                {
                    SetIOCallback d = new SetIOCallback(SetIO);
                    this.Invoke(d, new object[] { text, value });
                }
                else
                {
                    if ( mUpdateIO == false)
                    {
                        return;
                    }

                    if (checkBoxNewHydraulicBlock.Checked)
                    {
                        UpdateIONewHydraulicBlock(value);
                    }
                    else
                    {
                        UpdateIOOldHydraulicBlock(value);
                    }
                }
            }
            catch
            {

            }
        }


        delegate void SetWinchCallback(string text, uint value);
        private void SetWinch(string text, uint value)
        {
            try
            {
            //    bool invokeRequired = labelTestMacArtney.InvokeRequired;
                //if (invokeRequired)
                //{
                //    SetWinchCallback d = new SetWinchCallback(SetWinch);
                //    this.Invoke(d, new object[] { text, value });
                //}
                //else
                {
      //              labelTestMacArtney.Text = text;
                }
            }
            catch
            {

            }
        }


        #endregion

        #region DCDC_STATE




        #endregion

        private void AboutText()
        {
            try
            {
 

                //string str = String.Format("Hello {userName}. Today is {date}.");

               // this.Size = this.BackgroundImage.Size;
                Assembly asm = Assembly.GetExecutingAssembly();
                FileInfo fi = new FileInfo(asm.Location);
                //Console.WriteLine(fi.CreationTime);
                //Console.WriteLine(fi.LastWriteTime);

               // labelBuildDateClient.Text = "Builded " + fi.LastWriteTime.ToString();
                String copyright = ((AssemblyCopyrightAttribute)AssemblyCopyrightAttribute.GetCustomAttribute(asm, typeof(AssemblyCopyrightAttribute))).Copyright;
                String company = ((AssemblyCompanyAttribute)AssemblyCompanyAttribute.GetCustomAttribute(asm, typeof(AssemblyCompanyAttribute))).Company;
              //  labelCopyright.Text = copyright + " " + company;
                String version = asm.GetName().Version.ToString();
                String[] ver = version.Split('.');
                labelVersionClient.Text = "Client info: " + ((4 == ver.Length) ? (ver[0] + "." + ver[1] + "." + ver[2] + "." + ver[3]) : version) + ", build time is " + fi.LastWriteTime.ToString();
            }
            catch { }
        }

#region UDP_MCARTNEY_12KMWINCH
        void InitUDP()
        {
            try
            {
                //// Front tractor
                mSocketFrontTractor = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                mSocketFrontTractor.EnableBroadcast = true;
                mSocketFrontTractor.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                // Burde vel hatt System.Net.IPAddress.Parse(mFrontTractorIPaddress) og ikkje .Any her??
                mSocketFrontTractor.Bind(new IPEndPoint(IPAddress.Any, UDP_PORT_CLIENT));


                // Winch from MacArtney
                //mSocketWinch = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                //mSocketWinch.EnableBroadcast = true;
                //mSocketWinch.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                //// Burde vel hatt System.Net.IPAddress.Parse(mFrontTractorIPaddress) og ikkje .Any her??
                //mSocketWinch.Bind(new IPEndPoint(IPAddress.Any, WINCH_UDP_PORT_RECEIVE));
                //IPEndPoint naa = new IPEndPoint(IPAddress.Any, WINCH_UDP_PORT_RECEIVE);
                //mSocketWinch.Bind(naa);


            }
            catch
            {

            }

        }
        private void UDPWinch()
        {
            {
                UdpClient naa = new UdpClient(6010);
                IPEndPoint point1 = new IPEndPoint(IPAddress.Any, 0);
                naa.Connect(mWinchIPAddress, 6010);

                while (true)
                {
                    string msg = "$KTN,123.45,567.89*55\r\n";
                    //     string msg = "$KTN,123.45,567.89*55";
                    //string crc = mCRC.GetChecksum(msg);
                    //msg += "*" + crc;
                    //msg += "\r\n";





                    Byte[] sendBytes = Encoding.ASCII.GetBytes(msg);
                    naa.Send(sendBytes, sendBytes.Length);



                    Byte[] receiveBytes = naa.Receive(ref point1);
                    Thread.Sleep(1000);
                    string returnData = Encoding.ASCII.GetString(receiveBytes);


                }
                naa.Close();

            }




            byte[] txData = Encoding.ASCII.GetBytes("Ping");
            byte[] rxData = new byte[1000];
            //EndPoint ipEndPoint = new IPEndPoint(IPAddress.Broadcast, WINCH_UDP_PORT_RECEIVE);
            EndPoint ipEndPoint = new IPEndPoint(System.Net.IPAddress.Parse(mWinchIPAddress), WINCH_UDP_PORT_RECEIVE);
            //EndPoint ipEndPoint = new IPEndPoint(System.Net.IPAddress.Parse(mWinchIPAddress), 6010);

            // mSocketFrontTractor.SendTo(txData, txData.Length, SocketFlags.None, ipEndPoint);


            SetWinch("Waiting for winch data", 0);
            while (true)
            {
                //int loadcell_1 = 123;
                //int loadcell_2 = 456;
                //// “$KTN,xxxxx,XXXXX*HHDA”
                //string msg = "KTN." + loadcell_1.ToString() + "," + loadcell_2.ToString();
                //string crc = mCRC.GetChecksum(msg);
                //msg += "*" + crc;
                //SendOverUDP(mWinchIPaddress, msg);

                Thread.Sleep(10);
                try
                {
                    // mSocket.SendTo(txData, txData.Length, SocketFlags.None, ipEndPoint);
                    int received = mSocketWinch.ReceiveFrom(rxData, ref ipEndPoint);
                    if (received > 0)
                    {
                        string winchData = Encoding.ASCII.GetString(rxData, 0, received);
                        // UpdateTerm2(naa);
                        SetWinch(winchData, 0);
                        SendToTerm2(winchData);
                    }
                }
                catch
                {

                }
                Thread.Sleep(30);
            }
        }
        #endregion

        void UpdateTerm2(string text)
        {
            if (this.terminal2.InvokeRequired)
            {
                StringArgReturningVoidDelegate d = new StringArgReturningVoidDelegate(UpdateTerm2);
                this.Invoke(d, new object[] { text });
            }
            else
            {
                if ((terminal2.TextLength + text.Length) >= terminal2.MaxLength)
                {
                    terminal2.Text = "";
                }
                terminal2.Text += text.ToString() + "\n";

                terminal2.SelectionStart = terminal2.TextLength - 1;
                terminal2.ScrollToCaret();
            }

        }
       
        void OnDestroy() { CleanUp(); }
        void OnDisable() { CleanUp(); }
        // be certain to catch ALL possibilities of exit in your environment,
        // or else the thread will typically live on beyond the app quitting.

        void CleanUp()
        {
            if (mServer != null)
            { 
               mServer.Abort();
               mServer = null;
            }
            if (mFrontTractorClient != null)
            {
                mFrontTractorClient.Abort();
                //   mUdpListener.Join(5000);
                mFrontTractorClient = null;
            }
            if (mWinchClient != null)
            {
                mWinchClient.Abort();
                mWinchClient = null;
            }
            //if (mUdpClient != null)
            //{
            //    mUdpClient.Close();
            //    1 = null;
            //}
        }

    
        public Form1()
        {
            InitializeComponent();

            string sAttr;

            // Read a particular key from the config file 
            sAttr = ConfigurationManager.AppSettings.Get("Key0");
            Console.WriteLine("The value of Key0: " + sAttr);

            // Read all the keys from the config file
            NameValueCollection sAll;
            sAll = ConfigurationManager.AppSettings;

            foreach (string s in sAll.AllKeys)
                Console.WriteLine("Key: " + s + " Value: " + sAll.Get(s));
         

            ConfigPlots();

            mCRC = new Communication.CheckSum();
            //string tt = "$1B,025D";
            //bool naa1 = mCRC.IsValid(ref tt);
            //tt = "$1B,02";
            //naa1 = mCRC.IsValid(ref tt);

            //tt = "$1B,025D";
            //tt = tt.Substring(1, tt.Length - 3);
            //string naa = mCRC.GetChecksum(tt);

            //timer1.Start();
            toolStripStatusLabel2.Text = "";
            toolStripStatusLabel3.Text = "";
            toolStripStatusLabel4.Text = "";
            splitContainer3.SplitterDistance = Properties.Settings.Default.VerticalSplitterDistance;
            AboutText();
            Init();
            
            ConfigGUI();
            if (mDataOverEthernet)
            {
                StartUDP();
            }
       //     mServerClient = new Communication.UDPServerClient(this);
        //    mServerClient.StartUDP();
        }

        void SafeToTerminal(string s)
        {
            bool invokeRequired = this.InvokeRequired;
            if (invokeRequired)
            {
                try
                {
                    TerminalCallback d = new TerminalCallback(SafeToTerminal);
                    this.Invoke(d);
                }
                catch
                { }
            }
            else
            {
                ToTerminal(s);
            }
        }
        #region DCDC
        void EnableAllButtons()
        {
            bool invokeRequired = checkBoxFrontBackward.InvokeRequired || checkBoxFrontForward.InvokeRequired ||
                                     checkBoxRearBackward.InvokeRequired || checkBoxRearForward.InvokeRequired ||
                                     checkBoxDiffLock.InvokeRequired || checkBoxExpandBackWheels.InvokeRequired ||
                                     checkBoxExpandFrontWheels.InvokeRequired || checkBoxHighGear.InvokeRequired;
            if (invokeRequired)
    
            {
                try
                {
                    EnableButtonCallback d = new EnableButtonCallback(EnableAllButtons);
                    this.Invoke(d);
                }
                catch
                { }

            }
            else
            {
                mUpdateIO = true;

                checkBoxDiffLock.Enabled = true;
                checkBoxFrontBackward.Enabled = true;
                checkBoxFrontForward.Enabled = true;
                checkBoxRearBackward.Enabled = true;
                checkBoxRearForward.Enabled = true;
                checkBoxHighGear.Enabled = true;
                checkBoxExpandBackWheels.Enabled = true;
                checkBoxExpandFrontWheels.Enabled = true;
            }



        }
        void IODelayStateMachine(bool start, int oldFreq, int newFreq, int delay1, int delay2)
        {
            // Purpose is to delay the execution of a set of commands after activating or deactivating a IO button
            // A new thread is started with the actual function to be executed 
            if (start)
            {
                if (mReduceMotorFrequencyBeforeIOThread !=null)
                {
                  //  mDiffLockThread.Abort("Information from Main.");
                    // Wait for the thread to terminate.
                 //   mDiffLockThread.Join();
                }
                // 
                mReduceMotorFrequencyBeforeIOThread = new ThreadReduceMotorFrequencyBeforeIO(new UpdateIOCallback(SendIO), new SetFrequencyCallback(SetFrequency), new EnableButtonCallback(EnableAllButtons), oldFreq, newFreq,delay1,delay2);
                Thread t = new Thread(new ThreadStart(mReduceMotorFrequencyBeforeIOThread.ThreadProc));
                t.Start();
            }
            else
            {
                if (mReduceMotorFrequencyBeforeIOThread != null)
                {
                }
            }   
        }
        #endregion


        void ConfigGUI()
        {
            if (!checkBoxNewHydraulicBlock.Checked)
            {
                //this.tableLayoutPanel2.Controls.Remove(this.checkBoxRearBackward);
                //this.tableLayoutPanel2.Controls.Remove(this.checkBoxRearForward);

            }
        }
        void Init()
        {
            // Modify button text in case old hydraulic block is choosen
            checkBoxNewHydraulicBlock.Checked = Properties.Settings.Default.NewHydraulicBlock;
            if (checkBoxNewHydraulicBlock.Checked)
            {
                toolStripStatusLabel2.Text = strHydraulicBlock;
                toolStripStatusLabel2.ForeColor = Color.Red;
            }
            else
            {
                checkBoxFrontBackward.Text = "Backward";
                checkBoxFrontForward.Text = "Forward";

                checkBoxRearBackward.Text = "Back wheel drive";
                checkBoxRearForward.Text = "Forward wheel drive";

                checkBoxExpandBackWheels.Text = "Expand back wheels";
                checkBoxExpandFrontWheels.Text = "Expand front wheels";

                checkBoxFrontForward.Enabled = false;
                checkBoxFrontBackward.Enabled = false;
            }

            checkBoxFrontTractorUDPEnabled.Checked = Properties.Settings.Default.UseUDP;
            mDataOverEthernet = Properties.Settings.Default.UseUDP;
        }
        #region INITLABELS

        #endregion

        private void buttonItem1_DoubleClick(object sender, EventArgs e)
        {

        }

        
        public static string[] GetValues()
        {
            string[] ports = (string[])System.IO.Ports.SerialPort.GetPortNames().Clone();
            Array.Sort(ports);
            return ports;
        }

        private void comboBoxSerialPort_SelectedIndexChanged(object sender, EventArgs e)
        {
            string port = comboBoxSerialPort.SelectedItem.ToString();
            Diverse.Me.Settings.Default.ComPort.ComPort = port;
            Diverse.Me.Settings.Save();
        }

        private void comboBoxSerialPort_DropDown(object sender, EventArgs e)
        {
            string[] ports = GetValues();
            comboBoxSerialPort.Items.Clear();
            foreach (string xx in ports)
            {
                if (comboBoxSerialPort.SelectedItem != null && xx != comboBoxSerialPort.SelectedItem.ToString())
                {
                    comboBoxSerialPort.Items.Add(xx);
                }
                else
                if (comboBoxSerialPort.SelectedItem == null)
                {
                    comboBoxSerialPort.Items.Add(xx);
                }
            }
        }

        private bool SetConnectState2()
        {
            //checkBoxOnline.Checked = false;
            toolTip1.SetToolTip(checkBoxOnline, "The Serial Port is not configured to a valid COM port");
            string[] ports = GetValues();
            if ((null != ports) && (ports.Length > 0))
            {
                foreach (var port in ports)
                {
                    if (Diverse.Me.Settings.Default.ComPort.ComPort.Equals(port, StringComparison.OrdinalIgnoreCase))
                    {
                        //comboBoxSerialPort. = port;
                        //checkBoxOnline.Checked = true;
                        if (null != mTranceiver)
                        {
                            // toolTip1.SetToolTip(checkBoxOnline,"Click to disconnect");

                        }
                        else
                        {
                            // toolTip1.SetToolTip(checkBoxOnline, "Click to connect");
                        }
                        return true;
                    }
                }
            }
            return false;
        }
        void mTractor_Completed(object sender, EventArgs e)
        {

        }
        void mTractor_Cancelled(object sender, EventArgs e)
        {
            if ((null != mTranceiver) && mTranceiver.IsDone)
            {
                ResetCtrls();
            }
        }


        #region PLOTS
        double SpanXaxis()
        {
            // int val = Properties.Settings.Default.XSpan;
            return (double)PlotSpan.Value / 1400.0;
        }
        void ConfigPlots()
        {

            plot1.XAxes[0].ScaleDisplay.TextFormatting.Style = Iocomp.Types.TextFormatDoubleStyle.DateTime;
            plot1.XAxes[0].Span = SpanXaxis();



            //plot1.YAxes[2].ScaleRange.LimitMaxUpperEnabled = true;
            //plot1.YAxes[3].ScaleRange.LimitMaxUpperEnabled = true;


            //plot1.YAxes[2].Span = 1000.0;
            //plot1.YAxes[3].Span = 1000.0;


            plot1.Channels[0].XAxis.TextFormatting.DateTimeFormat = "HH:mm:ss";


        }
        #endregion

        public void DecodeServerDATA(string message)
        {
            if (message.StartsWith("INFO"))
            {           
                ToTerm2(message);
                return;
            }
/*
            // For debug of UDP 
            string nn = DateTime.Now.Second.ToString();
            mDataLogger.SaveLogData(nn + " Her");
            SetCPUTemperature(nn);  // Fake a number on the screen until we have a proper system 
          return; 
*/
            mDataLogger.SaveLogData( message);
            string[] words = message.Split(',');
            foreach (string nameValuePair in words)
            {
                string[] nameValue = nameValuePair.Split('=');
                if (nameValue[0] == "AT")  // Ambient CPU temp
                {
                    if (nameValue[1] == "E")
                    {
                        SetCPUTemperature("---");
                    }
                    else
                    {
                        try
                        {
                            int T1 = int.Parse(nameValue[1]);
                            double val = (double)T1 / 1000.0d;
                            AddToPlot(plot1, "CPU_TEMP", val);
                            SetCPUTemperature(val.ToString("0.0"));
                        }
                        catch
                        {
                            
                        }
                    }
                }
                else
                if (nameValue[0] == "OT")  // Oil temperature
                {
                    if (nameValue[1] == "E")
                    {
                        SetOilTemperature("---");
                    }
                    else
                    {
                        try
                        {
                            int T2 = int.Parse(nameValue[1]);
                            double val = (double)T2 / 1000.0d;
                            AddToPlot(plot1, "OIL_TEMP", val); 
                            SetOilTemperature(val.ToString("0.0"));
                        }
                        catch
                        {
                            
                        }
                    }
                }
                else
                if (nameValue[0] == "OP")  // Oil pressure
                {
                    if (nameValue[1] == "E")
                    {
                        SetOilPressure("---");
                    }
                    else
                    {
                        try
                        {
                            int P1 = int.Parse(nameValue[1]);
                            double val = (double)P1 / 100000.0d;
                            AddToPlot(plot1, "OIL_PRESSURE", val);
                            SetOilPressure(val.ToString("0.00"));
                        }
                        catch
                        {

                        }
                    }
                }
                else
                if (nameValue[0] == "WP")  // Wall pressure
                {
                    if (nameValue[1] == "E")
                    {
                        SetWheelPressure("---");
                    }
                    else
                    {
                        try
                        {
                            int P2 = int.Parse(nameValue[1]);
                            double val = (double)P2 / 100000.0d;
                            SetWheelPressure(val.ToString("0.00"));
                            AddToPlot(plot1, "WHEEL_PRESSURE", val);
                        }
                        catch
                        {
                        }
                    }
                }
                else
                if (nameValue[0] == "MP")  // Movement pressure
                {
                    if (nameValue[1] == "E")
                    {
                        SetMovementPressure("---");
                    }
                    else
                    {
                        try
                        {
                            int P2 = int.Parse(nameValue[1]);
                            double val = (double)P2 / 100000.0d;
                            SetMovementPressure(val.ToString("0.00"));
                            AddToPlot(plot1, "MOVEMENT_PRESSURE", val);
                        }
                        catch
                        {
                           
                        }
                    }
                }
                else
                if (nameValue[0] == "P")  // Power
                {
                    if (nameValue[1] == "E")
                    {
                        SetPower("---");
                    }
                    else
                    {
                        try
                        {
                            int PWR = int.Parse(nameValue[1]);
                            double val = (double)PWR / 100.0d;
                            SetPower(val.ToString("0.0"));
                        }
                        catch
                        {
                            
                        }
                    }
                }
                else
                if (nameValue[0] == "DC") // DC bus voltage
                {
                    if (nameValue[1] == "E")
                    {
                        SetDcBus("---");
                    }
                    else
                    {
                        try
                        {
                            int DC = int.Parse(nameValue[1]);
                            double val = (double)DC / 1.0d;
                            SetDcBus(val.ToString("0"));
                        }
                        catch
                        {
                       
                        }
                    }
                }
                else
                if (nameValue[0] == "I")  // Current
                {
                    if (nameValue[1] == "E")
                    {
                        SetCurrent("---");
                    }
                    else
                    {
                        try
                        {
                            int CU = int.Parse(nameValue[1]);
                            double val = (double)CU / 10.0d;
                            SetCurrent(val.ToString("0.0"));
                            AddToPlot(plot1, "CURRENT", val);
                        }
                        catch
                        {
                           
                        }
                    }
                }
                else
                if (nameValue[0] == "F")  // Frequency
                {
                    if (nameValue[1] == "E")
                    {
                        SetFreqencyProgressBar("---", 0);
                    }
                    else
                    {
                        try
                        {
                            int Freq = int.Parse(nameValue[1]);
                            double val = (double)Freq / 1000.0d;
                            SetFreqencyProgressBar(val.ToString("0.0"), Freq);
                            AddToPlot(plot1, "FREQ", val);
                        }
                        catch
                        {
                           
                        }
                    }
                }
                else
                if (nameValue[0] == "PROP")
                {
                    if (nameValue[1] == "E")
                    {
                        SetValveProgressBar("---", 0);
                    }
                    else
                    {
                        try
                        {
                            int Prop = int.Parse(nameValue[1]);
                            double val = (double)Prop / 1.0d;
                            SetValveProgressBar(val.ToString("0.0"), Prop);
                        }
                        catch
                        {
                            
                        }
                    }
                }
                else
                if (nameValue[0] == "IO")
                {
                    if (nameValue[1] == "E")
                    {
                        SetIO("---", 0);
                    }
                    else
                    {
                        try
                        {
                            int io = int.Parse(nameValue[1]);
                            double val = (double)io / 1.0d;
                            SetIO(val.ToString("0.0"), (uint)io);
                        }
                        catch
                        {
                     
                        }
                    }
                }
                else
                if (nameValue[0] == "R80")
                {
                    try
                    {
                        int io = int.Parse(nameValue[1]);
                        if (io != 0)
                        {
                            buttonClearFaults.ForeColor = Color.Red;
                        }
                        else
                        {
                            buttonClearFaults.ForeColor = Color.Black;
                        }
                    }
                    catch
                    {
                        //            SetReg80("---", 0);
                    }
                }
                else
                if (nameValue[0] == "R7F")
                {
                    try
                    {
                        int io = int.Parse(nameValue[1]);
                        double val = (double)io / 1.0d;
                    }
                    catch
                    {
                        //             SetReg7F("---", 0);
                    }
                }
                else
                if (nameValue[0] == "MODBUS")
                {
                    try
                    {
                        string xxx = nameValue[1];
                    }
                    catch
                    {
                        //             SetReg7F("---", 0);
                    }
                }
                else
                if (nameValue[0] == "ERROR")
                {
                    try
                    {
                        string xxx = nameValue[1];
                    }
                    catch
                    {
                        //             SetReg7F("---", 0);
                    }
                }
            }
        }

        void AddToPlot(Iocomp.Instrumentation.Plotting.Plot plot, string key, double val)     
        {
            DateTime nn = DateTime.Now;
            // To avoid same x-value in case two items are plotted with the same x-value (not a XY-plot)
            //if (nn.Ticks == mPrevDateTime.Ticks)
            //{
            //    nn = nn.AddTicks(1);
            //}

            //mPrevDateTime = nn;
            plot.Channels[key].AddXY(nn, val);      
        }

        void mXCVR_GetAllMessage(string msg)
        {
            
        }

        private void ResetCtrls()
        {
            try
            {
                mTranceiver = null;

                toolTip1.SetToolTip(checkBoxOnline, "Click to connect");
                toolStripStatusLabel1.Text = "";
               
                //  EnableControls(false);


            }
            catch { }
            finally
            {
                Cursor = Cursors.Default;
              //  toolStripStatusLabel1.Text = "Connect to Tractor";
            }
        }

        private void chkBoxPollingEnabled_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.EnablePolling = chkBoxPollingEnabled.Checked;
            Properties.Settings.Default.Save();
            if (mTranceiver != null)
            {
                mTranceiver.PollingEnabled = chkBoxPollingEnabled.Checked;
            }

        }
   
        void ToTerm2(string msg)
        {
            if ((terminal2.TextLength + msg.Length) >= terminal2.MaxLength)
            {
                terminal2.Text = "";
            }
            terminal2.Text += msg.ToString() + "\n";

            terminal2.SelectionStart = terminal2.TextLength - 1;
            terminal2.ScrollToCaret();
        }
        void mTractor_RawMessage(string msg)
        {
            if (checkBoxShowAllTextFromServer.Checked)
            {
                ToTerm2(msg);
            }
            //sDebug.Text = msg;
            try
            {
                if (msg.StartsWith("SWVER"))
                {
                    try
                    {
                        string[] data = msg.Split('=');
                        if (data.Length == 2)
                        {
                            string xxx = data[1];
                            labelVersionServer.Text = "Server info: " + xxx;
                        }
                    }
                    catch
                    {
                        //             SetReg7F("---", 0);
                    }
                }
                if (msg.StartsWith("RELAY="))
                {
                    try
                    {
                        string[] data = msg.Split('=');
                        if (data.Length == 2)
                        {
                           
                            uint io = (uint)int.Parse(data[1]);
                            SetIO(io.ToString("0.0"), (uint)io);
                            //UpdateIO(io);
                        }
                    }
                    catch
                    {
                    }
                }            
                else
                if (msg.Substring(0, 3) == "$2B")
                {
                    mXCVR_GetAllMessage(msg);
                }
                else
                if (msg.StartsWith("V="))
                {
                    string[] data = msg.Split('=');
                    if (data.Length == 2)
                    {
                        try
                        {
                            int value = int.Parse(data[1]);
                            string text = data[1];
                            SetValveProgressBar(text, value);
                        }
                        catch
                        { }
                    }
                }
                else
                if (msg.Substring(0, 3) == "$08")
                {
 //                   toolStripStatusLabel1.Text = msg;
                    //         ToTerm2(msg);
 //                   UpdateFrequencyStatus(msg);
                }
                else
                if (msg.StartsWith("F") )
                {
                    mConnectionFrontTractor = true;
                    DecodeServerDATA(msg);
                }
                else
                if (msg.StartsWith("ERROR"))
                {
                    DecodeServerDATA(msg);
                }
                else
                if (msg.StartsWith("INFO"))
                {
                    DecodeServerDATA(msg);
                }

                 

            }
            catch
            {
               
            }
        }
      
        private void timer1_Tick(object sender, EventArgs e)
        {


            string msg = "$1212";
            string naa = mCRC.GetChecksum(msg.Substring(1));
            msg += naa;
            SendOverUDP(mFrontTractorIPaddress, msg);
            if (null != mTranceiver)
            {
                mTranceiver.FromGUI(msg);
             
            }
            ToTerminal(msg);


        }

        private void UpdateIOOldHydraulicBlock(uint val)
        {
           // ToTerminal(val.ToString());

            //return;// NAAdebug

            DisableHandlers();

            // BIT_0 = HIGH GEAR
            if ((val & 0x0001) == 0)
            {
                checkBoxHighGear.Checked = false;
            }
            else
            {
                checkBoxHighGear.Checked = true;
            }

            // BIT_1 = BACKWARDS
            if ((val & 0x0002) == 0)
            {
                checkBoxFrontBackward.Checked = false;
            }
            else
            {
                checkBoxFrontBackward.Checked = true;
            }

            // BIT_2 = FORWARD
            if ((val & 0x0004) == 0)
            {
                checkBoxFrontForward.Checked = false;
            }
            else
            {
                checkBoxFrontForward.Checked = true;
            }

            
          

            // BIT_3 = EXPAND FRONT WHEELS (ACTIVE LOW)
            if ((val & 0x0008) == 0)
            {
                checkBoxExpandFrontWheels.Checked = true;
            }
            else
            {
                checkBoxExpandFrontWheels.Checked = false;
            }

            // BIT_4 = EXPAND BACK WHEELS (ACTIVE LOW)
            if ((val & 0x0010) == 0)
            {
                checkBoxExpandBackWheels.Checked = true;    
            }
            else
            {
                checkBoxExpandBackWheels.Checked = false;
            }
           

            // BIT_5 = DIFF LOCK (ACTIVE LOW)
            if ((val & 0x0020) == 0)
            {
                checkBoxDiffLock.Checked = true;
            }
            else
            {
                checkBoxDiffLock.Checked = false;
            }

            // BIT_8 = Forward Wheel Drive
            if ((val & 0x0100) == 0)
            {
                checkBoxRearForward.Checked = false;
            }
            else
            {
                checkBoxRearForward.Checked = true;
            }

            // BIT_9 = Backward Wheel Drive
            if ((val & 0x0200) == 0)
            {
                checkBoxRearBackward.Checked = false;
            }
            else
            {
                checkBoxRearBackward.Checked = true;
            }

           

            EnableHandlers();
        }

        private void UpdateIONewHydraulicBlock(uint val)
        {
            DisableHandlers();

            // BIT_0 = HIGH GEAR
            if ((val & MASK_HIGHGEAR) == 0)
            {
                checkBoxHighGear.Checked = false;
            }
            else
            {
                checkBoxHighGear.Checked = true;
            }
          
            if ((val & MASK_FRONT_FORWARD) == 0 && (val & MASK_REAR_FORWARD) == 0 &&
                (val & MASK_FRONT_BACKWARD) == 0 && (val & MASK_REAR_BACKWARD) == 0)
            {
                checkBoxFrontForward.Enabled = true;
                checkBoxFrontBackward.Enabled = true;
                checkBoxRearForward.Enabled = true;
                checkBoxRearBackward.Enabled = true;

            }

            if ((val & MASK_FRONT_BACKWARD) == 0 && (val & MASK_REAR_BACKWARD) == 0)
            {   // FrontWheelDrive and BackWheel drive OFF, i.e. no front wheel drive 
                checkBoxFrontBackward.Checked = false;
                checkBoxRearBackward.Checked = false;
            }
            else
            if ((val & MASK_FRONT_BACKWARD) == 1)
            {
                checkBoxFrontBackward.Checked = true;
            }
            else
            if ((val & MASK_REAR_BACKWARD) == 1)
            {
                checkBoxRearBackward.Checked = true;
            }

            // FORWARD
            if ((val & MASK_REAR_FORWARD) == 0 && (val & MASK_FRONT_FORWARD) == 0)  //  
            {
                checkBoxRearForward.Checked = false;
                checkBoxFrontForward.Checked = false;
            }
            else
            if ((val & MASK_FRONT_FORWARD) == 1)
            {
                checkBoxFrontForward.Checked = true;
            }
            else
            if ((val & MASK_REAR_FORWARD) == 1)
            {
                checkBoxRearForward.Checked = true;
            }
          
            // IO0_3 = EXPAND FRONT WHEELS (ACTIVE LOW)
            if ((val & MASK_EXPAND_FRONTWHEELS) == 0)
            {
                checkBoxExpandFrontWheels.Checked = true;
            }
            else
            {
                checkBoxExpandFrontWheels.Checked = false;
            }
            // IO0_4 = EXPAND BACK WHEELS (ACTIVE LOW)
            if ((val & MASK_EXPAND_BACKWHEELS) == 0)
            {
                checkBoxExpandBackWheels.Checked = true;
            }
            else
            {
                checkBoxExpandBackWheels.Checked = false;
            }
            // IO0_5  = DIFF LOCK (ACTIVE LOW)
            if ((val & MASK_DIFF_LOCK) == 0)
            {
                checkBoxDiffLock.Checked = true;
            }
            else
            {
                checkBoxDiffLock.Checked = false;
            }

            EnableHandlers();
        }
        private void SendIONewHydraulicBlock()
        {
            int[] bits = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            int n = 0;
            bits[n++] = checkBoxHighGear.Checked ? 1 : 0;           // IO0_0, HIGH GEAR
            // Activate front wheel or back wheel drive only if FORWARD is on (FORWARD and BACKWARD shall never on at the same time) 
            bits[n++] = (checkBoxFrontBackward.Checked) ? 1 : 0; // IO0_1 = FRONT BACKWARD
            bits[n++] = (checkBoxRearBackward.Checked) ? 1 : 0; // IO0_2 = REAR BACKWARD          
            bits[n++] = checkBoxExpandFrontWheels.Checked ? 0 : 1;  // IO0_3, Active LOW
            bits[n++] = checkBoxExpandBackWheels.Checked ? 0 : 1;   // IO0_4, Active LOW
            bits[n++] = checkBoxDiffLock.Checked ? 0 : 1;           // IO0_5, Active LOW
            bits[n++] = 0; // IO0_6
            bits[n++] = 0; // IO0_7
            bits[n++] = (checkBoxRearForward.Checked) ? 1 : 0;// IO1_0, REAR FORWARD
            bits[n++] = (checkBoxFrontForward.Checked) ? 1 : 0;// IO1_1, FRONT FORWARD
            bits[n++] = (checkBoxFrontForward.Checked || checkBoxFrontBackward.Checked || checkBoxRearForward.Checked || checkBoxRearBackward.Checked) ? 1 : 0; // Return line open if either back or forward
            
            int val = 0;
            for (int i = 0; i < n; i++)
            {
                val |= bits[i] << i;
            }
            mDataLogger.SaveEventLogData("SendIO: " + val.ToString("X4"));

            string msg = "$1B," + val.ToString("X4");
            string naa = mCRC.GetChecksum(msg.Substring(1));
            msg += naa;

            SendOverUDP(mFrontTractorIPaddress, msg);
            if (null != mTranceiver)
            {
                mTranceiver.FromGUI(msg);
            }
        //    ToTerminal(msg);
            //toolStripStatusLabelDebug.Text = val.ToString("X4") + "," + val.ToString(); ;
        }
        void SendIO()
        {

            if (checkBoxNewHydraulicBlock.Checked)
            {
                SendIONewHydraulicBlock();
            }
            else
            {
                SendIOOldHydraulicBlock();
            }
        }
        private void SendIOOldHydraulicBlock()
        {

            int[] bits = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

            int n = 0;


            bits[n++] = checkBoxHighGear.Checked ? 1 : 0;           // IO0_0, HIGH GEAR
            bits[n++] = checkBoxFrontBackward.Checked ? 1 : 0;      // IO0_1 
            bits[n++] = checkBoxFrontForward.Checked ? 1 : 0;       // IO0_2
           
            bits[n++] = checkBoxExpandFrontWheels.Checked ? 0 : 1;  // IO0_3, Active LOW
            bits[n++] = checkBoxExpandBackWheels.Checked ? 0 : 1;   // IO0_4, Active LOW       
            bits[n++] = checkBoxDiffLock.Checked ? 0 : 1;           // IO0_5, Active LOW
            
            bits[n++] = 0;
            bits[n++] = 0;
            bits[n++] = checkBoxRearForward.Checked ? 1 : 0; // Must be BIT 8
            bits[n++] = checkBoxRearBackward.Checked ? 1 : 0;  // Must be BIT 9
         

            int val = 0;
            for (int i = 0; i < n; i++)
            {
                val |= bits[i] << i;
            }
            mDataLogger.SaveEventLogData("SendIO: " + val.ToString("X4"));

            string msg = "$1B," + val.ToString("X4");
            string naa = mCRC.GetChecksum(msg.Substring(1));
            msg += naa;

            SendOverUDP(mFrontTractorIPaddress, msg);
            if (null != mTranceiver)
            {
                mTranceiver.FromGUI(msg);
            }
            SafeToTerminal("NAA: " + val.ToString("X4"));
            SafeToTerminal(msg); // Not threadsafe
            //toolStripStatusLabelDebug.Text = val.ToString("X4") + "," + val.ToString(); ;
        }
        /*
        private void IO_Click(object sender, EventArgs e)
        {
            if (checkBoxNewHydraulicBlock.Checked)
            {
                SendIONewHydraulicBlock();
            }
            else
            {
                SendIO();
            }
        }
        */
        void StopMovement()
        {
            checkBoxFrontForward.Checked = false;
            checkBoxFrontBackward.Checked = false;
            checkBoxRearForward.Checked = false;
            checkBoxRearBackward.Checked = false;
            SendIO();
            checkBoxStop.Checked = false;
        }
       

        private void sliderFrequency_ValueChanged(object sender, EventArgs e)
        {
            float val = (float)(sliderFrequency.Value) / 10.0f;
            sliderFrequency.Text = val.ToString("0.00") + " Hz)";
            numericUpDownFrequency.ValueChanged -= numericUpDownFrequency_ValueChanged;
            numericUpDownFrequency.Value = (decimal)sliderFrequency.Value / 10;
            numericUpDownFrequency.ValueChanged += numericUpDownFrequency_ValueChanged;
        }
        private void numericUpDownFrequency_ValueChanged(object sender, EventArgs e)
        {
            float val = (float)(numericUpDownFrequency.Value);
            sliderFrequency.Text = val.ToString("0.0") + " Hz)";
            sliderFrequency.ValueChanged -= sliderFrequency_ValueChanged;
            sliderFrequency.Value = (int)val * 10;
            sliderFrequency.ValueChanged += sliderFrequency_ValueChanged;
        }
        void SetFrequency(int value)
        {
            string msg = "$09," + value.ToString();
            string crc = mCRC.GetChecksum(msg.Substring(1));
            msg += crc;
            // msg = "$F=" + xx.ToString();  // New protocoll

            SendOverUDP(mFrontTractorIPaddress, msg);
            if (null != mTranceiver)
            {
                mTranceiver.FromGUI(msg);
            }
            // ToTerminal(msg); // Not ThreadSafe - 
        }
        private void buttonSetFrequency_Click(object sender, EventArgs e)
        {
            int xx = sliderFrequency.Value * 100;

        //    SetFrequency(xx);
            string msg = "$09," + xx.ToString();
            string crc = mCRC.GetChecksum(msg.Substring(1));
            msg += crc;
            // New protocoll

            

           // msg = "$F=" + xx.ToString();  // New protocoll
            
            SendOverUDP(mFrontTractorIPaddress, msg); 
            if (null != mTranceiver)
            {
                mTranceiver.FromGUI(msg);
               
            }
            ToTerminal(msg);
        }

        private void sliderProportionalValve_ValueChanged(object sender, EventArgs e)
        {
            sliderProportionalValve.Text = sliderProportionalValve.Value.ToString();
        }
        private void buttonSetProportionalValve_Click(object sender, EventArgs e)
        {
            int xx = sliderProportionalValve.Value;
            string msg = "$20," + xx.ToString();
            string crc = mCRC.GetChecksum(msg.Substring(1));
            msg += crc;

            // New protocoll


            //msg = "$PROP=" + xx.ToString();

            SendOverUDP(mFrontTractorIPaddress, msg);
            if (null != mTranceiver)
            {
                mDataLogger.SaveEventLogData("Prop valve=" + xx.ToString());
                mTranceiver.FromGUI(msg);
            }
            ToTerminal(msg);
        }

        private void buttonStartMotor_Click(object sender, EventArgs e)
        {
           // string clearFaults = "$29,1F,01,0859";
            // Fault reset er 2 kommandoer
            // $29,1F,01,0859
            //    $0C,06F
            string msg = "$0C,1006E";
            // New protocoll

            //msg = "EN=1";

            SendOverUDP(mFrontTractorIPaddress, msg);
            if (null != mTranceiver)
            {
                mTranceiver.FromGUI(msg);
                mDataLogger.SaveEventLogData("Start motor");
            }
            ToTerminal(msg);

        }
        void StopMotor()
        {
            string msg = "$0C,06F";  // Old format

          //  msg = "EN=0";

            SendOverUDP(mFrontTractorIPaddress, msg);
            if (null != mTranceiver)
            {
                mTranceiver.FromGUI(msg);
                mDataLogger.SaveEventLogData("Stop motor");
            }
            ToTerminal(msg);
        }
        private void buttonStopMotor_Click(object sender, EventArgs e)
        {
            StopMotor();
        }

        private void buttonClearFaults_Click(object sender, EventArgs e)
        {
            string msg = "$29,1F,01,0859";

           // msg = "REG=1,VAL=8";

            SendOverUDP(mFrontTractorIPaddress, msg);
            if (null != mTranceiver)
            {
                mTranceiver.FromGUI(msg);
                mDataLogger.SaveEventLogData("Clear faults");
            }
            ToTerminal(msg);
        }

        private void mTractor_Failed(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            string error = (null == mTranceiver) ? "An error ocurred during file parsing" : mTranceiver.LastError;
            ResetCtrls();
#if DEBUG
            MessageBox.Show(error + "\r\n" + e.Exception.ToString(), "Operation failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
#else
			MessageBox.Show(error, "Operation failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
#endif
        }
        void Online()
        {
            // Hent inn alle serieportene
            bool validPort = SetConnectState2();
            if (validPort == false && checkBoxFrontTractorUDPEnabled.Enabled == false)
            {
                checkBoxOnline.CheckedChanged -= checkBoxOnline_CheckedChanged;
                Disconnect();
                checkBoxOnline.Checked = false;
                
                MessageBox.Show("No serial ports available or UDP is disabled - not possible to get data");
                checkBoxOnline.Enabled = true;
                checkBoxOnline.CheckedChanged += checkBoxOnline_CheckedChanged;
                return;
            }
            if (mConnected == false && checkBoxOnline.Checked == true)
            {
                // SetControls(true);             
               
                if (checkBoxFrontTractorUDPEnabled.Checked == false)
                {   // RS232 communication
                    mTranceiver = new TractorControl.Communication.Transceiver(this);
                    SetStatus();
                    mTranceiver.InitPollList();

                    // Callbacks
                    mTranceiver.Cancelled += new EventHandler(mTractor_Cancelled);
                    mTranceiver.Completed += new EventHandler(mTractor_Completed);
                    mTranceiver.Failed += new System.Threading.ThreadExceptionEventHandler(mTractor_Failed);
                    mTranceiver.RawMessage += new Action<string>(mTractor_RawMessage);
                    // Send request to generate status

                    mTranceiver.PollPeriod = mPollPeriod;
                    mTranceiver.PollingEnabled = chkBoxPollingEnabled.Checked;
                    if (checkBoxMFLTest.Checked)
                    {
                        mTranceiver.BaudRate = 2400;
                    }
                    mTranceiver.Start();
                }
                else
                {
                    // UDP service active
                //    SetStatus();
                    toolStripStatusLabel1.Text = "UDP service active";
                    toolStripStatusLabel2.Text = "";
                    toolStripStatusLabel3.Text = "";
                    toolStripStatusLabel4.Text = "";
                }
                mConnected = true;

                
                StopMovement();  // NAA 24.06.2019
                PingDuration();  // NAA 16.06.2021
                // NAA 22.01
                timerOnConnect.Start(); // Ask for current values on server


                toolTip1.SetToolTip(checkBoxOnline, "Click to disconnect");
                //terminal1.ResetText();
                mDataLogger.SaveEventLogData(DateTime.Now.ToShortTimeString() + "CONNECT");

                //
                // Only start this if you are online - check serial ports first
                if (comboBoxSerialLoadCell_1.SelectedItem == null)
                {
                    MessageBox.Show("No valid port for Loadcell 1 selected");
                }
                else
                if (checkBoxLoadCell1.Checked == false)
                {
                    MessageBox.Show("Load cell 1 disabled");
                }
                else
                {
                    mLoadCell_1 = new Thread(() => PollLoadCell(serialPortLoadCell1, Properties.Settings.Default.SerialPortLoadCell1,1, (int)SampleRateLoadcell_1.Value));
                    mLoadCell_1.Start();
                }

                if (comboBoxSerialLoadCell_2.SelectedItem == null)
                {
                    MessageBox.Show("No valid port for Loadcell 2 selected");
                }
                else
                if (checkBoxLoadCell2.Checked == false)
                {
                    MessageBox.Show("Load cell 2 disabled");
                }
                else
                {
                    mLoadCell_2 = new Thread(() => PollLoadCell(serialPortLoadCell2, Properties.Settings.Default.SerialPortLoadCell2, 2, (int)SampleRateLoadcell_2.Value));
                    mLoadCell_2.Start();
                }

            }
            else
            {
                // It's a Disconnect request
                Disconnect();
                SetStatus();
            }

          

        }
        void Disconnect()
        {
            // It's a Disconnect request
            StopMovement();
            StopMotor(); // Check with existing implementation
            //SetVelocity(0);
            Thread.Sleep(1000); // Delay to make sure that the message is sendt before cancel task
            mConnected = false;
            Escape("Disconnect");
            //SetControls(false);
            if (mTranceiver != null)
            {
                mTranceiver.CancelAndWait();
            }

            // Load cell
            // Only start this if you are online - check serial ports first
            if (mLoadCell_1 != null)
            {
                mLoadCell_1.Abort();
                if (serialPortLoadCell1.IsOpen)
                {
                    serialPortLoadCell1.Close();
                }
            }

            if (mLoadCell_2 != null)
            {
                mLoadCell_2.Abort();
                if (serialPortLoadCell2.IsOpen)
                {
                    serialPortLoadCell2.Close();
                }
            }

            ResetCtrls();
            mDataLogger.SaveEventLogData(DateTime.Now.ToShortTimeString() + "DISCONNECT");    
        }

        private void SetStatus()
        {
            if (null != mTranceiver)
            {
                string s = "Serial port: " + Diverse.Me.Settings.Default.ComPort.ComPort;

              /*
                if (mDataOverEthernet)
                {
                    s += "+" + mFrontTractorIPaddress.ToString();
                }
              */
                toolStripStatusLabel1.Text = s;
                toolStripStatusLabel2.Text = "";
                toolStripStatusLabel3.Text = "";
                toolStripStatusLabel4.Text = "";

            }
            else
            {
                toolStripStatusLabel1.Text = "Connect to Tractor";
            }
        }
        private void checkBoxOnline_CheckedChanged(object sender, EventArgs e)
        {
            Online();
        }



        void ToTerminal(string msg)
        {
            if ((terminal1.TextLength + msg.Length) >= terminal1.MaxLength)
            {
                terminal1.Text = "";
            }
            terminal1.Text += msg.ToString() + "\n";

            terminal1.SelectionStart = terminal1.TextLength - 1;
            terminal1.ScrollToCaret();

        }

        private void SaveSettings()
        {
            Properties.Settings.Default.VerticalSplitterDistance = splitContainer3.SplitterDistance;
     
            Properties.Settings.Default.Save();
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveSettings();

            CleanUp();
          
            if (mConnected == true)
            {
                MessageBox.Show("Set system offline before closing the ");
                e.Cancel = true;
            }
        }
        private void DisableHandlers()
        {
           
        }
        private void EnableHandlers()
        {


        }

        private void checkBoxStop_Click(object sender, EventArgs e)
        {
            DisableHandlers();
            if (ForceDiffLockWhenStop.Checked)
            {
                checkBoxDiffLock.Checked = true;
            }
            checkBoxFrontBackward.Checked = false;
            checkBoxFrontForward.Checked = false;
            checkBoxRearBackward.Checked = false;
            checkBoxRearForward.Checked = false;

            checkBoxFrontBackward.Enabled = true;
            checkBoxFrontForward.Enabled = true;
            checkBoxRearBackward.Enabled = true;
            checkBoxRearForward.Enabled = true;



            EnableHandlers();
            SendIO();
        }    

        private void checkBoxExpandFrontWheels_MouseClick(object sender, MouseEventArgs e)
        {
            SendIO();
        }
        private void checkBoxExpandBackWheels_MouseClick(object sender, MouseEventArgs e)
        {
            SendIO();
        }
       
        void HighGear()
        {
            if (FrontTractorForceHighGear.Checked && checkBoxHighGear.Checked)
            {
                checkBoxDiffLock.Checked = false;
            }
            if (checkBoxDCDCFrequencyReductionHighGear.Checked == false)
            {
                SendIO();
            }
            else
            {
                float percentReduction = ((float)DCDCFrequencyReductionWhenHighGear.Value) / 100.0f;

                int delay1 = (int)DCDCDelayAfterStartReducingFrequency.Value;
                int delay2 = (int)DCDCDelayBeforeRestoringOldFrequency.Value;

                int oldFreq = sliderFrequency.Value * 100;
                int newFreq = oldFreq - (int)((float)oldFreq * percentReduction);
                if (newFreq < 0)
                {
                    newFreq = 0;
                }
                DisableButtonsBeforeIODelay();
                IODelayStateMachine(true, oldFreq, newFreq, delay1, delay2);

            }
        }
        private void checkBoxHighGear_MouseClick(object sender, MouseEventArgs e)
        {
            HighGear();
        }
        void DiffLock()
        {
            if (FrontTractorForceHighGear.Checked && checkBoxDiffLock.Checked)
            {
                checkBoxHighGear.Checked = false;
            }

            if (checkBoxDCDCFrequencyReductionWhenDiffLock.Checked == false)
            {
                SendIO();
            }
            else
            {
                float percentReduction = ((float)DCDCFrequencyReductionWhenDiffLock.Value)/100.0f;
               
                int delay1 = (int)DCDCDelayAfterStartReducingFrequency.Value;
                int delay2 = (int)DCDCDelayBeforeRestoringOldFrequency.Value;

                int oldFreq = sliderFrequency.Value * 100;
                int newFreq = oldFreq - (int)((float)oldFreq * percentReduction);
                if (newFreq < 0)
                {
                    newFreq = 0;
                }
                DisableButtonsBeforeIODelay();             
                IODelayStateMachine(true, oldFreq, newFreq, delay1, delay2);
            }

        }
        void DisableButtonsBeforeIODelay()
        {
            // No updates until delay thread has completed
            mUpdateIO = false;
            checkBoxFrontForward.Enabled = false;
            checkBoxRearForward.Enabled = false;
            checkBoxFrontBackward.Enabled = false;
            checkBoxRearBackward.Enabled = false;
            checkBoxDiffLock.Enabled = false;
            checkBoxHighGear.Enabled = false;
        }
        private void checkBoxDiffLock_MouseClick(object sender, MouseEventArgs e)
        {
            DiffLock();
        }

        private void CheckBoxFrontForward_MouseClick(object sender, MouseEventArgs e)
        {
            if (checkBoxNewHydraulicBlock.Checked)
            {
                if (checkBoxFrontForward.Checked == true)
                {   // Disable backward operation to avoid direct switch from FORWARD to BACKWARD 
                    checkBoxFrontBackward.Checked = false;
                    checkBoxFrontBackward.Enabled = false;
                    checkBoxRearBackward.Checked = false;
                    checkBoxRearBackward.Enabled = false;

                    // NAA 21.10
                    if (checkBoxForwardBackwardOn.Checked)
                    {
                        checkBoxRearForward.Checked = true;
                    }
                }
                else
                {
                    // NAA 21.10
                    if (checkBoxForwardBackwardOn.Checked)
                    {
                        checkBoxRearForward.Checked = false;
                    }
                    // Make sure the backward buttons are activated only if the forward buttons are off
                    if (checkBoxRearForward.Checked == false)
                    {
                        checkBoxFrontBackward.Enabled = true;
                        checkBoxRearBackward.Enabled = true;
                    }
                }
            }
            else
            {  // Old hydraulic block
                // Avoid direct switch from FORWARD to BACKWARD
                if (checkBoxFrontForward.Checked == true)
                {   // Disable backward operation to avoid direct switch from FORWARD to BACKWARD 
                    checkBoxFrontBackward.Checked = false;
                    checkBoxFrontBackward.Enabled = false;
                }
                else
                {
                    checkBoxFrontBackward.Checked = false;
                    checkBoxFrontBackward.Enabled = true;
                }
            }

            if (checkBoxDCDCFrequencyReductionWhenFrontOrBackWheels.Checked == false)
            {
                SendIO();
            }
            else
            {
                float percentReduction = ((float)DCDCFrequencyReductionWhenFrontBackWheels.Value) / 100.0f;

                int delay1 = (int)DCDCDelayAfterStartReducingFrequency.Value;
                int delay2 = (int)DCDCDelayBeforeRestoringOldFrequency.Value;

                int oldFreq = sliderFrequency.Value * 100;
                int newFreq = oldFreq - (int)((float)oldFreq * percentReduction);
                if (newFreq < 0)
                {
                    newFreq = 0;
                }
                DisableButtonsBeforeIODelay();
                IODelayStateMachine(true, oldFreq, newFreq, delay1, delay2);
            }
           
        }
        private void checkBoxRearForward_MouseClick(object sender, MouseEventArgs e)
        {
            if (checkBoxNewHydraulicBlock.Checked)
            {
                if (checkBoxRearForward.Checked == true)
                {   // Disable backward operation to avoid direct switch from FORWARD to BACKWARD 
                    checkBoxFrontBackward.Checked = false;
                    checkBoxFrontBackward.Enabled = false;
                    checkBoxRearBackward.Checked = false;
                    checkBoxRearBackward.Enabled = false;
                    // NAA 21.10
                    if (checkBoxForwardBackwardOn.Checked)
                    {
                        checkBoxFrontForward.Checked = true;
                    }
                }
                else
                {
                    // NAA 21.10
                    if (checkBoxForwardBackwardOn.Checked)
                    {
                        checkBoxFrontForward.Checked = false;
                    }
                    // Make sure the backward buttons are activated only if the forward buttons are off
                    if (checkBoxFrontForward.Checked == false)
                    {
                        checkBoxFrontBackward.Enabled = true;
                        checkBoxRearBackward.Enabled = true;
                    }
                }
            }
            else
            {
                // FWD or BACK can only be active if front and/or back wheels are active
                CheckIfForwardOrBackwardMustBeDisabled();
            }

            if (checkBoxDCDCFrequencyReductionWhenFrontOrBackWheels.Checked == false)
            {
                SendIO();
            }
            else
            {
                float percentReduction = ((float)DCDCFrequencyReductionWhenFrontBackWheels.Value) / 100.0f;

                int delay1 = (int)DCDCDelayAfterStartReducingFrequency.Value;
                int delay2 = (int)DCDCDelayBeforeRestoringOldFrequency.Value;

                int oldFreq = sliderFrequency.Value * 100;
                int newFreq = oldFreq - (int)((float)oldFreq * percentReduction);
                if (newFreq < 0)
                {
                    newFreq = 0;
                }
                DisableButtonsBeforeIODelay();
                IODelayStateMachine(true, oldFreq, newFreq, delay1, delay2);
            }
        }

        private void CheckIfForwardOrBackwardMustBeDisabled()
        {
            if (checkBoxRearForward.Checked == false && checkBoxRearBackward.Checked == false)
            {
                checkBoxFrontForward.Checked = false;
                checkBoxFrontBackward.Checked = false;
                checkBoxFrontForward.Enabled = false;
                checkBoxFrontBackward.Enabled = false;
            }
            else
            {
                checkBoxFrontForward.Enabled = true;
                checkBoxFrontBackward.Enabled = true;
            }
        }
        private void checkBoxRearBackward_MouseClick(object sender, MouseEventArgs e)
        {
            if (checkBoxNewHydraulicBlock.Checked)
            {
                if (checkBoxRearBackward.Checked == true)
                {   // Disable forward operation to avoid direct switch from BACKWARD to FORWARD 
                    checkBoxFrontForward.Checked = false;
                    checkBoxFrontForward.Enabled = false;
                    checkBoxRearForward.Checked = false;
                    checkBoxRearForward.Enabled = false;
                    // NAA 21.10
                    if (checkBoxForwardBackwardOn.Checked)
                    {
                        checkBoxFrontBackward.Checked = true;
                    }
                }
                else
                {
                    // NAA 21.10
                    if (checkBoxForwardBackwardOn.Checked)
                    {
                        checkBoxFrontBackward.Checked = false;
                    }
                    // Make sure the forward buttons are activated only if the backward buttons are off
                    if (checkBoxFrontBackward.Checked == false)
                    {
                        checkBoxFrontForward.Enabled = true;
                        checkBoxRearForward.Enabled = true;
                    }
                }
            }
            else
            {
                // FWD or BACK can only be active if front and/or back wheels are active
                CheckIfForwardOrBackwardMustBeDisabled();
            }
            if (checkBoxDCDCFrequencyReductionWhenFrontOrBackWheels.Checked == false)
            {
                SendIO();
            }
            else
            {
                float percentReduction = ((float)DCDCFrequencyReductionWhenFrontBackWheels.Value) / 100.0f;

                int delay1 = (int)DCDCDelayAfterStartReducingFrequency.Value;
                int delay2 = (int)DCDCDelayBeforeRestoringOldFrequency.Value;

                int oldFreq = sliderFrequency.Value * 100;
                int newFreq = oldFreq - (int)((float)oldFreq * percentReduction);
                if (newFreq < 0)
                {
                    newFreq = 0;
                }
                DisableButtonsBeforeIODelay();
                IODelayStateMachine(true, oldFreq, newFreq, delay1, delay2);
            }
           
        }
        private void checkBoxFrontBackward_MouseClick(object sender, MouseEventArgs e)
        {
            if (checkBoxNewHydraulicBlock.Checked)
            {
                if (checkBoxFrontBackward.Checked == true)
                {
                    // Disable forward operation to avoid direct switch from BACKWARD to FORWARD 
                    checkBoxFrontForward.Checked = false;              
                    checkBoxFrontForward.Enabled = false;
                    checkBoxRearForward.Checked = false;
                    checkBoxRearForward.Enabled = false;

                    // NAA 21.10
                    if (checkBoxForwardBackwardOn.Checked)
                    {
                        checkBoxRearBackward.Checked = true;
                    }
                }
                else
                {
                    // NAA 21.10
                    if (checkBoxForwardBackwardOn.Checked)
                    {
                        checkBoxRearBackward.Checked = false;
                    }
                    if (checkBoxRearBackward.Checked == false)
                    {
                        checkBoxFrontForward.Enabled = true;
                        checkBoxRearForward.Enabled = true;
                    }                
                }
            }
            else
            {
                // OLD BLOCK
                if (checkBoxFrontBackward.Checked == true)
                {   // Disable backward operation to avoid direct switch from FORWARD to BACKWARD 
                    checkBoxFrontForward.Checked = false;
                    checkBoxFrontForward.Enabled = false;
                }
                else
                {
                    checkBoxFrontForward.Checked = false;
                    checkBoxFrontForward.Enabled = true;
                }

            }
            if (checkBoxDCDCFrequencyReductionWhenFrontOrBackWheels.Checked == false)
            {
                SendIO();
            }
            else
            {
                float percentReduction = ((float)DCDCFrequencyReductionWhenFrontBackWheels.Value) / 100.0f;

                int delay1 = (int)DCDCDelayAfterStartReducingFrequency.Value;
                int delay2 = (int)DCDCDelayBeforeRestoringOldFrequency.Value;

                int oldFreq = sliderFrequency.Value * 100;
                int newFreq = oldFreq - (int)((float)oldFreq * percentReduction);
                if (newFreq < 0)
                {
                    newFreq = 0;
                }
                DisableButtonsBeforeIODelay();
                IODelayStateMachine(true, oldFreq, newFreq, delay1, delay2);
            }
            
        }



       
        void StopAll()
        {
            // Lost comms, stop both front and read tractor (power shut down)
        }
        void InvalidateData()
        {
            string invalid = Properties.Settings.Default.TimeoutText;
            textBoxCPUTemp.Text = invalid;
            textBoxCurrent.Text = invalid;
            textBoxDcBus.Text = invalid;
            textBoxMovementPressure.Text = invalid;
            textBoxOilPressure.Text = invalid;
            textBoxWheelPressure.Text = invalid;
            textBoxPower.Text = invalid;
            textBoxOilTemp.Text = invalid;
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            if (mConnectionFrontTractor == false)
            {
                InvalidateData();
                StopAll();
            }
            else
            {
                mConnectionFrontTractor = false; // To be set if data are received util next tick
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
        
            //if (e.KeyCode == Keys.F12)
            //{
            //    UserTextInput();
            //    e.Handled = true;
            //}
		
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Escape)
            {
                Escape("User pressed ESC");
                e.Handled = true;
            }
        }
        private void Escape(string info)
        {
            mDataLogger.SaveEventLogData(info);
            StopMovement();


        }

        private void checkBoxFrequency_1_CheckedChanged(object sender, EventArgs e)
        {
            plot1.Channels["FREQ"].Visible = checkBoxFrequency_1.Checked;
            plot1.Channels["FREQ"].YAxis.Visible = checkBoxFrequency_1.Checked;
            plot1.Channels["FREQ"].VisibleInLegend = checkBoxFrequency_1.Checked;
        }

        private void checkBoxOilPressure_1_CheckedChanged(object sender, EventArgs e)
        {
            plot1.Channels["OIL_PRESSURE"].Visible = checkBoxOilPressure_1.Checked;
            plot1.Channels["OIL_PRESSURE"].YAxis.Visible = checkBoxOilPressure_1.Checked || checkBoxMovementPressure_1.Checked || checkBoxWheelPressure_1.Checked;
            plot1.Channels["OIL_PRESSURE"].VisibleInLegend = checkBoxOilPressure_1.Checked;
        }

        private void checkBoxMovementPressure_1_CheckedChanged(object sender, EventArgs e)
        {
            plot1.Channels["MOVEMENT_PRESSURE"].Visible = checkBoxMovementPressure_1.Checked;
            plot1.Channels["MOVEMENT_PRESSURE"].YAxis.Visible = checkBoxOilPressure_1.Checked || checkBoxMovementPressure_1.Checked || checkBoxWheelPressure_1.Checked;
            plot1.Channels["MOVEMENT_PRESSURE"].VisibleInLegend = checkBoxMovementPressure_1.Checked;
        }

        private void checkBoxWheelPressure_1_CheckedChanged(object sender, EventArgs e)
        {
            plot1.Channels["WHEEL_PRESSURE"].Visible = checkBoxWheelPressure_1.Checked;
            plot1.Channels["WHEEL_PRESSURE"].YAxis.Visible = checkBoxOilPressure_1.Checked || checkBoxMovementPressure_1.Checked || checkBoxWheelPressure_1.Checked;
            plot1.Channels["WHEEL_PRESSURE"].VisibleInLegend = checkBoxWheelPressure_1.Checked;
        }

        private void checkBoxLoadCell_1_CheckedChanged(object sender, EventArgs e)
        {
            plot1.Channels["LOADCELL1"].Visible = checkBoxLoadCell_1.Checked;
            plot1.Channels["LOADCELL1"].YAxis.Visible = checkBoxLoadCell_1.Checked;
            plot1.Channels["LOADCELL1"].VisibleInLegend = checkBoxLoadCell_1.Checked;
        }
        private void checkBoxLoadCell_2_CheckedChanged(object sender, EventArgs e)
        {
            plot1.Channels["LOADCELL2"].Visible = checkBoxLoadCell_2.Checked;
            plot1.Channels["LOADCELL2"].YAxis.Visible = checkBoxLoadCell_2.Checked;
            plot1.Channels["LOADCELL2"].VisibleInLegend = checkBoxLoadCell_2.Checked;
        }
        private void checkBoxOilTemp_1_CheckedChanged(object sender, EventArgs e)
        {
            plot1.Channels["OIL_TEMP"].Visible = checkBoxOilTemp_1.Checked;
            plot1.Channels["OIL_TEMP"].YAxis.Visible = checkBoxOilTemp_1.Checked || checkBoxCPUTemp_1.Checked;
            plot1.Channels["OIL_TEMP"].VisibleInLegend = checkBoxOilTemp_1.Checked;
        }

        private void checkBoxCPUTemp_1_CheckedChanged(object sender, EventArgs e)
        {
            plot1.Channels["CPU_TEMP"].Visible = checkBoxCPUTemp_1.Checked;
            plot1.Channels["CPU_TEMP"].YAxis.Visible = checkBoxOilTemp_1.Checked || checkBoxCPUTemp_1.Checked;
            plot1.Channels["CPU_TEMP"].VisibleInLegend = checkBoxCPUTemp_1.Checked;
        }

        private void checkBoxCurrent_1_CheckedChanged(object sender, EventArgs e)
        {
            plot1.Channels["CURRENT"].Visible = checkBoxCurrent_1.Checked;
            plot1.Channels["CURRENT"].YAxis.Visible = checkBoxCurrent_1.Checked;
            plot1.Channels["CURRENT"].VisibleInLegend = checkBoxCurrent_1.Checked;
        }

        private void buttonSendPingDuration_Click(object sender, EventArgs e)
        {
            PingDuration();
        }

        void PingDuration()
        {
            string msg = "$14," + numericUpDownPing.Value.ToString();
            string crc = mCRC.GetChecksum(msg.Substring(1));
            msg += crc;
            SendOverUDP(mFrontTractorIPaddress, msg);
            if (null != mTranceiver)
            {
                mTranceiver.FromGUI(msg);
            }
            ToTerminal(msg);
        }


        private void timerOnConnect_Tick(object sender, EventArgs e)
        {
            // Motor frequency
            string msg = "$0707";
            string naa = mCRC.GetChecksum(msg.Substring(1));
            msg += naa;
            SendOverUDP(mFrontTractorIPaddress, msg);
            if (null != mTranceiver)
            {
                mTranceiver.FromGUI(msg);
            }
            ToTerminal(msg);

            // Relay values
            msg = "$1908";
            naa = mCRC.GetChecksum(msg.Substring(1));
            msg += naa;
            SendOverUDP(mFrontTractorIPaddress, msg);
            if (null != mTranceiver)
            {
                mTranceiver.FromGUI(msg);
            }
            ToTerminal(msg);

            // Proportonal valve
            msg = "$1E74";
            naa = mCRC.GetChecksum(msg.Substring(1));
            msg += naa;
            SendOverUDP(mFrontTractorIPaddress, msg);
            if (null != mTranceiver)
            {
                mTranceiver.FromGUI(msg);
            }
            ToTerminal(msg);

     
            timerOnConnect.Stop();

        }

        private void tabControlFrontTractor_MouseDown(object sender, MouseEventArgs e)
        {
            //ContextMenuStrip menuStrip = new ContextMenuStrip();
            //ToolStripMenuItem menuItem = new ToolStripMenuItem("Exit");
            //menuItem.Click += new EventHandler(menuItem_Click);
            //menuItem.Name = "Exit";
            //menuStrip.Items.Add(menuItem);
            //this.ContextMenuStrip = menuStrip;
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog(); ;
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.
                checkBoxFrontBackward.FlatAppearance.CheckedBackColor = colorDialog1.Color;
                checkBoxFrontForward.FlatAppearance.CheckedBackColor = colorDialog1.Color;
                checkBoxStop.FlatAppearance.CheckedBackColor = colorDialog1.Color;

                checkBoxRearBackward.FlatAppearance.CheckedBackColor = colorDialog1.Color;
                checkBoxRearForward.FlatAppearance.CheckedBackColor = colorDialog1.Color;
                checkBoxHighGear.FlatAppearance.CheckedBackColor = colorDialog1.Color;
                
                checkBoxDiffLock.FlatAppearance.CheckedBackColor = colorDialog1.Color;
                checkBoxExpandFrontWheels.FlatAppearance.CheckedBackColor = colorDialog1.Color;
                checkBoxExpandBackWheels.FlatAppearance.CheckedBackColor = colorDialog1.Color;
                
                checkBoxOnline.FlatAppearance.CheckedBackColor = colorDialog1.Color;





            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            DialogResult result = fontDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.
                checkBoxFrontBackward.Font = fontDialog1.Font;
                checkBoxFrontForward.Font = fontDialog1.Font;
                checkBoxStop.Font = fontDialog1.Font;

                checkBoxRearBackward.Font = fontDialog1.Font;
                checkBoxRearForward.Font = fontDialog1.Font;
                checkBoxHighGear.Font = fontDialog1.Font;

                checkBoxDiffLock.Font = fontDialog1.Font;
                checkBoxExpandFrontWheels.Font = fontDialog1.Font;
                checkBoxExpandBackWheels.Font = fontDialog1.Font;

                checkBoxOnline.Font = fontDialog1.Font;

            }
        }

        private void timerRelayStatus_Tick(object sender, EventArgs e)
        {


            //return;
            // Relay values
            string msg = "$1908";
            string naa = mCRC.GetChecksum(msg.Substring(1));
            msg += naa;
            SendOverUDP(mFrontTractorIPaddress, msg);
            if (null != mTranceiver)
            {
                mTranceiver.FromGUI(msg);
            }
            ToTerminal(msg);
        }

        private void tabPageAbout_Click(object sender, EventArgs e)
        {

        }

        private void btnResetPlot_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you really want to reset the plot?", "naa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                double min = plot1.XAxes[0].Max;
                for (int i = 0; i < plot1.Channels.Count; i++)
                {
                    plot1.Channels[i].Clear();
                }

                plot1.XAxes[0].Min = min;

            }
        }
        private void chkToolBar1_CheckedChanged(object sender, EventArgs e)
        {
            //Properties.Settings.Default.ToolBar1 = chkToolBar1.Checked;
            //Properties.Settings.Default.Save();
            plotToolBarStandard1.Visible = chkToolBar1.Checked;
        }

        private void chkGrid1V_CheckedChanged(object sender, EventArgs e)
        {
            //Properties.Settings.Default.GridLinesV = chkGrid1V.Checked;
            //Properties.Settings.Default.Save();
            for (int i = 0; i < plot1.Channels.Count; i++)
            {
                plot1.Channels[i].YAxis.GridLines.Visible = chkGrid1V.Checked;
            }
        }

        private void chkGrid1H_CheckedChanged(object sender, EventArgs e)
        {
            //Properties.Settings.Default.GridLinesH = chkGrid1H.Checked;
            //Properties.Settings.Default.Save();
            for (int i = 0; i < plot1.Channels.Count; i++)
            {
                plot1.Channels[i].XAxis.GridLines.Visible = chkGrid1H.Checked;
            }
        }

        private void PlotSpan_ValueChanged(object sender, EventArgs e)
        {
            //Properties.Settings.Default.XSpan = (int)PlotSpan.Value;
            //Properties.Settings.Default.Save();
            plot1.XAxes[0].Span = SpanXaxis();
        }

        private void checkBoxNewHydraulicBlock_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.NewHydraulicBlock = checkBoxNewHydraulicBlock.Checked;
            Properties.Settings.Default.Save();
            if (checkBoxNewHydraulicBlock.Checked)
            {
                toolStripStatusLabel2.Text = strHydraulicBlock;
            }
            else
            {
                toolStripStatusLabel2.Text = "";
            }
        }

        private void timerEnableButtons_Tick(object sender, EventArgs e)
        {
            checkBoxFrontBackward.Enabled = true;
            checkBoxFrontForward.Enabled = true;
            checkBoxStop.Enabled = true;
            checkBoxRearBackward.Enabled = true;
            checkBoxRearForward.Enabled = true;
            checkBoxHighGear.Enabled = true;
            checkBoxDiffLock.Enabled = true;
            timerEnableButtons.Stop();
        }

        private void checkBoxFrontTractorUDPEnabled_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.UseUDP = checkBoxFrontTractorUDPEnabled.Checked;
            Properties.Settings.Default.Save();
        }

        private void DebugTimer_Tick(object sender, EventArgs e)
        {
#if DEBUG
            int mask = 0x0038;
            mask |= 0x0200;
            mask |= 0x0100;

            mask |= 0x0001;
            mask |= 0x0004;
            mask |= 0x0002;




            DecodeServerDATA("IO=" + mask.ToString());

#endif
        }

        private void comboBoxSerialLoadCell_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string port = comboBoxSerialLoadCell_1.SelectedItem.ToString();
            Properties.Settings.Default.SerialPortLoadCell1 = port;
            Properties.Settings.Default.Save();
        }

        private void comboBoxSerialLoadCell_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string port = comboBoxSerialLoadCell_2.SelectedItem.ToString();
            Properties.Settings.Default.SerialPortLoadCell2 = port;
            Properties.Settings.Default.Save();
        }

        private void comboBoxSerialLoadCell_1_DropDown(object sender, EventArgs e)
        {
            string[] ports = GetValues();
            comboBoxSerialLoadCell_1.Items.Clear();
            foreach (string xx in ports)
            {
                if (comboBoxSerialLoadCell_1.SelectedItem != null && xx != comboBoxSerialLoadCell_1.SelectedItem.ToString())
                {
                    comboBoxSerialLoadCell_1.Items.Add(xx);
                }
                else
                if (comboBoxSerialLoadCell_1.SelectedItem == null)
                {
                    comboBoxSerialLoadCell_1.Items.Add(xx);
                }
            }
        }

        private void checkBoxShowHighGear_CheckedChanged(object sender, EventArgs e)
        {
            checkBoxHighGear.Enabled = checkBoxShowHighGear.Checked;
      //      checkBoxHighGear.Visible = checkBoxShowHighGear.Checked;
        }

      

        private void comboBoxSerialLoadCell_2_DropDown(object sender, EventArgs e)
        {
            string[] ports = GetValues();
            comboBoxSerialLoadCell_2.Items.Clear();
            foreach (string xx in ports)
            {
                if (comboBoxSerialLoadCell_2.SelectedItem != null && xx != comboBoxSerialLoadCell_2.SelectedItem.ToString())
                {
                    comboBoxSerialLoadCell_2.Items.Add(xx);
                }
                else
                if (comboBoxSerialLoadCell_2.SelectedItem == null)
                {
                    comboBoxSerialLoadCell_2.Items.Add(xx);
                }
            }
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = fontDialog1.ShowDialog();
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.
  
                TableLayoutControlCollection cl = tableLayoutPanelStatus.Controls;
    
                foreach (Control c in cl)
                {
                    try
                    {


                        TextBox naa = (TextBox)c;
                        if (naa != null)
                        {
                            naa.Font = fontDialog1.Font;
                        }
                    }
                    catch
                    {

                    }

                }

            }
        }

        private void backgroundColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog(); ;
            // See if user pressed ok.
            if (result == DialogResult.OK)
            {
                // Set form background to the selected color.
                TableLayoutControlCollection cl = tableLayoutPanelStatus.Controls;
                              
                tableLayoutPanelStatus.GetControlFromPosition(1, 1).BackColor = colorDialog1.Color;
                tableLayoutPanelStatus.GetControlFromPosition(1, 2).BackColor = colorDialog1.Color;
                tableLayoutPanelStatus.GetControlFromPosition(1, 3).BackColor = colorDialog1.Color;

                tableLayoutPanelStatus.GetControlFromPosition(3, 1).BackColor = colorDialog1.Color;
                tableLayoutPanelStatus.GetControlFromPosition(3, 2).BackColor = colorDialog1.Color;
                tableLayoutPanelStatus.GetControlFromPosition(3, 3).BackColor = colorDialog1.Color;


                tableLayoutPanelStatus.GetControlFromPosition(5, 1).BackColor = colorDialog1.Color;
                tableLayoutPanelStatus.GetControlFromPosition(5, 2).BackColor = colorDialog1.Color;


                tableLayoutPanelStatus.GetControlFromPosition(7, 1).BackColor = colorDialog1.Color;
                tableLayoutPanelStatus.GetControlFromPosition(7, 2).BackColor = colorDialog1.Color;

            }
        }
    }
}
