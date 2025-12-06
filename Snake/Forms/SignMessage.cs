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
    public partial class SignMessage : Form
    {
        private Image backgroundImage;

        public SignMessage(string message)
        {
            InitializeComponent();
            backgroundImage = Properties.Resources.background_image;
            textLBL.Text = message;

            CenterLabel();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Draw the background image scaled to fit the form
            e.Graphics.DrawImage(backgroundImage, this.ClientRectangle);
        }

        private void CenterLabel()
        {
            // Calculate the center position
            int x = (this.ClientSize.Width - textLBL.Width) / 2;
            int y = (this.ClientSize.Height - textLBL.Height) / 2; // Adjust y as needed
            textLBL.Location = new Point(x, y);
        }

        private void closeBTN_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
