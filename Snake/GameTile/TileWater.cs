using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Snake
{
    internal class TileWater
    {
        private const int waterID = 4;
        private ConcurrentDictionary<Position, int> tileIDs; // Grid of all Tile IDs
        private int maxRow;
        private int maxCol; 
        private Random rand; // Single instance of Random
        private GameStateManager gameState;

        public TileWater(ConcurrentDictionary<Position, int> tileIDs, int maxRow, int maxCol, GameStateManager gameState)
        {
            this.tileIDs = tileIDs;
            this.maxRow = maxRow;
            this.maxCol = maxCol;
            this.rand = new Random(); // Initialize Random once
            this.gameState = gameState;

            GenerateWaterPonds();

            gameState.GetBoard().UpdateTiles(tileIDs);
        }

        // Actual Placement of Water Groups using Perlin Noise
        private void GenerateWaterPonds()
        {
            PerlinNoise perlin = new PerlinNoise(rand.Next());
            int pondCount = 50; // Total number of ponds to place
            HashSet<(int, int)> occupiedPositions = new HashSet<(int, int)>();

            for (int i = 0; i < pondCount; i++)
            {
                int startRow, startCol;

                // Find a valid starting position for the pond using Perlin noise
                do
                {
                    startRow = rand.Next(2, maxRow - 2); // Avoid borders
                    startCol = rand.Next(2, maxCol - 2); // Avoid borders
                } while (occupiedPositions.Contains((startRow, startCol)) || !IsValidWaterPosition(startRow, startCol) ||
                         perlin.Noise(startRow * 0.1, startCol * 0.1) < 0.5); // Adjust the threshold as needed

                // Log the starting position of the pond
                Console.WriteLine($"Pond spawned at: ({startRow}, {startCol})");

                // Create a small pond around the starting position
                CreatePond(startRow, startCol, occupiedPositions);
            }
        }

        private void CreatePond(int startRow, int startCol, HashSet<(int, int)> occupiedPositions)
        {
            // Define the size of the pond
            int maxPondSize = rand.Next(2, 3); // Randomize the size of the pond (between 2 and 5)
            int currentPondSize = rand.Next(2, maxPondSize + 1); // Randomize the size of the pond

            // Log the size of the pond
            Console.WriteLine($"Pond size: {currentPondSize}");

            for (int row = startRow; row < startRow + currentPondSize; row++)
            {
                for (int col = startCol; col < startCol + currentPondSize; col++)
                {
                    if (row < maxRow && col < maxCol && !occupiedPositions.Contains((row, col)))
                    {
                        Position waterPosition = new Position(row, col); // Create Position object
                        tileIDs[waterPosition] = waterID; // Use Position as key
                        occupiedPositions.Add((row, col));
                    }
                }
            }

            // Randomly spread water tiles to adjacent positions to create a more natural look
            SpreadWater(startRow, startCol, currentPondSize, occupiedPositions);
        }

        private void SpreadWater(int startRow, int startCol, int pondSize, HashSet<(int, int)> occupiedPositions)
        {
            int spreadCount = rand.Next(4, 6); // Number of tiles to spread based on pond size
            int actualSpreadCount = 0; // Counter for actual spread tiles placed

            // Create a list to hold the border positions of the pond
            List<(int, int)> pondBorders = new List<(int, int)>();

            // Collect border positions
            for (int row = startRow; row < startRow + pondSize; row++)
            {
                for (int col = startCol; col < startCol + pondSize; col++)
                {
                    if (row < maxRow && col < maxCol && occupiedPositions.Contains((row, col)))
                    {
                        // Add adjacent positions to the border list
                        if (row > 0) pondBorders.Add((row - 1, col)); // Up
                        if (row < maxRow - 1) pondBorders.Add((row + 1, col)); // Down
                        if (col > 0) pondBorders.Add((row, col - 1)); // Left
                        if (col < maxCol - 1) pondBorders.Add((row, col + 1)); // Right
                    }
                }
            }

            // Spread water tiles until the desired spread count is achieved
            while (actualSpreadCount < spreadCount)
            {
                if (pondBorders.Count == 0) break; // No borders available to spread from
                var randomBorder = pondBorders[rand.Next(pondBorders.Count)];

                int newRow = randomBorder.Item1;
                int newCol = randomBorder.Item2;
                Position newPosition = new Position(newRow, newCol);

                if (newRow >= 0 && newRow < maxRow && newCol >= 0 && newCol < maxCol &&
                    !occupiedPositions.Contains((newRow, newCol)) && IsValidWaterPosition(newRow, newCol))
                {
                    tileIDs[newPosition] = waterID;
                    occupiedPositions.Add((newRow, newCol)); // Mark this position as occupied
                    actualSpreadCount++; // Increment the actual spread count
                }
                else
                {
                    actualSpreadCount++;
                    Console.WriteLine($"Invalid position for water spread: ({newRow}, {newCol})");
                }
            }

            Console.WriteLine($"Spread Count: {spreadCount}, Actual Spread Count: {actualSpreadCount}");
        }

        // THIS IS THE PROBLEM
        private bool IsValidWaterPosition(int row, int col)
        {
            Position position = new Position(row, col); // Create a Position object
            return tileIDs.ContainsKey(position) && tileIDs[position] != 2; // Ensure it's not a bush
        }

        public int CountWater()
        {
            int waterCount = 0;

            foreach (var tile in tileIDs)
            {
                if (tile.Value == waterID) // Assuming explosionID is the ID for explosion tiles
                {
                    waterCount++;
                }
            }

            return waterCount; // Return the total count of water
        }
    }
}