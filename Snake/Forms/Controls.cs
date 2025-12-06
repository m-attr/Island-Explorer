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
    public partial class Controls : Form
    {
        Image backgroundImage;
        public Controls()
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
            GamePlay gamePlay = (GamePlay)this.Owner;
            this.Close();
        }
    }
}
