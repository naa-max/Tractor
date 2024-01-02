using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace TractorControl.Controls
{
   public partial class Terminal : UserControl
   {
      //private const int TERMINAL_MAX_SIZE = 50000;
      //private const int TERMINAL_DITCH_SIZE = 45000;

      //private const int CAPACITY = 10000;

      private const int TERMINAL_MAX_SIZE   = 5000;
      private const int TERMINAL_DITCH_SIZE = 4500;
      private const int CAPACITY = 1000;

      
      
      private StringBuilder mStringBuilder;

      public Terminal()
      {
         InitializeComponent();
         FlushTerminalWindow();
         txtTerminal.Font = TerminalFont;
      }

      public Font TerminalFont { get { return txtTerminal.Font; } set { txtTerminal.Font = value; } }

      public void WriteToMonitor(String message)
      {
          if (mStringBuilder == null)
          {
              return;
          }
         try
         {

            if (mStringBuilder != null)
            {

                if (mStringBuilder.Length + message.Length > TERMINAL_MAX_SIZE)
                {
                    mStringBuilder.Remove(0, TERMINAL_DITCH_SIZE);
                }

               // char [] trim = {'\0'};
               // message = message.Trim(trim);
                mStringBuilder.AppendLine(message);
                txtTerminal.Text = mStringBuilder.ToString();
                txtTerminal.SelectionStart = txtTerminal.TextLength - 1;
                txtTerminal.ScrollToCaret();
            }
         }
         catch {
             string err = "hmhm";
         }
      }

      public void FlushTerminalWindow()
      {
         try
         {
            mStringBuilder = null;
            txtTerminal.Text = "";
            txtTerminal.MaxLength = TERMINAL_MAX_SIZE;
            mStringBuilder = new StringBuilder(CAPACITY, TERMINAL_MAX_SIZE);
         }
         catch { }
      }

      private void OnClearWindow(object sender, EventArgs e)
      {
         FlushTerminalWindow();
      }

      private void OnDoubleClick(object sender, EventArgs e)
      {
         txtTerminal.SelectAll();
      }

   }
}
