using System;
using System.Threading;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Linq;
using System.Text;
using System.ComponentModel;

using System.Net;
using System.Net.Sockets;
namespace TractorControl.Communication
{

    public class UPDReader : TractorControl.Diverse.AsyncUtils.AsyncOperation
    {
        public event Action<string> UDPMessage;
        string mFrontTractorIPaddress = "192.168.0.50";
        string mRearTractorIPaddress = "";
        int UDP_PORT = 11000;
        Socket mSocket;
        public UPDReader(ISynchronizeInvoke isi)
			: base(isi)
        {
            InitUDP();
        }
        void InitUDP()
        {
            mSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            mSocket.EnableBroadcast = true;
            mSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            mSocket.Bind(new IPEndPoint(IPAddress.Any, UDP_PORT));

        }
        public void SendOverUDP(string ipAddress, string data)
        {
            try
            {
                IPAddress broadcast = IPAddress.Parse(ipAddress);
                // Must add + "\r\n" since we use the same decoder as the serial on the target (which use "\r\n" as EOM)
                byte[] sendbuf = Encoding.ASCII.GetBytes(data + "\r\n");
                EndPoint ep = new IPEndPoint(broadcast, UDP_PORT);
                mSocket.SendTo(sendbuf, ep);
            }
            catch
            {

            }
        }

        protected override void DoWork()
        {
            Thread.CurrentThread.Name = "My Xcvr worker";
            //LastError = "";


            try
            {
               
             
            }
            catch (Exception ex)
            {
                //LastError = ex.Message.ToString(); //"Some error ocurred when the COM port was opened.";
                //throw new Exception(LastError);
            }

            try
            {
               // mSerialPort.Open();
            }
            catch (Exception ex)
            {
                //LastError = ex.Message.ToString(); //"Some error ocurred when the COM port was opened.";
                //throw new Exception(LastError);
            }

            try
            {
                DoOperation();
            }
            catch (Exception ex)
            {
                //LastError = ex.Message + ((null != ex.InnerException) ? (System.Environment.NewLine + ex.InnerException.Message) : "");
                //throw new Exception(LastError);
            }
            finally
            {
                //LastError = "Last";
            }
            try
            {
                //mSerialPort.Close();
            }
            catch (Exception ex)
            {
                //LastError = string.IsNullOrEmpty(LastError) ? ex.Message : (LastError + ". " + ex.Message);
                //throw new Exception(LastError);
            }

            if (CancelRequested)
            {
                AcknowledgeCancel();
            }
        }



        private void DoOperation()
        {
            byte[] txData = Encoding.ASCII.GetBytes("Ping");
            byte[] rxData = new byte[1000];
            EndPoint ipEndPoint = new IPEndPoint(IPAddress.Broadcast, UDP_PORT);
            mSocket.SendTo(txData, txData.Length, SocketFlags.None, ipEndPoint);
            while (true)
            {
                Thread.Sleep(10);
                try
                {
                    // mSocket.SendTo(txData, txData.Length, SocketFlags.None, ipEndPoint);
                    int received = mSocket.ReceiveFrom(rxData, ref ipEndPoint);
                    if (received > 0)
                    {
                        string naa = Encoding.ASCII.GetString(rxData, 0, received);
                        //  UpdateTerm2(naa);
                        //  SendToTerm2(naa);
                    }
                }
                catch
                {

                }
                Thread.Sleep(30);
            }

        }
        void ReadFromServer()
        {
            byte[] rxData = new byte[1000];
            EndPoint ipEndPoint = new IPEndPoint(IPAddress.Broadcast, UDP_PORT);
            //mSocket.SendTo(txData, txData.Length, SocketFlags.None, ipEndPoint);
            while (true)
            {
                //string msg = "$14," + numericUpDownPing.Value.ToString();
                //string crc = mCRC.GetChecksum(msg.Substring(1));
                //msg += crc;
                //SendOverUDP(mFrontTractorIPaddress, msg);


                //NAA1();
                Thread.Sleep(10);
                try
                {
                    // mSocket.SendTo(txData, txData.Length, SocketFlags.None, ipEndPoint);
                    int received = mSocket.ReceiveFrom(rxData, ref ipEndPoint);
                    if (received > 0)
                    {
                        string naa = Encoding.ASCII.GetString(rxData, 0, received);
                        //UpdateTerm2(naa);
                        //SendToTerm2(naa);
                    }
                }
                catch
                {

                }
                Thread.Sleep(30);
            }
        }
    }
}
