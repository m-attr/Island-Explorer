using System;
using System.Collections.Generic;
using System.Deployment.Application;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    class CharacterPlayer
    {
        private GamePlay form;
        Board mainBoard;
        List<Position> body;
        private GameTileManager tileManager;
        private DateTime lastMoveTime; // To track the last move time
        public bool isNearSign = false;
        public int lives;

        // CAUTION: if speed too slow -> UpdateGame() will check before next tile when reward has been taken and register as collision
        private int moveInterval = 400;
        private bool isSprinting = false; // Track sprint state
        public bool isEating = false;

        public CharacterPlayer(GamePlay form, Board mainBoard, int row, int col, int startinglives)
        {
            this.form = form;
            this.mainBoard = mainBoard;
            this.lives = startinglives;
            tileManager = new GameTileManager();    
            body = new List<Position>();
            body.Add(new Position(row, col));
            lastMoveTime = DateTime.Now; // Initialize last move time

            // Set the move interval based on sprinting state
            UpdateMoveInterval(); // Call to set the initial move interval
        }

        public void UpdateMoveInterval()
        {
            // Adjust the move interval based on sprinting state
            if (isSprinting)
            {
                moveInterval = 200; // Faster interval for sprinting
            }
            else
            {
                moveInterval = 400; // Normal interval
            }
        }

        public void SetProximityToSign(bool proximity)
        {
            isNearSign = proximity;
        }

        public void SetSprinting(bool sprinting)
        {
            isSprinting = sprinting;
            UpdateMoveInterval();
        }

        // updates the headposition only : !draw
        public void move(string direction)
        {
            if (!form.isRunning) 
            {
                return; 
            }

            //Check if enough time has passed since the last move
            if ((DateTime.Now - lastMoveTime).TotalMilliseconds < moveInterval)
            {
                //Console.WriteLine("DEBUG: TIME NOT MET");
                return;
            }

            Position currentHeadPosition = body[0];
            Position newHeadPosition = null;

            switch (direction)
            {
                case "UP":
                    if (currentHeadPosition.getRowNo() > 0)
                    {
                        newHeadPosition = new Position(currentHeadPosition.getRowNo() - 1, currentHeadPosition.getColNo());                      
                    }
                    break;
                case "DOWN":
                    if (currentHeadPosition.getRowNo() < mainBoard.getMaxRowNo())
                    {
                        newHeadPosition = new Position(currentHeadPosition.getRowNo() + 1, currentHeadPosition.getColNo());                       
                    }
                    break;
                case "LEFT":
                    if (currentHeadPosition.getColNo() > 0)
                    {
                        newHeadPosition = new Position(currentHeadPosition.getRowNo(), currentHeadPosition.getColNo() - 1);                       
                    }
                    break;
                case "RIGHT":
                    if (currentHeadPosition.getColNo() < mainBoard.getMaxColNo())
                    {
                        newHeadPosition = new Position(currentHeadPosition.getRowNo(), currentHeadPosition.getColNo() + 1);                       
                    }
                    break;
            }

            if (newHeadPosition != null && !IsUnWalkableTile(newHeadPosition))
            {
                mainBoard.RevertTile(body[body.Count - 1]); // reverts players last position to respective tile

                body.Insert(0, newHeadPosition); // Add a new head position
                body.RemoveAt(body.Count - 1); // Remove the last position

                lastMoveTime = DateTime.Now;

                // Check if the snake is near the edge of the camera view
                UpdateCameraPosition(newHeadPosition);
            }
        }

        private bool IsUnWalkableTile(Position position)
        {
            if (mainBoard.tileIDs.ContainsKey(position))
            {
                GameTile.TileType tileType = tileManager.GetTileType(mainBoard.tileIDs[position]);
                return !tileManager.IsTileWalkable(tileType); // Use GameTileManager to check walkability
            }
            return false;
        }

        public void MoveTo(Position newPosition)
        {
            // Logic to move the snake's head to the new position
            // This could involve updating the body list and ensuring the snake's movement rules are followed
            body.Insert(0, newPosition); // Add new head position
            body.RemoveAt(body.Count - 1); // Remove the last segment
        }

        // updates camera when player out goes past current camera borders
        private void UpdateCameraPosition(Position newHeadPosition)
        {
            // Check if the snake is near the edge of the camera view
            if (newHeadPosition.getRowNo() < mainBoard.cameraRow + 1) // Moving up
            {
                mainBoard.moveCamera(mainBoard.cameraRow - 1, mainBoard.cameraCol);
            }
            else if (newHeadPosition.getRowNo() > mainBoard.cameraRow + 8) // Moving down
            {
                mainBoard.moveCamera(mainBoard.cameraRow + 1, mainBoard.cameraCol);
            }
            else if (newHeadPosition.getColNo() < mainBoard.cameraCol + 1) // Moving left
            {
                mainBoard.moveCamera(mainBoard.cameraRow, mainBoard.cameraCol - 1);
            }
            else if (newHeadPosition.getColNo() > mainBoard.cameraCol + 18) // Moving right
            {
                mainBoard.moveCamera(mainBoard.cameraRow, mainBoard.cameraCol + 1);
            }
        }

        public void draw(string mode)
        {
            Image pic = null; // Declare pic outside of the if-else statements

            if (mode == "UP")
            {
                pic = Properties.Resources.characterUP; // Use the correct image for UP
            }
            else if (mode == "DOWN")
            {
                pic = Properties.Resources.characterDOWN; // Use the correct image for DOWN
            }
            else if (mode == "LEFT")
            {
                pic = Properties.Resources.characterLEFT; // Use the correct image for LEFT
            }
            else if (mode == "RIGHT")
            {
                pic = Properties.Resources.characterRIGHT; // Use the correct image for RIGHT
            }
            else if (mode == "REST")
            {
                pic = Properties.Resources.characterDOWN; // Use the correct image for RIGHT
            }

            if (pic != null) // Check if pic was assigned
            {
                mainBoard.draw(body[0], pic); // Index 0 is always the head
            }
            else
            {
                // Handle the case where mode is invalid (optional)
                throw new ArgumentException("Invalid mode: " + mode);
            }
        }

        public Boolean checkSelfCollision()
        {
            // Create a 2D array to track the snake's body positions
            bool[,] grid = new bool[mainBoard.getMaxRowNo() + 1, mainBoard.getMaxColNo() + 1];

            // Mark the positions of the snake's body in the grid
            for (int i = 1; i < body.Count; i++) // Start from 1 to skip the head
            {
                Position segment = body[i];
                grid[segment.getRowNo(), segment.getColNo()] = true; // Mark the segment as occupied
            }

            // Check if the head's position collides with any body segment
            Position headPosition = body[0];
            if (grid[headPosition.getRowNo(), headPosition.getColNo()])
            {
                //form.collisionLBL.Text = "Collision Detected!";
                return true; // Collision detected
            }

            //form.collisionLBL.Text = "No Collision";
            return false; // No collision
        }

        public Position getHeadPosition()
        {
            return body[0];
        }

        public List<Position> getBodyPositions()
        {
            List<Position> bodyPositions = new List<Position>();

            // Start from index 1 to skip the head
            for (int i = 1; i < body.Count; i++)
            {
                bodyPositions.Add(body[i]); // Add each segment of the body
            }

            return bodyPositions;
        }

        public void extendBody()
        {
            Position p = new Position(body[0].getRowNo(), body[0].getColNo());
            body.Insert(1, p);
        }

        public void RemoveLastSegment()
        {
            if (body.Count > 1)
            {
                body.RemoveAt(body.Count - 1); // Remove the last segment
            }
        }

        public int count()
        {
            return body.Count;
        }
    }
}