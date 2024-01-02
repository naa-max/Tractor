using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel; // For "ISynchronizeInvoke"
using System.IO.Ports;
using System.IO;
using System.Threading;

using System.Text.RegularExpressions;

namespace TractorControl.Communication
{

	public class SequenceItem
	{
		public String mCmd;
		public int mDelay;
		public SequenceItem(string msg, int delay)
		{
			mCmd = msg;
			mDelay = delay;
		}

	}
	public sealed class Transceiver : TractorControl.Diverse.AsyncUtils.AsyncOperation
	{

		#region Fields

		private String mLastError;
		private Object mLock;


		private SerialPort mSerialPort;
		private List<string> mPollList; // Contains the polling items
		private List<string> mHighPriList;  // For direct commands

		#endregion

		//public Action action;
		
		public event Action<string> RawMessage;

	
		public event Action<int, string> CurrentMessage; 
		
		public event Action<string> DebugMessage;

		int mPollIndex = 0;
		int mMsgCount = 0;
		int mParseError = 0;

		

		DateTime mLastSample = DateTime.Now;
		int mPollPeriod = 20;	
		bool mPollingEnabled = true;
        int mBaudRate = 115200;
		public bool PollingEnabled
		{
			get { return mPollingEnabled; }
			set { mPollingEnabled = value; }
		}
		
		public int PollPeriod
		{
			get { return mPollPeriod; }
			set { mPollPeriod = value; }
		}
        public int BaudRate
        {
            get { return mBaudRate; }
            set { mBaudRate = value; }
        }
        public void SetPollPeriod(int val)
		{
			PollPeriod = val;
			//mSerialPort.ReadTimeout = val;  // Denne er feil, endra i 4.1.0.0
		}
		public void SetSerialTimeout(int val)
		{
			mSerialPort.ReadTimeout = val;
		}
	
		public Transceiver(ISynchronizeInvoke isi)
			: base(isi)
		{
			mLastError = "";		
			mLock = new Object();			
			mPollList = new List<string>();
			mHighPriList = new List<string>();      
            InitPollList();		
		}

        

		public void InitPollList()
		{
		}

		void NextMessage()
		{
			lock (mLock)
			{
				try
				{
					string msg = popMessage();
					if (null != msg)
					{
                        if (PollingEnabled == false)
                        {
                            return;
                        }


                        //OnRawMessage(mMsgCount + " >> " + msg);  // Test for 6 dual
                        mSerialPort.WriteLine(msg);
                      
						mMsgCount++;
						mMsgCount %= 100;
						//Thread.Sleep(10);
					}

				}
				// This exception is expected and will often ocurr - it's normal and shall just be ignored
				catch (System.TimeoutException)
				{
					mSerialPort.Close();
					mSerialPort.Open();
				}
				catch (Exception ex)
				{
					mLastError = "Failed during Read of COM port!";
					throw new Exception(mLastError, ex);
				}
			}
		}

		public void Poll(Object state)
		{
			NextMessage();
		}
		public String LastError
		{
			get
			{
				lock (mLock)
				{
					return mLastError;
				}
			}
			set
			{
				lock (mLock)
				{
					mLastError = value;
				}
			}
		}

		public void FromGUI(string message)
		{
            if (PollingEnabled == false)
            {
                OnRawMessage("##(from GUI) >> " + " polling is disabled\n");
                return;
            }
			lock (mLock)
			{
				mHighPriList.Add(message);  
			}
        }
		private void AddTxMessage(string message)
		{
			lock (mLock)
			{
				mPollList.Add(message);
			}
		}

		private string popMessage()
		{
			string message = null;

			lock (mLock)
			{
				if (0 != mHighPriList.Count)
				{
					message = mHighPriList[0];
					mHighPriList.RemoveAt(0);
					return message;
				}
				else
                if (mPollList.Count > 0)
				{
					message = mPollList[mPollIndex % mPollList.Count];
					mPollIndex++;
				}
				return message;
			}
		}

