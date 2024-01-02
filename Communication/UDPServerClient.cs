using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace TractorControl.Communication
{
    public class UDPServerClient
    {
        const int SEND_PORT = 11000;
        const int RECEIVE_PORT = 11001;

        Thread mServer;
        Form1 mGUI;

        

        public UDPServerClient(Form1 gui)
        {
            mGUI = gui;

        }

        public void StartUDP()
        {
            mServer = new Thread(ReceiveNonePolledData);
            mServer.Start();
        }
        private void ReceiveNonePolledData()
        {
            Console.WriteLine("ReceiveNonePolledData()");
            Console.Beep(1500, 1000);

            //         return;


            //Creates a UdpClient for reading incoming data.
            UdpClient client=null;
            try
            {
                client = new UdpClient(RECEIVE_PORT);
                Console.Beep(500, 1000);
                return;

            }
            catch (SocketException e)
            {
                Console.Beep(100, 1000);
                mGUI.DecodeServerDATA(e.ToString());
            }
            client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);


            Random rnd = new Random();
            while (true)
            {
                try
                {
                    int freq = rnd.Next(1000) + 200;
             //       Console.Beep(freq, 500);
                    //     mGUI.DecodeServerDATA("TEST 1");
                    IPEndPoint RemoteIpEndPoint = new IPEndPoint(IPAddress.Any, 0);
                    // Blocks until a message returns on this socket from a remote host.
                    Byte[] receiveBytes = client.Receive(ref RemoteIpEndPoint);
                    string reply = Encoding.ASCII.GetString(receiveBytes);
                    //Console.WriteLine(reply);   
        //            mGUI.DecodeServerDATA(reply);

               //     Console.WriteLine("TS7500 - STATUS: (IP={0}, Port={1}, Data= {2})", RemoteIpEndPoint.Address.ToString(),
               //         RemoteIpEndPoint.Port.ToString(), reply.ToString());
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                }
                finally
                {
         //           receivingUdpClient.Close();
                }
            }
        }

        private static void SendOverUDP(string msg)
        {
            Byte[] sendBytes = Encoding.ASCII.GetBytes(msg);
            var client = new UdpClient(SEND_PORT);
            client.Client.ReceiveTimeout = 4000;
            try
            {
                IPEndPoint ep = new IPEndPoint(IPAddress.Parse("192.168.0.50"), SEND_PORT); // endpoint where server is listening
                client.Connect(ep);
                Console.WriteLine("Connect");
                // Send data
                Console.WriteLine("Send to TS7500: " + msg);
                client.Send(sendBytes, sendBytes.Length);
                // Then wait for the response
                IPEndPoint RemoteIpEndPoint = new IPEndPoint(IPAddress.Any, 0);
                Byte[] receiveBytes = client.Receive(ref RemoteIpEndPoint);
                string returnData = Encoding.ASCII.GetString(receiveBytes);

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

    }
}
