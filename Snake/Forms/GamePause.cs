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
    public partial class GamePause : Form
    {
        private Image backgroundImage;

        public GamePause()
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

        private void continueBTN_Click(object sender, EventArgs e)
        {
            // Assuming you have a reference to the GamePlay form
            GamePlay gamePlay = (GamePlay)this.Owner; // Get the owner form (GamePlay)

            // Resume game logic
            gamePlay.isRunning = true; // Resume the game loop
            gamePlay.gameTimeLogic.StartTimer(); // Start the timer
            gamePlay.pauseBTN.Text = "Pause"; // Change button text back to "Pause"
            gamePlay.player.Play(); // Play sound

            gamePlay.Show();
            this.Close(); // Close the pause form
        }

        private void GamePause_Load(object sender, EventArgs e)
        {

        }
    }
}
