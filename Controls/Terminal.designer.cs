namespace TractorControl.Controls
{
   partial class Terminal
   {
      /// <summary> 
      /// Required designer variable.
      /// </summary>
      private System.ComponentModel.IContainer components = null;

      /// <summary> 
      /// Clean up any resources being used.
      /// </summary>
      /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
      protected override void Dispose(bool disposing)
      {
         if (disposing && (components != null))
         {
            components.Dispose();
         }
         base.Dispose(disposing);
      }

      #region Component Designer generated code

      /// <summary> 
      /// Required method for Designer support - do not modify 
      /// the contents of this method with the code editor.
      /// </summary>
      private void InitializeComponent()
      {
         System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Terminal));
         this.txtTerminal = new System.Windows.Forms.TextBox();
         this.contextMenuEventLog = new System.Windows.Forms.ContextMenuStrip();
         this.tsmiClearEventLog = new System.Windows.Forms.ToolStripMenuItem();
         this.contextMenuEventLog.SuspendLayout();
         this.SuspendLayout();
         // 
         // txtTerminal
         // 
         this.txtTerminal.BackColor = System.Drawing.Color.White;
         this.txtTerminal.ContextMenuStrip = this.contextMenuEventLog;
         this.txtTerminal.Dock = System.Windows.Forms.DockStyle.Fill;
         this.txtTerminal.Location = new System.Drawing.Point(0, 0);
         this.txtTerminal.MaxLength = 300000;
         this.txtTerminal.Multiline = true;
         this.txtTerminal.Name = "txtTerminal";
         this.txtTerminal.ReadOnly = true;
         this.txtTerminal.ScrollBars = System.Windows.Forms.ScrollBars.Both;
         this.txtTerminal.Size = new System.Drawing.Size(353, 241);
         this.txtTerminal.TabIndex = 0;
         this.txtTerminal.DoubleClick += new System.EventHandler(this.OnDoubleClick);
         // 
         // contextMenuEventLog
         // 
         this.contextMenuEventLog.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiClearEventLog});
         this.contextMenuEventLog.Name = "contextMenuStripEx1";
         this.contextMenuEventLog.Size = new System.Drawing.Size(151, 26);
         // 
         // tsmiClearEventLog
         // 
         this.tsmiClearEventLog.Image = ((System.Drawing.Image)(resources.GetObject("tsmiClearEventLog.Image")));
         this.tsmiClearEventLog.Name = "tsmiClearEventLog";
         this.tsmiClearEventLog.Size = new System.Drawing.Size(150, 22);
         this.tsmiClearEventLog.Text = "Flush content";
         this.tsmiClearEventLog.Click += new System.EventHandler(this.OnClearWindow);
         // 
         // Terminal
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.Controls.Add(this.txtTerminal);
         this.Name = "Terminal";
         this.Size = new System.Drawing.Size(353, 241);
         this.contextMenuEventLog.ResumeLayout(false);
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion

      private System.Windows.Forms.TextBox txtTerminal;
      private System.Windows.Forms.ContextMenuStrip contextMenuEventLog;
      private System.Windows.Forms.ToolStripMenuItem tsmiClearEventLog;
   }
}
