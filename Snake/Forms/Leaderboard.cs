using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Snake.Forms
{
    public partial class Leaderboard : Form
    {
        private Image backgroundImage;

        public Leaderboard()
        {
            InitializeComponent();
            leaderboardDGV.Columns.Add("Name", "Name");
            leaderboardDGV.Columns.Add("Score", "Score");
            leaderboardDGV.Columns.Add("Level", "Level");
            leaderboardDGV.Columns.Add("Time", "Time");
            LoadLeaderboardData();
            backgroundImage = Properties.Resources.background_image;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Draw the background image scaled to fit the form
            e.Graphics.DrawImage(backgroundImage, this.ClientRectangle);
        }

        private void LoadLeaderboardData()
        {
            string filePath = @"game_records.txt"; // Path to the file
            List<string[]> records = new List<string[]>();

            // Read the file using StreamReader
            if (File.Exists(filePath))
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        var parts = line.Split(',');
                        if (parts.Length == 4) // Expecting Name, Score, Level, Time
                        {
                            records.Add(parts); // Store the entire record as an array
                        }
                    }
                }
            }

            // Update the DataGridView
            UpdateDataGridView(records);
        }

        private void UpdateDataGridView(List<string[]> records)
        {
            // Clear existing rows
            leaderboardDGV.Rows.Clear();

            // only take 5 records from top records sorted by score
            var topRecords = records.OrderByDescending(r => int.Parse(r[1])).Take(5).ToList(); // r[1] is the score

            // Add records to the DataGridView
            foreach (var record in topRecords)
            {
                leaderboardDGV.Rows.Add(record[0], record[1], record[2], record[3]); // Add Name, Score, Level, Time
            }

            // Sort the DataGridView by score in descending order
            leaderboardDGV.Sort(leaderboardDGV.Columns["Score"], System.ComponentModel.ListSortDirection.Descending);
        }

        private void backBTN_Click(object sender, EventArgs e)
        {
            Home home = (Home)this.Owner;
            home.Show();
            this.Close();
        }
    }
}
