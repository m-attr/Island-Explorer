using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    internal class TileTeleportation
    {
        private const int teleportationID = 6; // ID for teleportation tile
        private ConcurrentDictionary<Position, int> tileIDs; // Grid of all Tile IDs
        private int maxRow;
        private int maxCol;
        private Random rand; // Single instance of Random

        public TileTeleportation(ConcurrentDictionary<Position, int> tileIDs, int maxRow, int maxCol)
        {
            this.tileIDs = tileIDs;
            this.maxRow = maxRow;
            this.maxCol = maxCol;
            this.rand = new Random(); // Initialize Random once

            GenerateTeleportationTiles();
        }

        public TileTeleportation(ConcurrentDictionary<Position, int> tileIDs)
        {
            this.tileIDs = tileIDs;
            this.rand = new Random();
        }

        private void GenerateTeleportationTiles()
        {
            int teleportationCount = 50; // Total number of teleportation tiles to place
            HashSet<(int, int)> occupiedPositions = new HashSet<(int, int)>();

            for (int i = 0; i < teleportationCount; i++)
            {
                int row, col;

                // Find a valid position for the teleportation tile
                do
                {
                    row = rand.Next(1, maxRow - 1); // Avoid borders
                    col = rand.Next(1, maxCol - 1); // Avoid borders
                } while (occupiedPositions.Contains((row, col)) || !IsValidTeleportationPosition(row, col));

                // Place the teleportation tile
                Position teleportationPosition = new Position(row, col); // Create Position object
                tileIDs[teleportationPosition] = teleportationID; // Use Position as key
                occupiedPositions.Add((row, col));
            }
        }

        private bool IsValidTeleportationPosition(int row, int col)
        {
            Position position = new Position(row, col); // Create a Position object
            return tileIDs.ContainsKey(position) && tileIDs[position] != 2; // Ensure it's not a bush or any other non-walkable tile
        }

        public Position TeleportToRandomGrassTile()
        {
            List<Position> grassTiles = new List<Position>();

            // Collect all grass tile positions
            foreach (var tile in tileIDs)
            {
                if (tile.Value == 1) // Assuming 1 is the ID for grass tiles
                {
                    grassTiles.Add(tile.Key);
                }
            }

            // Randomly select a grass tile to teleport to
            if (grassTiles.Count > 0)
            {
                int randomIndex = rand.Next(grassTiles.Count);
                return grassTiles[randomIndex]; // Return the position of the selected grass tile
            }

            return null; // No grass tiles available
        }

        public void CheckForTeleportation(Position snakeHead, GameStateManager gameState)
        {
            // Check if the snake's head is on a teleportation tile
            if (tileIDs.ContainsKey(snakeHead) && tileIDs[snakeHead] == teleportationID)
            {
                // Teleport the snake to a random grass tile
                Position newPosition = TeleportToRandomGrassTile();
                if (newPosition != null)
                {
                    // Update the snake's position
                    gameState.GetSnake().MoveTo(newPosition); // Assuming you have a method to move the snake

                    // Move the camera to the new position
                    gameState.GetBoard().moveCamera(newPosition.getRowNo(), newPosition.getColNo());
                }
            }
        }

        public int CountTeleportationTiles()
        {
            int teleportationCount = 0;

            foreach (var tile in tileIDs)
            {
                if (tile.Value == teleportationID) // Assuming teleportationID is the ID for teleportation tiles
                {
                    teleportationCount++;
                }
            }

            return teleportationCount; // Return the total count of teleportation tiles
        }
    }
}
