using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snake
{
    internal class MiniMap // OPTIMISE TO USE PAINT
    {
        private GamePlay mainForm;
        private PictureBox[,] miniMapSquares;
        private int squareSize = 3; // Size of each mini-map square
        private int maxRow = 30; // Total rows in the main board
        private int maxCol = 40; // Total columns in the main board

        public MiniMap(GamePlay mainForm)
        {
            this.mainForm = mainForm;
            miniMapSquares = new PictureBox[30, 40];

            InitializeMap();
        }

        public void InitializeMap()
        {
            // Create PictureBoxes for the mini-map
            for (int row = 0; row < maxRow; row++)
            {
                for (int col = 0; col < maxCol; col++)
                {
                    miniMapSquares[row, col] = new PictureBox
                    {
                        Size = new Size(squareSize, squareSize),
                        Location = new Point(col * squareSize, row * squareSize),
                        BackColor = Color.Transparent,
                        BorderStyle = BorderStyle.None
                    };
                    mainForm.Controls["miniMapPanel"].Controls.Add(miniMapSquares[row, col]);
                }
            }

            // Position the mini-map panel
            mainForm.Controls["miniMapPanel"].Location = new Point(mainForm.Controls["controlPanel"].Location.X + mainForm.Controls["controlPanel"].Width - 40, mainForm.Controls["boardPanel"].Location.Y + 50);

            for (int row = 0; row < maxRow; row++)
            {
                for (int col = 0; col < maxCol; col++)
                {
                    if (mainForm.gameStateManager.GetBoard().tileIDs.ContainsKey(new Position(row, col)))
                    {
                        int tileID = mainForm.gameStateManager.GetBoard().tileIDs[new Position(row, col)];
                        miniMapSquares[row, col].BackColor = GetTileColor(tileID);
                    }
                    else
                    {
                        miniMapSquares[row, col].BackColor = Color.Transparent; 
                    }
                }
            }
        }

        public void UpdateMiniMap()
        {
            // Check if the form is disposed
            if (mainForm.IsDisposed)
            {
                return; // Exit the method if the form is disposed
            }

            // Get the player's position
            Position playerPosition = mainForm.gameStateManager.GetSnake().getHeadPosition();

            // Calculate the player's position on the mini-map
            int playerMiniMapRow = playerPosition.getRowNo();
            int playerMiniMapCol = playerPosition.getColNo();

            // Ensure the player's position is within the bounds of the mini-map
            if (playerMiniMapRow >= 0 && playerMiniMapRow < maxRow && playerMiniMapCol >= 0 && playerMiniMapCol < maxCol)
            {
                // Highlight the player's position on the mini-map
                miniMapSquares[playerMiniMapRow, playerMiniMapCol].BackColor = Color.Red; // Set player marker
            }

            // Get the enemy's position
            //Position enemyPosition = mainForm.gameStateManager.GetEnemyChaser().GetPosition();

            // Draw the enemy on the minimap
            //DrawEnemy(enemyPosition);
        }

        private Color GetTileColor(int tileID)
        {
            switch (tileID)
            {
                case 1: // Grass
                    return Color.DarkGreen;
                case 2: // Bush
                    return Color.Black;
                case 3: // Flower
                    return Color.DarkOrange;
                case 4: // Water
                    return Color.DarkBlue;
                case 5: // Explosion
                    return Color.Black;
                case 6:
                    return Color.Purple;
                default:
                    return Color.Transparent;
            }
        }

        //public void DrawEnemy(Position enemyPosition)
        //{
        //    // Ensure the enemy position is within the bounds of the minimap
        //    if (enemyPosition.getRowNo() >= 0 && enemyPosition.getRowNo() < miniMapSize &&
        //        enemyPosition.getColNo() >= 0 && enemyPosition.getColNo() < miniMapSize)
        //    {
        //        // Mark enemy position on the mini-map
        //        miniMapSquares[enemyPosition.getRowNo(), enemyPosition.getColNo()].BackColor = Color.Red; // Set enemy marker
        //    }
        //}

        public void UpdateMiniMapAsync()
        {
            Task.Run(() =>
            {
                UpdateMiniMap();
            });
        }
    }
}
