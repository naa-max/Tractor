//#define TEST_WINDOWS_DRAWING
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D; // For SmoothingMode
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TractorControl.Controls
{
   public partial class MyButton : UserControl
   {

      public delegate void MyButtonClickDelegate(object sender, EventArgs e);
      public delegate void MyButtonPushStateChangedState(object sender, PushChangedEventArgs e);
      public event MyButtonClickDelegate MyButtonClick;
      public event MyButtonPushStateChangedState MyButtonPushStateChanged;


      bool mIsMouseDown;
      bool mIsMouseOver;
      bool mPushButtonDown;

      public MyButton()
      {
         InitializeComponent();
         SetStyle(ControlStyles.DoubleBuffer |
         ControlStyles.UserPaint |
         ControlStyles.AllPaintingInWmPaint,
         true);

         mEnabled = true;
      }


      private Image mImage;
      [
      Browsable(true),
      DesignerSerializationVisibility(DesignerSerializationVisibility.Visible),
      Category("Appearance"),
      Description("The Image ...")
      ]
      public Image Image { get { return mImage; } set { mImage = value; RefreshDisplay(); } }


      private string mText;
      [
      Browsable(true),
      DesignerSerializationVisibility(DesignerSerializationVisibility.Visible),
      Category("Appearance"),
      Description("The Font type of the description text")
      ]
      public override String Text { get { return mText; } set { mText = value; RefreshDisplay(); } }

      bool mPushButton;
      /// <summary>
      /// Indicates the state of the control.
      /// </summary>
      [
      Browsable(true),
      DesignerSerializationVisibility(DesignerSerializationVisibility.Visible),
      Category("Appearance"),
      Description("Indicates the state of the control.")
      ]
      public bool PushButton { get { return mPushButton; } set { mPushButton = value; mPushButtonDown = false; RefreshDisplay(); } }

      /// <summary>
      /// Refreshes the display by updating the control. This is the 
      /// refresh method during runtime and in the designer.
      /// </summary>
      public void RefreshDisplay()
      {
         Invalidate();
         this.Update();
      }

      private bool mEnabled;
      public bool ButtonEnabled
      {
         get { return mEnabled; }
         set 
         {
            if (mEnabled == value)
            {
               return;
            }
            mEnabled = value;
            OnMouseLeave(null, null);
            RefreshDisplay(); 
         
         }
      }

      public bool PressedState { get { return mPushButtonDown; } set { mPushButtonDown = value; RefreshDisplay(); } }


      #region Drawing stuff

      private Rectangle DeflateRect(Rectangle rect, int width, int height)
      {
         if (rect.IsEmpty)
         {
            return new Rectangle();
         }
         return new Rectangle(rect.X + (width / 2), rect.Y + (height / 2), rect.Width - width, rect.Height - height);
      }

      public void Draw(Graphics graphics)
      {
         if (ClientRectangle.Width <= 5 || ClientRectangle.Height <= 5)
         {
            return;
         }
         DrawStuff(graphics);
      }

      private void DrawStuff(Graphics graphics)
      {
         graphics.SmoothingMode = SmoothingMode.AntiAlias;
         try
         {
            if (!ButtonEnabled)
            {
               using (Pen pen = new System.Drawing.Pen(Color.FromArgb(0xad, 0xb2, 0xb5)))
               using (Brush brush1 = new SolidBrush(Color.White))
               using (Brush brush2 = new SolidBrush(Color.FromArgb(0xf4, 0xf4, 0xf4)))
               {

                  // NAA
               
                  int offset = 4;
#if !TEST_WINDOWS_DRAWING
                  DrawControlBorder(graphics, ClientRectangle, true, offset, brush1, pen, true, true, false);
#endif
                  Rectangle rect = DeflateRect(ClientRectangle, offset, offset);
#if !TEST_WINDOWS_DRAWING
                  graphics.FillRectangle(brush2, rect);
#endif
#if TEST_WINDOWS_DRAWING
                  ButtonRenderer.DrawButton(graphics, ClientRectangle, "", this.Font, TextFormatFlags.Bottom, false, System.Windows.Forms.VisualStyles.PushButtonState.Normal);
#endif
               }
            }
            else if (mIsMouseDown)
            {
               int offset = 4;
               Rectangle rect0 = DeflateRect(ClientRectangle, 2, 2);
               Rectangle rect = DeflateRect(ClientRectangle, offset, offset);

               int h = (int)((float)rect.Height / 2f);
               Rectangle rect2 = new System.Drawing.Rectangle(rect.X, rect.Top + h, rect.Width, rect.Height - h);

               PointF p1 = new System.Drawing.PointF(ClientRectangle.Left + 2, ClientRectangle.Top + 2);
               PointF p2 = new System.Drawing.PointF(ClientRectangle.Left + 2, ClientRectangle.Top + 2 + ClientRectangle.Height / 2);

               PointF p3 = new System.Drawing.PointF(rect2.Left, rect2.Top);
               PointF p4 = new System.Drawing.PointF(rect2.Left, rect2.Top + rect2.Height);

               using (Pen pen1 = new System.Drawing.Pen(Color.FromArgb(0x2c, 0x62, 0x8b), 2))
               using (Brush brush1 = new SolidBrush(Color.White))
               using (Brush brush2 = new SolidBrush(Color.FromArgb(0xe1, 0xf2, 0xfb)))
               using (Brush brush3 = new SolidBrush(Color.FromArgb(0x98, 0xd1, 0xef)))
               using (LinearGradientBrush gradA = new LinearGradientBrush(p1, p2, Color.FromArgb(0xe5, 0xf4, 0xfc), Color.FromArgb(0xc4, 0xe5, 0xf6)))
               using (LinearGradientBrush gradB = new LinearGradientBrush(p3, p4, Color.FromArgb(0x98, 0xd1, 0xef), Color.FromArgb(0x68, 0xb3, 0xdb)))
               {
                  DrawControlBorder(graphics, ClientRectangle, true, offset, brush1, pen1, true, true, false);
                  DrawControlBorder(graphics, rect0, true, offset, gradA, pen1, true, false, false);
                  DrawControlBorder(graphics, rect2, true, offset, gradB, pen1, true, false, true);
               }
            }
            else if (PushButton && mPushButtonDown)
            {
               using (Pen pen = new System.Drawing.Pen(Color.FromArgb(0x70, 0x70, 0x70)))
               using (Brush brush1 = new SolidBrush(Color.White))
               using (Brush brush2 = new SolidBrush(Color.FromArgb(0xff, 0xc4, 0x6b)))
               using (Brush brush3 = new SolidBrush(Color.FromArgb(0xfb, 0x8b, 0x3c)))
               {
                  int offset = 4;
                  DrawControlBorder(graphics, ClientRectangle, true, offset, brush1, pen, true, true, false);
                  Rectangle rect = DeflateRect(ClientRectangle, offset, offset);
                  graphics.FillRectangle(brush2, rect);
                  int h = (int)((float)rect.Height / 2.2f);
                  Rectangle rect2 = new System.Drawing.Rectangle(rect.X, rect.Top + h, rect.Width, rect.Height - h);
                  graphics.FillRectangle(brush3, rect2);
               }
            }
            else if (mIsMouseOver)
            {
               using (Pen pen = new System.Drawing.Pen(Color.FromArgb(0x3c, 0x7f, 0xb1)))
               using (Brush brush1 = new SolidBrush(Color.White))
               using (Brush brush2 = new SolidBrush(Color.FromArgb(0xdc, 0xf1, 0xfc)))
               using (Brush brush3 = new SolidBrush(Color.FromArgb(0xbc, 0xe5, 0xfc)))
               {
                  int offset = 4;
                  DrawControlBorder(graphics, ClientRectangle, true, offset, brush1, pen, true, true, false);
                  Rectangle rect = DeflateRect(ClientRectangle, offset, offset);
                  graphics.FillRectangle(brush2, rect);
                  int h = (int)((float)rect.Height / 2.2f);
                  Rectangle rect2 = new System.Drawing.Rectangle(rect.X, rect.Top + h, rect.Width, rect.Height - h);
                  graphics.FillRectangle(brush3, rect2);
               }
            }
            else
            {
               using (Pen pen = new System.Drawing.Pen(Color.FromArgb(0x70, 0x70, 0x70)))
               using (Brush brush1 = new SolidBrush(Color.White))

               using (Brush brush2 = (Text == "Emergency") ?  new SolidBrush(Color.Red) : new SolidBrush(Color.FromArgb(0xf4, 0xf4, 0xf4)))
               using (Brush brush3 = (Text == "Emergency") ? new SolidBrush(Color.Red) : new SolidBrush(Color.FromArgb(0xf4, 0xf4, 0xf4)))
              
               // using (Brush brush2 = new SolidBrush(Color.FromArgb(0xf2, 0xf2, 0xf2)))
               //using (Brush brush3 = new SolidBrush(Color.FromArgb(0xdd, 0xdd, 0xdd)))
               {
#if !TEST_WINDOWS_DRAWING
                  int offset = 4;
                  DrawControlBorder(graphics, ClientRectangle, true, offset, brush1, pen, true, true, false);
                  Rectangle rect = DeflateRect(ClientRectangle, offset, offset);
                  graphics.FillRectangle(brush2, rect);
                  int h = (int)((float)rect.Height / 2.2f);
                  Rectangle rect2 = new System.Drawing.Rectangle(rect.X, rect.Top + h, rect.Width, rect.Height - h);
                  graphics.FillRectangle(brush3, rect2);
#else
                  ButtonRenderer.DrawButton(graphics, ClientRectangle, "", this.Font, TextFormatFlags.Bottom, false, System.Windows.Forms.VisualStyles.PushButtonState.Normal);
#endif
               }
            }

            if (null != this.Image)
            {
               Point lok = new System.Drawing.Point(ClientRectangle.Left + ClientRectangle.Width / 2, ClientRectangle.Top + ClientRectangle.Height / 2);
               lok.Offset(-this.Image.Width / 2, -this.Image.Height / 2);
               float x = (ClientRectangle.Right - ClientRectangle.Width / 2) - (float)(this.Image.Width / 2);
               float y = (ClientRectangle.Bottom - ClientRectangle.Height / 2) - (float)(this.Image.Height / 2);
               graphics.DrawImage(this.Image, x, y, (float)this.Image.Width, (float)this.Image.Height);
            }
            else if (!string.IsNullOrEmpty(this.Text))
            {
               Size s = TextRenderer.MeasureText(this.Text, this.Font, new Size());
               Point lok = new System.Drawing.Point(ClientRectangle.Left + ClientRectangle.Width / 2, ClientRectangle.Top + ClientRectangle.Height / 2);
               lok.Offset(-s.Width / 2, -s.Height / 2);
               using (Brush brush = new SolidBrush(ButtonEnabled ? this.ForeColor : Color.FromArgb(0x55, 0x55, 0x55)))
               {   
                  graphics.DrawString(this.Text, this.Font, brush, lok.X, lok.Y);
               }
            }
         }
         catch { }
      }

      private void DrawControlBorder(Graphics graphics, Rectangle boundingArea, bool useRadius, float radius, Brush brush, Pen pen, bool drawfill, bool drawborder, bool flatTop)
      {
         Rectangle baseRect = new Rectangle(boundingArea.X, boundingArea.Y, boundingArea.Width - 1, boundingArea.Height - 1);
         if (useRadius)
         {
            using (System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath())
            {
               gp.StartFigure();
               if (!flatTop)
               {
                  gp.AddArc(baseRect.X, baseRect.Y, radius, radius, 180, 90);
               }
               else
               {
                  gp.AddArc(baseRect.X, baseRect.Y, 1, 1, 180, 90);
               }

               if (!flatTop)
               {
                  gp.AddArc(baseRect.X + baseRect.Width - radius, baseRect.Y, radius, radius, 270, 90);
               }
               else
               {
                  gp.AddArc(baseRect.X + baseRect.Width - 1, baseRect.Y, 1, 1, 270, 90);
               }
               gp.AddArc(baseRect.X + baseRect.Width - radius, baseRect.Y + baseRect.Height - radius, radius, radius, 0, 90);
               gp.AddArc(baseRect.X, baseRect.Y + baseRect.Height - radius, radius, radius, 90, 90);
               gp.CloseFigure();
               if (drawfill)
               {
                  graphics.FillPath(brush, gp);
               }
               if (drawborder)
               {
                  graphics.DrawPath(pen, gp);
               }
            }
         }
         else
         {
            graphics.FillRectangle(brush, baseRect);
            graphics.DrawRectangle(pen, baseRect);
         }
      }

      #endregion End of Drawing stuff

      #region Event handlers

      protected override void OnLoad(EventArgs e)
      {
         base.OnLoad(e);
      }

      private void OnPaint(object sender, PaintEventArgs e)
      {
         Draw(e.Graphics);
      }

      private void OnResize(object sender, EventArgs e)
      {
         RefreshDisplay();
      }

      private void OnMouseMove(object sender, MouseEventArgs e)
      {
         if (!ButtonEnabled)
         {
            return;
         }
         bool refresh = false;
         if (!mIsMouseOver)
         {
            mIsMouseOver = true;
            refresh = true;
         }

         //System.Diagnostics.Trace.WriteLine("Refresh: " + refresh.ToString());
         if (!mIsMouseDown && refresh)
         {
            RefreshDisplay();
         }
      }

      private void OnMouseDown(object sender, MouseEventArgs e)
      {
         if (!ButtonEnabled)
         {
            return;
         }
         if (!mIsMouseDown)
         {
            mIsMouseDown = true;
            if (PushButton)
            {
               mPushButtonDown = !mPushButtonDown;
               if (null != MyButtonPushStateChanged)
               {
                  MyButtonPushStateChanged(this, new PushChangedEventArgs(mPushButtonDown));
               }
            }
            RefreshDisplay();
         }
      }

      private void OnMouseUp(object sender, MouseEventArgs e)
      {
         if (!ButtonEnabled)
         {
            return;
         }
         try
         {

            //if (e.X>0 && e.y)

            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(ClientRectangle);
            if (path.IsVisible(new Point(e.X, e.Y)) && (null != MyButtonClick))
            {
               MyButtonClick(this, e);
            }

         }
         catch { }
         //if (mIsMouseDown && (null != MyButtonClick))
         //{
         //   MyButtonClick(this, e);
         //}
         mIsMouseDown = false;
         RefreshDisplay();
      }

      private void OnMouseLeave(object sender, EventArgs e)
      {
         if (!ButtonEnabled)
         {
            return;
         }
         mIsMouseDown = false;
         mIsMouseOver = false;
         RefreshDisplay();
      }

      private void OnMouseEnter(object sender, EventArgs e)
      {
         if (!ButtonEnabled)
         {
            return;
         }
         RefreshDisplay();
      }

      #endregion End of Event handlers


   }

   public class PushChangedEventArgs : EventArgs
   {

      public PushChangedEventArgs(bool pushed) { Pushed = pushed; }
      public bool Pushed { get; set; }
   }


}
