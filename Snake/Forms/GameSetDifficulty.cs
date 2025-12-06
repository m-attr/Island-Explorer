using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Snake.Forms
{
    public partial class GameSetDifficulty : Form
    {
        private Image backgroundImage;
        private double scoreMultiplier;
        private int lives;
        private SoundPlayer soundManagerHome;

        internal GameSetDifficulty(SoundPlayer soundManager)
        {
            InitializeComponent();
            backgroundImage = Properties.Resources.background_image;
            this.modeCB.SelectedIndexChanged += new System.EventHandler(this.modeCB_SelectedIndexChanged);
            startBTN.Enabled = false;
            this.soundManagerHome = soundManager;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Draw the background image scaled to fit the form
            e.Graphics.DrawImage(backgroundImage, this.ClientRectangle);
        }

        private void modeCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (modeCB.SelectedItem != null)
            {
                startBTN.Enabled = true; // Enable the start button if an option is selected
            }
            else
            {
                startBTN.Enabled = false; // Keep it disabled if no option is selected
            }

            // Get the selected mode
            string selectedMode = modeCB.SelectedItem.ToString();

            // Update the modeTitltLBL and modeDesciptionLBL based on the selected mode
            switch (selectedMode)
            {
                case "Peaceful":
                    modeTitleLBL.Text = "Peaceful Mode";
                    modeDesciptionLBL.Text = "Score Multiplier: x0.7\n" +
                                             "No Enemies\n" +
                                             "10 Lives";
                    break;
                case "Normal":
                    modeTitleLBL.Text = "Normal Mode";
                    modeDesciptionLBL.Text = "Score Multipler: x1\n" +
                                             "3 Lives";
                    break;
                case "Difficult":
                    modeTitleLBL.Text = "Difficult Mode";
                    modeDesciptionLBL.Text = "Score Multipler: x1.2\n" +
                                             "2 Lives";
                    break;
                case "Hardcore":
                    modeTitleLBL.Text = "Hardcore Mode";
                    modeDesciptionLBL.Text = "Score Multipler: x1.4\n" +
                                             "1 Life";
                    break;
                default:
                    modeTitleLBL.Text = "";
                    modeDesciptionLBL.Text = "";
                    break;
            }
        }

        private void startBTN_Click(object sender, EventArgs e)
        {
            string selectedMode = modeCB.SelectedItem.ToString();

            switch (selectedMode)
            {
                case "Peaceful":
                    scoreMultiplier = 0.7;
                    lives = 10;
                    break;
                case "Normal":
                    scoreMultiplier = 1.0;
                    lives = 3;
                    break;
                case "Difficult":
                    scoreMultiplier = 1.2;
                    lives = 2;
                    break;
                case "Hardcore":
                    scoreMultiplier = 1.4;
                    lives = 1;
                    break;
                default:
                    scoreMultiplier = 1.0; // base
                    break;
            }

            GamePlay gamePlay = new GamePlay(scoreMultiplier, selectedMode, lives, soundManagerHome);
            gamePlay.Owner = this.Owner;
            Home home = (Home)this.Owner;
            this.Hide();
            gamePlay.ShowDialog();
            home.Close();
            this.Close();
        }

        private void backBTN_Click(object sender, EventArgs e)
        {
            Home home = (Home)this.Owner;
            home.Show();
            this.Close();
        }
    }
}
