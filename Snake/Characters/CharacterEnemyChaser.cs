using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snake
{
    internal class CharacterEnemyChaser
    {
        private GamePlay form; // Reference to the main form
        private GameStateManager gameState; // Reference to the game state manager
        private Position position; // Current position of the enemy
        private DateTime lastMoveTime; // To track the last move time
        private DateTime lastPathfindingTime; // To track the last A* call
        private const int normalMoveInterval = 500; // Move every 500 milliseconds (1/2 second)
        private const int moveSpeed = 1; // Speed of the enemy
        private const int pathfindingInterval = 1000; // Time interval for A* pathfinding in milliseconds

        public CharacterEnemyChaser(GamePlay form, GameStateManager gameState, int startRow, int startCol)
        {
            this.form = form;
            this.gameState = gameState; // Use the existing instance
            this.position = new Position(startRow, startCol); // Initialize enemy position
            lastMoveTime = DateTime.Now; // Initialize last move time
            lastPathfindingTime = DateTime.Now; // Initialize last pathfinding time
        }

        public void Update()
        {
            if (form.gamemode == "Peaceful" || !form.isRunning) return;

            // check if enough time has passed to move
            if ((DateTime.Now - lastMoveTime).TotalMilliseconds < normalMoveInterval)
            {
                return; 
            }

            // Get the player's position
            Position playerPosition = gameState.GetSnake().getHeadPosition();

            // Check if the player is within the 10x10 detection grid
            if (IsPlayerInDetectionRange(playerPosition))
            {
                // Check if enough time has passed to call A* pathfinding
                if ((DateTime.Now - lastPathfindingTime).TotalMilliseconds >= pathfindingInterval)
                {
                    // Use A* pathfinding to find the optimal path to the player
                    A_star_PathFinding pathFinder = new A_star_PathFinding(gameState.GetBoard());
                    List<Position> path = pathFinder.FindPath(position, playerPosition);

                    Position current = position;

                    if (path != null && path.Count > 0)
                    {
                        // Move to the next position in the path
                        position = path[0]; // Move towards the player
                        form.gameStateManager.GetBoard().RevertTile(current);
                    }

                    // Update the last pathfinding time
                    lastPathfindingTime = DateTime.Now;
                }
            }

            lastMoveTime = DateTime.Now;

            // Update to check if moving 
            string positionSTRING = $"{position.getRowNo()},{position.getColNo()}";
            //form.enemyPosition.Text = positionSTRING;

            // Check for collision with the player
            CheckCollision(playerPosition);
        }

        private bool IsPlayerInDetectionRange(Position playerPosition)
        {
            // Calculate the boundaries of the detection grid // 3
            int minRow = position.getRowNo() - 3;
            int maxRow = position.getRowNo() + 3;
            int minCol = position.getColNo() - 3;
            int maxCol = position.getColNo() + 3;

            // Check if the player's position is within the detection grid
            return playerPosition.getRowNo() >= minRow && playerPosition.getRowNo() <= maxRow &&
                   playerPosition.getColNo() >= minCol && playerPosition.getColNo() <= maxCol;
        }

        private void CheckCollision(Position playerPosition)
        {
            if (position.getRowNo() == playerPosition.getRowNo() && position.getColNo() == playerPosition.getColNo())
            {
                if (form.gameStateManager.GetSnake().lives < 1)
                { 
                    // Collision detected, end the game
                    form.Invoke((MethodInvoker)delegate
                    {
                        form.gameDrawLogic.GameOver();
                    });
                }
                else 
                {
                    form.gameStateManager.GetSnake().lives--;
                }
            }
                
        }

        public Position GetPosition()
        {
            return position; // Return the current position of the enemy
        }
    }
}
