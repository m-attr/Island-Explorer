using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    internal class TileFlower
    {
        private const int flowerID = 3; // ID for flower tile
        public ConcurrentDictionary<Position, int> tileIDs; // Grid of all Tile IDs
        private HashSet<(int, int)> occupiedPositions;
        private int maxRow;
        private int maxCol;
        private Random rand; 

        public TileFlower(ConcurrentDictionary<Position, int> tileIDs, int maxRow, int maxCol)
        {
            this.tileIDs = tileIDs;
            this.maxRow = maxRow;
            this.maxCol = maxCol;
            this.rand = new Random(); // Initialize Random once

            GenerateFlowers();
        }

        private void GenerateFlowers()
        {
            int flowerCount = 35; // Total number of flowers to place
            occupiedPositions = new HashSet<(int, int)>(); // position of flowers
            PerlinNoise perlin = new PerlinNoise(rand.Next()); // Initialize Perlin noise with a random seed

            for (int i = 0; i < flowerCount; i++)
            {
                int rowNo, colNo;

                // Generate a flower at a random position but not duplicated
                do
                {
                    rowNo = rand.Next(1, maxRow - 1); // Avoid borders
                    colNo = rand.Next(1, maxCol - 1); // Avoid borders
                } while (isDuplicate(rowNo, colNo) ||
                         perlin.Noise(rowNo * 0.1, colNo * 0.1) < 0.5 ||
                         tileIDs[new Position(rowNo, colNo)] != 1); // Check if the tile is grass (ID 1)

                // Place the flower
                Position flowerPosition = new Position(rowNo, colNo);
                tileIDs[flowerPosition] = flowerID; // Set the tileID for the flower position
                occupiedPositions.Add((rowNo, colNo)); // Mark this position as occupied

                // Debugging output
                //Console.WriteLine($"Flower spawned at: ({rowNo}, {colNo})");
            }
        }

        private Boolean isDuplicate(int row, int col)
        {
            return occupiedPositions.Contains((row, col)); // Check against occupied positions
        }

        public int CountFlowers()
        {
            int flowerCount = 0;

            foreach (var tile in tileIDs)
            {
                if (tile.Value == flowerID) // Assuming flowerID is the ID for flower tiles
                {
                    flowerCount++;
                }
            }

            return flowerCount; // Return the total count of flowers
        }

        // DEBUG
        //Console.WriteLine($"DEBUG: tileIDs");
        //foreach (var tile in tileIDs)
        //{
        //    Console.WriteLine($"Position: ({tile.Key.getRowNo()}, {tile.Key.getColNo()}), Tile ID: {tile.Value}");
        //}
        //Console.WriteLine($"DEBUG: FlowerPosition: {flowerPosition.getRowNo()},{flowerPosition.getColNo()}");
        //if (!tileIDs.ContainsKey(flowerPosition))
        //{
        //    throw new KeyNotFoundException($"Key {flowerPosition} not found in tileIDs.");
        //}
        //else
        //{
        //    Console.WriteLine($"True. Position in tileIDs");
        //}

    }
}