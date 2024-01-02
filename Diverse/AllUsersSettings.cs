using System;
using System.Xml.Serialization;

namespace TractorControl.Diverse.Me
{
   [Serializable]
   public class ComPortSettings
   {
      private String mComPort = "";
      private int mBaudRate = 115200;
      private String mParity = "None";
      private String mStopBits = "1";
      private String mFlowCtrl = "None";
      private int mDataBits = 8;

      public int DataBits
      {
         get { return mDataBits; }
         set { mDataBits = value; }
      }

      public String FlowControl
      {
         get { return mFlowCtrl; }
         set { mFlowCtrl = value; }
      }

      public String StopBits
      {
         get { return mStopBits; }
         set { mStopBits = value; }
      }

      public String Parity
      {
         get { return mParity; }
         set { mParity = value; }
      }

      public int BaudRate
      {
         get { return mBaudRate; }
         set { mBaudRate = value; }
      }

      public String ComPort
      {
         get { return mComPort; }
         set { mComPort = value.Trim(); }
      }

      public static System.IO.Ports.Parity getParityForString(String parity)
      {
         switch (parity.ToLower())
         {
            case "even": return System.IO.Ports.Parity.Even;
            case "odd": return System.IO.Ports.Parity.Odd;
            case "mark": return System.IO.Ports.Parity.Mark;
            case "space": return System.IO.Ports.Parity.Space;
         }
         return System.IO.Ports.Parity.None;
      }

      public static System.IO.Ports.StopBits getStopBitsForString(String stopBits)
      {
         switch (stopBits.ToLower())
         {
            case "1": return System.IO.Ports.StopBits.One;
            case "1.5": return System.IO.Ports.StopBits.OnePointFive;
            case "2": return System.IO.Ports.StopBits.Two;
         }
         return System.IO.Ports.StopBits.None;
      }

      public static System.IO.Ports.Handshake getHandshakeForString(String handshake)
      {
         switch (handshake.ToLower())
         {
            case "xon / xoff": return System.IO.Ports.Handshake.XOnXOff;
            case "hardware": return System.IO.Ports.Handshake.RequestToSend;
         }
         return System.IO.Ports.Handshake.None;
      }
   }

   [Serializable]
   public class DefaultSettings
   {
      ComPortSettings mComPort;
      public ComPortSettings ComPort
      {
         get { return mComPort; }
         set { mComPort = value; }
      }

      private bool mAValueSet;
      public bool AValueSet
      {
         get { return mAValueSet; }
         set { mAValueSet = value; }
      }

      private String mVersion;

      public String Version
      {
         get { return mVersion; }
         set { mVersion = value; }
      }

      //bool mFlush;
      //public bool Flush
      //{
      //   get { return mFlush; }
      //   set { mFlush = value; }
      //}
      public DefaultSettings()
      {
         mComPort = new ComPortSettings();
         mAValueSet = false;
         mVersion = "";
         mDiameterWheel = 10; // cm
         mMinFrequency = 4; // Hz
         mMaxFrequency = 60; // Hz
         mMinPropValve = 0; // %
         mMaxPropValve = 4095; // %
      }


      private double mDiameterWheel;

      public double DiameterWheel
      {
         get { return mDiameterWheel; }
         set { mDiameterWheel = value; }
      }

      private double mMinFrequency;
      public double MinFrequency
      {
         get { return mMinFrequency; }
         set { mMinFrequency = value; }
      }

      private double mMaxFrequency;
      public double MaxFrequency
      {
         get { return mMaxFrequency; }
         set { mMaxFrequency = value; }
      }

      private int mMinPropValve;
      public int MinPropValve
      {
         get { return mMinPropValve; }
         set { mMinPropValve = value; }
      }

      private int mMaxPropValve;
      public int MaxPropValve
      {
         get { return mMaxPropValve; }
         set { mMaxPropValve = value; }
      }
   }

   static public class Settings
   {
      static DefaultSettings mDefaultSettings = new DefaultSettings();
      static String mFilename = "settings.tilje.xml";

      static public DefaultSettings Default
      {
         get { return mDefaultSettings; }
         set { mDefaultSettings = value; }
      }

      static Settings()
      {
         Environment.SpecialFolder sp = Environment.SpecialFolder.CommonApplicationData;
         if (System.IO.Directory.Exists(Environment.GetFolderPath(sp)))
         {
            String tmp = Environment.GetFolderPath(sp) + "\\tctrl";
            if (!System.IO.Directory.Exists(tmp))
            {
               if (null != System.IO.Directory.CreateDirectory(tmp))
               {
                  mFilename = tmp + "\\" + mFilename;
               }
            }
            else
            {
               mFilename = tmp + "\\" + mFilename;
            }
         }
         Reload();
      }

      /// <summary>
      /// Stores the current values of the ALL USER application settings properties.
      /// </summary>
      static public void Save()
      {
         System.IO.Stream fstream = null;
         try
         {
            // "If a property or field returns an array, the extraTypes parameter specifies objects that can be inserted into the array."
            // Vi bruker ikke noe array her, så ctor'en under er obsolete (og følgelig utkommentert):
            //XmlSerializer xmlFormat = new XmlSerializer(typeof(DefaultSettings), new Type[] { typeof(ComPortSettings) });
            XmlSerializer xmlFormat = new XmlSerializer(typeof(DefaultSettings));
            fstream = new System.IO.FileStream(mFilename, System.IO.FileMode.Create, System.IO.FileAccess.Write, System.IO.FileShare.None);
            xmlFormat.Serialize(fstream, mDefaultSettings);
         }
         catch (Exception)
         {
         }
         finally
         {
            if (null != fstream)
            {
               fstream.Close();
            }
         }
      }

      /// <summary>
      /// Refreshes the ALL USER application settings property values from persistent storage
      /// </summary>
      static public void Reload()
      {
         System.IO.Stream fstream = null;
         try
         {
            fstream = System.IO.File.OpenRead(mFilename);
            // "If a property or field returns an array, the extraTypes parameter specifies objects that can be inserted into the array."
            // Vi bruker ikke noe array her, så ctor'en under er obsolete (og følgelig utkommentert):
            //XmlSerializer xmlFormat = new XmlSerializer(typeof(DefaultSettings), new Type[] { typeof(ComPortSettings) });
            XmlSerializer xmlFormat = new XmlSerializer(typeof(DefaultSettings));
            mDefaultSettings = (DefaultSettings)xmlFormat.Deserialize(fstream);
         }
         catch (System.InvalidOperationException)
         {
            //System.Diagnostics.Trace.WriteLine(ex.Message, "Mulig korrupt XML fil - ");
         }
         catch (Exception)
         {
            //System.Diagnostics.Trace.WriteLine(ex.Message, "Sannsynligvis manglende fil: ");

         }
         finally
         {
            if (null != fstream)
            {
               fstream.Close();
            }
         }
      }
   }
}
