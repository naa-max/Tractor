using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using System.IO;


namespace TractorControl
{
    public class DataLogger
    {
        bool mIncludeDate;
        // Variables to hold the state of the system
        // Used to add to the log
        CrawlerState mState;
        string mCrawlerLogsDirectory = @"C:\KTN\TractorLogs";

        public const string mCurrentLabel = "CURRENT";
        public const string mActualRPMLabel = "RPM";
        public const string mAppliedRPMLabel = "APPLIED RPM";
        public const string mActualTemperatureLabel = "TEMPERATURE";
        public const string mIOLabel = "IO";
        public const string mMotorEnabledLabel = "MOTOR_EN";

        int msCounter = 0; // Used to give each file entry a unique time

        string mSwBuildTime;
        string mSwVersion;
        DateTime mLastSample = DateTime.Now;

       
        public bool IncludeDate
        {
            get { return mIncludeDate; }
            set { mIncludeDate = value; }
        }

   

        public enum CrawlerState { IDLE = 0, FWD, BACK };

        public DataLogger()
        {
            Directory.CreateDirectory(mCrawlerLogsDirectory);

            Assembly asm = Assembly.GetExecutingAssembly();
            mSwBuildTime = ((AssemblyTrademarkAttribute)AssemblyTrademarkAttribute.GetCustomAttribute(asm, typeof(AssemblyTrademarkAttribute))).Trademark;
            String copyright = ((AssemblyCopyrightAttribute)AssemblyCopyrightAttribute.GetCustomAttribute(asm, typeof(AssemblyCopyrightAttribute))).Copyright;
            String company = ((AssemblyCompanyAttribute)AssemblyCompanyAttribute.GetCustomAttribute(asm, typeof(AssemblyCompanyAttribute))).Company;


            String version = asm.GetName().Version.ToString();
            String[] ver = version.Split('.');
            //lblVersion.Text = "Version " + ((4 == ver.Length) ? (ver[ 0 ] + "." + ver[ 1 ] + "." + ver[ 2 ]) : version);

            mSwVersion = "Version " + ((4 == ver.Length) ? (ver[0] + "." + ver[1] + "." + ver[2]) : version);
            DateTime buildDate = new FileInfo(Assembly.GetExecutingAssembly().Location).LastWriteTime;
            mSwBuildTime = "Build time: " + buildDate.ToString();
        }
        public void SaveLogData(string name, string value)
        {
            string logDate = LogDate();
            string subDir = @"DataLogs\" + logDate;
            string yyy = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string logName = name + ".txt";
            bool addHeader = false;
            String filePath = Path.Combine(mCrawlerLogsDirectory, subDir);
            string fileName = filePath + @"/" + logName;
            try
            {
                // Determine whether the directory exists.
                if (Directory.Exists(filePath))
                {
                    addHeader = false;
                }
                else
                {
                    // Try to create the directory
                    DirectoryInfo di = Directory.CreateDirectory(filePath);
                    addHeader = true;
                }

                // Check if file exists in order to add first line info in the log file before data
                if (File.Exists(fileName))
                {
                    addHeader = false;
                }
                else
                {
                    addHeader = true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("The process failed: {0}", e.ToString());
            }
            finally { }

            try
            {
                System.IO.StreamWriter sWriter;
                sWriter = new StreamWriter(fileName, true, System.Text.Encoding.ASCII);
                DateTime nn = DateTime.Now;
                msCounter++;
                msCounter = msCounter % 10;
                nn = nn.AddMilliseconds((double)msCounter); // TO avoid that last 10 samples will have same time just in there are calls within same ms...
                nn.ToLocalTime();

                if (addHeader == true)
                {
                    sWriter.WriteLine(mSwVersion + " built at " + mSwBuildTime);
                    sWriter.WriteLine(name.ToString() + ", " + nn.ToLongDateString() + "," + nn.ToString("HH:mm:ss.fff"));
                    sWriter.WriteLine();
                }

                if (IncludeDate)
                {
                    sWriter.WriteLine(nn.ToShortDateString() + "," + nn.ToString("HH:mm:ss.fff") + "," + value);
                }
                else
                {
                    sWriter.WriteLine(nn.ToString("HH:mm:ss.fff") + "," + value);
                }
                sWriter.Close();
            }
            catch (IOException ex)
            {
                // MessageBox.Show("No File selected!");
            }
        }
        string LogDate()
        {
            return DateTime.Now.ToString("yyyy-MM-dd");
        }
        public void SaveEventLogData(string logItem)
        {
            string logDate = LogDate();
            string subDir = @"EventLogs\" + logDate;
            String filePath = Path.Combine(mCrawlerLogsDirectory, subDir);

            try
            {
                // Determine whether the directory exists.
                if (Directory.Exists(subDir))
                {
                }
                else
                {
                    // Try to create the directory.
                    DirectoryInfo di = Directory.CreateDirectory(filePath);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("The process failed: {0}", e.ToString());
            }
            finally { }

            try
            {
                System.IO.StreamWriter sWriter;

                string fileName = filePath + @"/" + "EventLog.txt";
                sWriter = new StreamWriter(fileName, true, System.Text.Encoding.ASCII);
                DateTime nn = DateTime.Now;
                nn.ToLocalTime();
                if (IncludeDate)
                {
                    sWriter.WriteLine(nn.ToShortDateString() + "," + nn.ToString("HH:mm:ss.FFF") + "," + logItem);
                }
                else
                {
                    sWriter.WriteLine(nn.ToString("HH:mm:ss.FFF") + "," + logItem);
                }
                sWriter.Close();
            }
            catch (IOException ex)
            {
                // MessageBox.Show("No File selected!");
            }
        }
        
        public void SaveLogData(string logItem)
        {
            double preciseDifference = (DateTime.Now - mLastSample).Seconds;
            if (preciseDifference < 3.0D)
            {
                return;
            }
            else
            {
                mLastSample = DateTime.Now;
            }
            
            string logDate = LogDate();
            string subDir = @"DataLogs\" + logDate;
            string yyy = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            String filePath = Path.Combine(mCrawlerLogsDirectory, subDir);
            try
            {
                // Determine whether the directory exists.
                if (Directory.Exists(subDir))
                {
                }
                else
                {
                    // Try to create the directory.
                    DirectoryInfo di = Directory.CreateDirectory(filePath);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("The process failed: {0}", e.ToString());
            }
            finally { }

            try
            {
                System.IO.StreamWriter sWriter;

                string fileName = filePath + @"/" + "Default.txt";
                sWriter = new StreamWriter(fileName, true, System.Text.Encoding.ASCII);
                // Check if file length is 0 - if yes add info about file version etc
                //sWriter.AutoFlush = true;
                sWriter.Flush();
                long length = sWriter.BaseStream.Length;
                if (length == 0)
                {
                    sWriter.WriteLine(mSwVersion);
                }

                DateTime nn = DateTime.Now;
                nn.ToLocalTime();
                if (IncludeDate)
                {
                    sWriter.WriteLine(nn.ToShortDateString() + "," + nn.ToString("HH:mm:ss.FFF") + "," + logItem);
                }
                else
                {
                    sWriter.WriteLine(nn.ToString("HH:mm:ss.FFF") + "," + logItem);
                }
                sWriter.Close();
            }
            catch (IOException ex)
            {
                // MessageBox.Show("No File selected!");
            }
        }
    }
}
