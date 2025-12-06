using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Snake.Forms;
using System.Media;

namespace Snake
{
    public partial class Home : Form
    {
        private Image backgroundImage;
        public SoundPlayer player;

        public Home()
        {
            InitializeComponent();
            backgroundImage = Properties.Resources.background_image;

            // sound
            player = new SoundPlayer(Properties.Resources._16___The_Calm_Before_The_Storm);
            player.PlayLooping();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Draw the background image scaled to fit the form
            e.Graphics.DrawImage(backgroundImage, this.ClientRectangle);
        }

        private void newGameBTN_Click(object sender, EventArgs e)
        {
            GameSetDifficulty gameSetDifficulty = new GameSetDifficulty(player);
            gameSetDifficulty.Owner = this;
            this.Hide();
            gameSetDifficulty.ShowDialog(); // Actions used here only
        }

        private void leaderboardBTN_Click(object sender, EventArgs e)
        {
            Leaderboard leaderboard = new Leaderboard();
            leaderboard.Owner = this;
            this.Hide();
            leaderboard.ShowDialog();
        }

        private void settingBTN_Click(object sender, EventArgs e)
        {
            Setting setting = new Setting();
            this.Hide();
            setting.ShowDialog();
            this.Close();
        }

        private void creditBTN_Click(object sender, EventArgs e)
        {
            Credits credit = new Credits();
            credit.Owner = this;
            this.Hide();
            credit.ShowDialog();
        }

        public void ShowLevelAnnouncement(string levelText)
        {
            // Create a new Label for the announcement
            Label announcementLabel = new Label
            {
                Text = levelText,
                Font = new Font("Arial", 48, FontStyle.Bold),
                ForeColor = Color.Red,
                BackColor = Color.Transparent,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill // Fill the entire form
            };

            // Add the label to the form
            this.Controls.Add(announcementLabel);

            // Center the label on the form
            announcementLabel.Location = new Point((this.ClientSize.Width - announcementLabel.Width) / 2,
                                                    (this.ClientSize.Height - announcementLabel.Height) / 2);

            // Start the fade-out effect
            FadeOutAnnouncement(announcementLabel);
        }

        private async void FadeOutAnnouncement(Label announcementLabel)
        {
            // initial opacity
            announcementLabel.ForeColor = Color.FromArgb(255, 255, 255); 

            // Fade out over 2 seconds
            for (int i = 255; i >= 0; i -= 5)
            {
                announcementLabel.ForeColor = Color.FromArgb(i, 255, 255, 255); 
                await Task.Delay(50); // Wait for a short duration
            }

            // Remove the label from the form after fading out
            this.Controls.Remove(announcementLabel);
        }

        private void Home_Load(object sender, EventArgs e)
        {

        }

        private void exitBTN_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