		protected override void DoWork()
		{
			Thread.CurrentThread.Name = "My Xcvr worker";
			LastError = "";
		

			try
			{
				mSerialPort = new SerialPort();
				mSerialPort.PortName = Diverse.Me.Settings.Default.ComPort.ComPort;
                mSerialPort.DataBits = 8;
                mSerialPort.Parity = Parity.None;
                mSerialPort.StopBits = StopBits.One;
                mSerialPort.Handshake = Handshake.None;
                mSerialPort.NewLine = "\r\n";
                //mSerialPort.BaudRate = 115200; 
                mSerialPort.BaudRate = BaudRate; 


                //mSerialPort.ReadTimeout = PollPeriod; // ms
                mSerialPort.ReadTimeout = 50; // ms
			    


				mLastSample = DateTime.Now;

				//     AutoResetEvent autoEvent = new AutoResetEvent(true);
				//     mTimer1 = new Timer(Poll, autoEvent, PollPeriod, PollPeriod);
			}
			catch (Exception ex)
			{
				LastError = ex.Message.ToString(); //"Some error ocurred when the COM port was opened.";
				throw new Exception(LastError);
			}

			try
			{
				mSerialPort.Open();
			}
			catch (Exception ex)
			{
				LastError = ex.Message.ToString(); //"Some error ocurred when the COM port was opened.";
				throw new Exception(LastError);
			}

			try
			{
				DoOperation();
			}
			catch (Exception ex)
			{
				LastError = ex.Message + ((null != ex.InnerException) ? (System.Environment.NewLine + ex.InnerException.Message) : "");
				throw new Exception(LastError);
			}
			finally
			{
				LastError = "Last";
			}
			try
			{
				mSerialPort.Close();
			}
			catch (Exception ex)
			{
				LastError = string.IsNullOrEmpty(LastError) ? ex.Message : (LastError + ". " + ex.Message);
				throw new Exception(LastError);
			}

			if (CancelRequested)
			{
				AcknowledgeCancel();
			}
		}



		private void DoOperation()
		{
			int nrOfMsgs = 0;
			string rcv = "";

			while (!CancelRequested)
			{
				try
				{
					DateTime naa = DateTime.Now;
					NextMessage();
					rcv = mSerialPort.ReadLine();
					nrOfMsgs++;
					Thread.Sleep(10);
					if (rcv == null)
					{
						//  OnDebug("rcv == NULL");
					}
					else
					if (rcv != "OK" && rcv != "")
					{
						if (rcv.StartsWith("ERROR"))
						{

						}
						OnRawMessage(rcv);
					}
					else
					{
						mParseError++;
						OnDebug("Count=" + mParseError + "data=" + rcv);
						// OnRawMessage(rcv);
					}
				}


				catch (System.TimeoutException)
				{

					//timeOutDetected = true;
					// Timeout - send next request
				}


				catch (Exception ex)
				{
					mLastError = "Failed during Read of COM port!";
					//    throw new Exception(mLastError, ex);
				}
			}
			mLastError = "Return";

		}
		
		private void OnRawMessage(string value)
		{
			lock (this)
			{
				FireAsync(RawMessage, value);
			}
		}

		private void OnCurrent(int motor, string value)
		{
			// Check if it is a 6inch crawler type or regular
			string[] words = value.Split(',');
			if (words.Length == 3)
			{
                if (motor < 1 || motor > 2)
                {
                    return;
                }
				try
				{
                    
					for (int i = 0; i < 3; i++)
					{
						string val = words[i];             
						lock (this)
						{
							FireAsync(CurrentMessage, (motor-1)*3 + i + 1, val);
						}
					}
				}
				catch
				{
					;
				}
			}
			else
			{
				lock (this)
				{
					FireAsync(CurrentMessage, motor, value);
				}
			}
		}
       
		
		private void OnDebug(string value)
		{
			lock (this)
			{
				FireAsync(DebugMessage, value);
			}
		}
	}
}
