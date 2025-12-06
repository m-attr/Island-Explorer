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
    public partial class GameOverStats : Form
    {
        Image backgroundImage;
        public string name;

        public GameOverStats(GamePlay form)
        {
            InitializeComponent();
            backgroundImage = Properties.Resources.background_image;
            levelLBL.Text = form.gameDrawLogic.level.ToString();
            scoreLBL.Text = form.gameDrawLogic.score.ToString();
            timeLBL.Text = form.timerLBL.Text;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Draw the background image scaled to fit the form
            e.Graphics.DrawImage(backgroundImage, this.ClientRectangle);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            name = nameTB.Text;
            this.Close();
        }
    }
}
