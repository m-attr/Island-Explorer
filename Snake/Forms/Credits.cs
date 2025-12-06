using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snake.Forms
{
    public partial class Credits : Form
    {
        private Image backgroundImage;
        public Credits()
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

        private void backBTN_Click(object sender, EventArgs e)
        {
            Home home = (Home)this.Owner;
            home.Show();
            this.Close();
        }
    }
}
