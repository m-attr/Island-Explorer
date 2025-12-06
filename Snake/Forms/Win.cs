using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snake.Forms
{
    public partial class Win : Form
    {
        Image backgroundImage;
        public Win()
        {
            InitializeComponent();
            backgroundImage = Properties.Resources.background_image;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Draw the background image scaled to fit the form
            e.Graphics.DrawImage(backgroundImage, this.ClientRectangle);
        }
    }
}
