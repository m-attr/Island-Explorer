using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Snake.Properties;

namespace Snake
{
    class Board
    {
        private const int maxRow = 50;
        private const int maxCol = 50;
        private const int squareSize = 30;

        public GamePlay form;
        public ConcurrentDictionary<Position, int> tileIDs; // Store active tiles
        private ConcurrentDictionary<Position, int> defaultTileIDs;
        private PictureBox[,] squares;
        public GameTileManager tileManager;
        public int cameraRow = 0; 
        public int cameraCol = 0;
        private int previousCameraRow = -1; // To store the last camera row
        private int previousCameraCol = -1; // To store the last camera column
        public int seed;

        private TileFlower tileFlower;
        private TileWater tileWater;
        private TileExplosion tileExplosion;
        public TileTeleportationFixed tileTeleportationFixed;
        public TileTeleportation tileTeleportation;
        public IslandGeneration islandGeneration;

        public Board(GamePlay mainForm, int seed)
        {
            this.form = mainForm;
            this.seed = seed;
            tileIDs = new ConcurrentDictionary<Position, int>();
            squares = new PictureBox[10, 20]; 
            tileManager = new GameTileManager();
            islandGeneration = new IslandGeneration(tileIDs, 50, 50, this.seed); // creates island
            tileFlower = new TileFlower(tileIDs, maxRow, maxCol);
            tileTeleportation = new TileTeleportation(tileIDs); // no spawn
            tileTeleportationFixed = new TileTeleportationFixed(tileIDs);
            this.UpdateTiles(tileFlower.tileIDs);
            defaultTileIDs = CloneConcurrentDictionary(tileIDs); // tileID

            InitializePictureBoxes();
        }

        // MAP BACKUP GENERATION
        private void LoadTileIDsFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Tile ID file not found.", filePath);
            }

            var lines = File.ReadAllLines(filePath);
            for (int row = 0; row < lines.Length; row++)
            {
                var values = lines[row].Split(',');
                for (int col = 0; col < values.Length; col++)
                {
                    if (int.TryParse(values[col], out int tileID))
                    {
                        tileIDs[new Position(row, col)] = tileID; // Assign tile ID to the position
                    }
                }
            }
        }

        private void InitializePictureBoxes()
        {
            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 20; col++)
                {
                    squares[row, col] = new PictureBox();
                    squares[row, col].Location = new Point(col * squareSize, row * squareSize);
                    squares[row, col].Height = squareSize;
                    squares[row, col].Width = squareSize;
                    squares[row, col].SizeMode = PictureBoxSizeMode.StretchImage;
                    squares[row, col].BackColor = Color.Transparent;
                    squares[row, col].BorderStyle = BorderStyle.None;

                    form.Controls["boardPanel"].Controls.Add(squares[row, col]);
                }
            }

            form.Controls["controlPanel"].Location = new Point(form.Controls["boardPanel"].Location.X, form.Controls["boardPanel"].Location.Y + form.Controls["boardPanel"].Height + 20);
        }

        // rest of the id initialization
        public void SetGameStateManager(GameStateManager gameState)
        {
            // Call methods to generate flowers, explosions, and water
            
            //int flowerCount = tileFlower.CountFlowers();
            //Console.WriteLine($"Total number of flowers: {flowerCount}");

            tileWater = new TileWater(tileIDs, maxRow, maxCol, gameState);
            //int waterCount = tileWater.CountWater();
            //Console.WriteLine($"Total number of water: {waterCount}");

            tileExplosion = new TileExplosion(tileIDs, maxRow, maxCol, gameState);

            tileTeleportation = new TileTeleportation(tileIDs, maxRow, maxCol);

            //gameState.GetMiniMap().UpdateMiniMap();

            DrawVisibleArea(); 
        }

        public void RevertTile(Position position)
        {
            // Check if the position is in the default tile IDs
            if (tileIDs.ContainsKey(position))
            {
                // Get the tile ID at the specified position
                int tileID = tileIDs[position];

                // Get the corresponding tile image from the tile manager using the tile ID
                Image tileImage = tileManager.GetTileImage(tileID);

                // Set the image of the corresponding PictureBox to the retrieved tile image
                draw(position, tileImage); // Use the existing draw method to set the image
            }

            //Console.WriteLine("RevertTile called");
        }

        public void moveCamera(int Row, int Col)
        {
            cameraRow = Math.Max(0, Math.Min(maxRow - 10, Row)); // Ensures camera doesnt go below 0 
            cameraCol = Math.Max(0, Math.Min(maxCol - 20, Col)); // Ensyres camera col doesnt exceel maxcol - 20 
            DrawVisibleArea();
        }

        public void UpdateTiles(ConcurrentDictionary<Position, int> newTiles)
        {
            foreach (var tile in newTiles)
            {
                tileIDs[tile.Key] = tile.Value; // Update existing tiles
            } 
        }

        public void DrawVisibleArea()
        {
            // Check if the camera position has changed
            if (cameraRow != previousCameraRow || cameraCol != previousCameraCol)
            {
                clear(); // Clear only if the camera has moved

                // Draw the visible area based on the camera position
                for (int row = 0; row < 10; row++)
                {
                    for (int col = 0; col < 20; col++)
                    {
                        int mapRow = cameraRow + row;
                        int mapCol = cameraCol + col;

                        Position pos = new Position(mapRow, mapCol);
                        if (tileIDs.ContainsKey(pos))
                        {
                            squares[row, col].Image = tileManager.GetTileImage(tileIDs[pos]);
                        }
                    }
                }

                // Update previous camera position
                previousCameraRow = cameraRow;
                previousCameraCol = cameraCol;
            }
        }

        public void DrawVisibleAreaRaw()
        {
            clear(); 

            // Draw the visible area based on the camera position
            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 20; col++)
                {
                    int mapRow = cameraRow + row;
                    int mapCol = cameraCol + col;

                    Position pos = new Position(mapRow, mapCol);
                    if (tileIDs.ContainsKey(pos))
                    {
                        squares[row, col].Image = tileManager.GetTileImage(tileIDs[pos]);
                    }
                }
            }
        }

        public void draw(Position p, Image pic)
        {
            // Ensure within the bounds of the map
            if (tileIDs.ContainsKey(p))
            {
                // Calc the position relative to the camera
                int relativeRow = p.getRowNo() - cameraRow;
                int relativeCol = p.getColNo() - cameraCol;

                // Ensure the relative position is within the bounds of the visible area
                if (relativeRow >= 0 && relativeRow < 10 && relativeCol >= 0 && relativeCol < 20)
                {
                    squares[relativeRow, relativeCol].Image = pic; 
                }
            }
        }

        public static ConcurrentDictionary<Position, int> CloneConcurrentDictionary(ConcurrentDictionary<Position, int> originalDict)
        {
            var clonedDict = new ConcurrentDictionary<Position, int>();

            foreach (var kvp in originalDict)
            {
                clonedDict.TryAdd(kvp.Key, kvp.Value);
            }

            return clonedDict;
        }

        // DEBUG
        public void getTileIDs(ConcurrentDictionary<Position, int> checkTileIDs)
        {
            foreach (var tile in checkTileIDs)
            {
                Console.WriteLine($"Position: ({tile.Key.getRowNo()}, {tile.Key.getColNo()}), Tile ID: {tile.Value}");
            }
        }

        public void clear()
        {
            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 20; col++)
                {
                    squares[row, col].Image = null;
                }
            }
        }

        public int getMaxRowNo()
        {
            return maxRow; 
        }

        public int getMaxColNo()
        {
            return maxCol;
        }
    }
}
