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
    public partial class FullMapView : Form
    {
        private Board mainBoard;
        internal FullMapView(Board board)
        {
            InitializeComponent();
            this.mainBoard = board;
            this.ClientSize = new Size(50 * 10, 50 * 10); // Set appropriate size
            this.AutoSize = true;
            this.Paint += new PaintEventHandler(DrawFullMap);
        }

        private void DrawFullMap(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int tileSize = 10; // Set the desired tile size

            for (int row = 0; row < 50; row++)
            {
                for (int col = 0; col < 50; col++)
                {
                    // Get the tile ID and draw accordingly
                    int tileID = mainBoard.tileIDs[new Position(row, col)];
                    Color color = GetTileColor(tileID);
                    using (Brush brush = new SolidBrush(color))
                    {
                        g.FillRectangle(brush, col * tileSize, row * tileSize, tileSize, tileSize); // Adjust size as needed
                    }
                }
            }
        }

        private Color GetTileColor(int tileID)
        {
            switch (tileID)
            {
                case 1: return Color.LightGreen; // Grass
                case 2: return Color.SandyBrown; // Bush
                case 3: return Color.PaleGreen; // Flower
                case 4: return Color.LightBlue; // Water
                case 8: return Color.SaddleBrown; // Sign
                case 9: return Color.LightCoral; // TeleportFixed
                default: return Color.Transparent;
            }
        }
    }
}
