using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    internal class TileExplosion
    {
        private const int explosionID = 5; // ID for explosion tile
        private ConcurrentDictionary<Position, int> tileIDs; // Grid of all Tile IDs
        private int maxRow; 
        private int maxCol; 
        private Random rand; // Single instance of Random
        private PerlinNoise perlinNoise; // Instance of PerlinNoise

        public TileExplosion(ConcurrentDictionary<Position, int> tileIDs, int maxRow, int maxCol, GameStateManager gameState)
        {
            this.tileIDs = tileIDs;
            this.maxRow = maxRow;
            this.maxCol = maxCol;
            this.rand = new Random(); // Initialize Random once
            this.perlinNoise = new PerlinNoise(rand.Next()); // Initialize Perlin noise with a random seed
            GenerateExplosions();

            gameState.GetBoard().UpdateTiles(tileIDs);
        }

        private void GenerateExplosions()
        {
            int explosionCount = 10; // Total number of explosions to place
            HashSet<(int, int)> occupiedPositions = new HashSet<(int, int)>();

            for (int i = 0; i < explosionCount; i++)
            {
                int row, col;

                // Find a valid position for the explosion using Perlin noise
                do
                {
                    row = rand.Next(1, maxRow - 1); // Avoid borders
                    col = rand.Next(1, maxCol - 1); // Avoid borders
                } while (occupiedPositions.Contains((row, col)) || !IsValidExplosionPosition(row, col) ||
                         perlinNoise.Noise(row * 0.1, col * 0.1) < 0.5); // Adjust the threshold as needed

                // Place the explosion
                Position explosionPosition = new Position(row, col); // Create Position object
                tileIDs[explosionPosition] = explosionID; // Use Position as key
                occupiedPositions.Add((row, col));
            }
        }

        private bool IsValidExplosionPosition(int row, int col)
        {
            Position position = new Position(row, col); // Create a Position object
            return tileIDs.ContainsKey(position) && tileIDs[position] != 2; // Ensure it's not a bush
        }

        public int CountExplosions()
        {
            int explosionCount = 0;

            // Iterate through the tileIDs array to count explosions
            foreach (var tile in tileIDs)
            {
                if (tile.Value == explosionID) // Assuming explosionID is the ID for explosion tiles
                {
                    explosionCount++;
                }
            }

            return explosionCount; // Return the total count of explosions
        }
    }
}
