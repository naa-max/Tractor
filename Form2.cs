using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TractorControl
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void tableLayoutPanel1_Resize(object sender, EventArgs e)
        {
            Font fnt = checkBoxBackwards.Font;
       
            int nn = checkBoxBackwards.Width;

            using(Graphics g = CreateGraphics())
            {
                //SizeF size = g.MeasureString(checkBoxBackwards.Text,fnt);
                //if ( size.Width > checkBoxBackwards.Width )
                //{
                //    float f = fnt.Size;
                //    f -= 4.0f;
                //    Font newFnt = new Font(FontFamily.GenericSerif, f, FontStyle.Bold);
                //    checkBoxBackwards.Font = newFnt;
                //}
                //else
                //if (size.Width < checkBoxBackwards.Width)
                //{
                //    float f = fnt.Size;
                //    f += 4.0f;
                //    Font newFnt = new Font(FontFamily.GenericSerif, f, FontStyle.Bold);
                //    checkBoxBackwards.Font = newFnt;
                //}

            }
        }
    }
}
