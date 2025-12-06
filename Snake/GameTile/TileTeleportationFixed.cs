using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    internal class TileTeleportationFixed
    {
        public ConcurrentDictionary<Position, int> tileIDs;
        public Dictionary<Position, Position> teleportationTargets;
        private int teleportationID = 9;
        private List<Position> targetPositions; // List to hold multiple target positions

        public TileTeleportationFixed(ConcurrentDictionary<Position, int> tileIDs)
        {
            this.tileIDs = tileIDs;
            this.targetPositions = new List<Position>(); // Initialize the list
            this.teleportationTargets = new Dictionary<Position, Position>();
        }

        public void AddTargetPosition(Position teleportationTile, Position targetPosition)
        {
            teleportationTargets[teleportationTile] = targetPosition; // Map the teleportation tile to its target position
        }

        public void CheckForTeleportationFixed(Position snakeHead, GameStateManager gameState)
        {
            // Check if the snake's head is on a teleportation tile
            if (teleportationTargets.ContainsKey(snakeHead))
            {
                Position targetPosition = teleportationTargets[snakeHead]; // Get the target position
                gameState.GetSnake().MoveTo(targetPosition); // Move the snake to the target position

                // Move the camera to the new position
                gameState.GetBoard().moveCamera(targetPosition.getRowNo() - 5, targetPosition.getColNo() - 10);
            }
        }
    }
}
