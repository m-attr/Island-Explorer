using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Xml.Serialization;
using System.IO;
using Snake.Forms;
using System.Media;

namespace Snake
{
    internal class GameDrawingLogic
    {
        private GamePlay form;
        private GameStateManager gameState; // Reference to GameStateManager
        private TileSign tileSign;
        private SoundPlayer soundPlayer;

        public int level;
        public double score;

        public GameDrawingLogic(GamePlay form, GameStateManager gameState)
        {
            this.form = form;
            this.gameState = gameState; // Use the existing instance
            this.level = gameState.GetLevel();
            tileSign = new TileSign();
        }

        public void UpdateGame()
        {
            if (form.IsDisposed) return; // Skip update if snake is moving

            UpdateModeLabel();
            CheckForExplosions(gameState.GetSnake().getHeadPosition());
            CheckSignProximity();
            CheckAppleConsumption();

            if (level == 2) { LevelTwoUpdate(); }
            if (level == 3) { LevelThreeUpdate(); }
            if (level == 4) { LevelFourUpdate(); }

            DrawGameElements();
            Position snakeHead = gameState.GetSnake().getHeadPosition();

            UpdateGameState();
            gameState.GetBoard().tileTeleportation.CheckForTeleportation(snakeHead, gameState);
            gameState.GetBoard().tileTeleportationFixed.CheckForTeleportationFixed(snakeHead, gameState);

            form.Invalidate(); // Trigger a repaint
        }

        public void CheckSignProximity()
        {
            Position characterHeadPosition = gameState.GetSnake().getHeadPosition();

            // Check proximity to all sign positions
            foreach (var signPosition in form.levelLogic.signPositions)
            {
                if (signPosition != null && tileSign.IsAdjacent(characterHeadPosition, signPosition))
                {
                    gameState.GetSnake().SetProximityToSign(true);
                    return; // Exit if adjacent to any sign
                }
            }

            // If not adjacent to any sign
            gameState.GetSnake().SetProximityToSign(false);
        }

        private void UpdateModeLabel()
        {
            form.modeLBL.Text = form.mode;
        }

        private void CheckForExplosions(Position snakeHead)
        {
            if (gameState.GetSnake().isEating) return;

            // Check if the snake's head is on an explosion tile
            if (gameState.GetBoard().tileIDs.ContainsKey(snakeHead) && gameState.GetBoard().tileIDs[snakeHead] == 5) 
            {
                if (form.gameStateManager.GetSnake().lives > 0) // If the snake has a body
                {
                    gameState.GetSnake().isEating = true;
                    form.gameStateManager.GetSnake().lives--;

                    Task.Delay(500).ContinueWith(t =>
                    {
                        // Use Invoke to update the UI safely
                        form.Invoke((MethodInvoker)delegate {
                            gameState.GetSnake().isEating = false;
                            //form.eatingLBL.Text = gameState.GetSnake().isEating.ToString();
                        });
                    });
                }
                else
                {
                    GameOver();
                }
            }
        }

        private void CheckAppleConsumption()
        {
            // Check if the snake's head has eaten an apple
            if (gameState.GetRewards().checkIFSnakeHeadEatApple(gameState.GetSnake().getHeadPosition()))
            {
                score += gameState.GetRewards().eatAppleAtPostion(gameState.GetSnake().getHeadPosition()) * form.scoreMultiplier;
                gameState.GetSnake().isEating = true;
                //form.eatingLBL.Text = gameState.GetSnake().isEating.ToString();

                // Create a delay to turn isEating = false to allow movement before continuing. -> 1s
                // Prevents any bug where when snake eats an apple it auto calls gameover()
                // NOT IN USE ANYMROE
                Task.Delay(500).ContinueWith(t =>
                {
                    // Use Invoke to update the UI safely
                    form.Invoke((MethodInvoker)delegate {
                        gameState.GetSnake().isEating = false;
                        //form.eatingLBL.Text = gameState.GetSnake().isEating.ToString();            
                    });
                });

                // Update score and level on the UI thread
                form.Invoke((MethodInvoker)delegate {
                    if (!form.IsDisposed) 
                    {
                        form.scoreLBL.Text = Convert.ToString(score);
                        if (gameState.GetRewards().noMoreApples())
                        {
                            level++;
                            form.levelLBL.Text = Convert.ToString(level);
                            form.levelLogic.gotoNextLevel(level);
                            form.ShowLevelAnnouncement("NEXT LEVEL");
                        }
                    }
                });

                if (level == 5)
                {
                    SoundPlayer winSFX = new SoundPlayer(Properties.Resources.winner_trumpet_fanfare_soundroll_1_00_03);
                    winSFX.Play();
                    Win win = new Win();
                    win.ShowDialog();
                    winSFX.Stop();
                    GameOver();
                }
            }
        }

        private void DrawGameElements()
        {
            // Draw the visible area of the board
            gameState.GetBoard().DrawVisibleArea();

            // Draw apples and the snake
            gameState.GetRewards().draw();
            gameState.GetSnake().draw(form.mode);

            if (form.gamemode != "Peaceful")
            {
                foreach (var enemy in form.enemies)
                {
                    enemy.Update(); // Update each enemy's position and logic
                }
                DrawEnemyChaser(); // Only draw if there are enemies
            }
            form.livesLBL.Text = form.gameStateManager.GetSnake().lives.ToString();

            // Set the coordLBL to the coordinates of the snake's head
            Position headPosition = gameState.GetSnake().getHeadPosition();
            form.coordLBL.Text = $"({headPosition.getRowNo()},{headPosition.getColNo()})";

            // Update the rewardCoordLBL with the nearest apple's coordinates
            //Position nearestApple = gameState.GetRewards().GetNearestApple(headPosition);
            //if (nearestApple != null)
            //{
            //    form.rewardCoordLBL.Text = $"({nearestApple.getRowNo()},{nearestApple.getColNo()})";
            //}
            //else
            //{
            //    form.rewardCoordLBL.Text = "No Apples Left";
            //}
        }

        private void UpdateGameState()
        {
            // Update the GameStateManager with the current state
            form.gameStateManager.UpdateSnake(gameState.GetSnake());
            form.gameStateManager.UpdateBoard(gameState.GetBoard());
            form.gameStateManager.UpdateRewards(gameState.GetRewards());
            form.gameStateManager.UpdateLevel(gameState.GetLevel());
        }

        private void DrawEnemyChaser()
        {
            foreach (var enemy in form.enemies) // Loop through all enemies
            {
                Position enemyPosition = enemy.GetPosition();
                // Load the enemy image from the absolute path
                Image enemyImage = Properties.Resources.slime;

                // Draw the enemy on the main board at the specified position
                gameState.GetBoard().draw(enemyPosition, enemyImage);
            }
        }

        public void GameOver()
        {
            // Ensure that only one pop occurs
            if (!form.isRunning) return;

            form.isRunning = false;
            form.gameTimeLogic.StopTimer();

            SoundPlayer player = new SoundPlayer(Properties.Resources.tragic_piano_game_over_music_gfx_sounds_1_00_08);
            player.Play();
            form.Close();
            RecordGameStats();
        }

        private void RecordGameStats()
        {
            GameOverStats gameOverStats = new GameOverStats(form);
            gameOverStats.ShowDialog();
            string name = gameOverStats.name;;

            // Write to the file
            if (!string.IsNullOrEmpty(name))
            {
                string filePath = @"game_records.txt"; // Path to the file
                string stats = $"{name},{score},{level},{Convert.ToInt32(form.timerLBL.Text)}";

                // Write to the file
                using (StreamWriter writer = new StreamWriter(filePath, true)) // 'true' to append to the file
                {
                    writer.WriteLine(stats);
                }
            }
        }

        private void LevelTwoUpdate()
        {
            Position snakeHeadPosition = gameState.GetSnake().getHeadPosition();
            Position buttonPosition = new Position(30, 6);
            Position keyPosition = new Position(32, 46);

            // Check if the snake's head is on the button and if the button is not pressed
            if (snakeHeadPosition.getRowNo() == buttonPosition.getRowNo() &&
                snakeHeadPosition.getColNo() == buttonPosition.getColNo() &&
                !form.levelLogic.tileButton.IsButtonPressed(buttonPosition))
            {
                // Press the button
                form.levelLogic.tileButton.PressButton(buttonPosition);

                // Change spike tiles to grasss
                form.levelLogic.ChangeSpikeTilesToGrassDOWN(33,36,12);
            }

            if (snakeHeadPosition.getRowNo() == keyPosition.getRowNo() && snakeHeadPosition.getColNo() == keyPosition.getColNo())
            {
                form.levelLogic.ChangeSpikeTilesToGrassDOWN(14,18,9);
                form.levelLogic.ChangeKeyTileToGrass(keyPosition);
            }
        }

        private void LevelThreeUpdate()
        {
            Position snakeHeadPosition = gameState.GetSnake().getHeadPosition();
            Position buttonPosition = new Position(28, 40);
            Position buttonPosition2 = new Position(42, 35);
            Position keyPosition = new Position(7, 36);

            // Check if the snake's head is on the button and if the button is not pressed
            if (snakeHeadPosition.getRowNo() == buttonPosition.getRowNo() &&
                snakeHeadPosition.getColNo() == buttonPosition.getColNo() &&
                !form.levelLogic.tileButton.IsButtonPressed(buttonPosition))
            {
                // Press the button
                form.levelLogic.tileButton.PressButton(buttonPosition);

                // Change spike tiles to grasss
                form.levelLogic.ChangeSpikeTilesToGrassCOL(21, 29, 25);
            }

            if (snakeHeadPosition.getRowNo() == buttonPosition2.getRowNo() &&
                snakeHeadPosition.getColNo() == buttonPosition2.getColNo() &&
                !form.levelLogic.tileButton.IsButtonPressed(buttonPosition2))
            {
                // Press the button
                form.levelLogic.tileButton.PressButton(buttonPosition2); // change to stepped ID

                // Spawn Teleport
                Position teleportationTile1 = new Position(28, 21);
                form.gameStateManager.GetBoard().tileIDs[teleportationTile1] = 9; // fixed teleport
                Position targetPosition1 = new Position(46, 19);
                form.gameStateManager.GetBoard().tileTeleportationFixed.AddTargetPosition(teleportationTile1, targetPosition1);
            }


            if (snakeHeadPosition.getRowNo() == keyPosition.getRowNo() && snakeHeadPosition.getColNo() == keyPosition.getColNo())
            {
                form.levelLogic.ChangeSpikeTilesToGrassDOWN(26, 29, 41);
                form.levelLogic.ChangeKeyTileToGrass(keyPosition);
            }
        }

        private void LevelFourUpdate()
        {
            Position snakeHeadPosition = gameState.GetSnake().getHeadPosition();
            Position buttonPosition = new Position(32, 42);
            Position keyPosition = new Position(6, 22);

            // Check if the snake's head is on the button and if the button is not pressed
            if (snakeHeadPosition.getRowNo() == buttonPosition.getRowNo() &&
                snakeHeadPosition.getColNo() == buttonPosition.getColNo() &&
                !form.levelLogic.tileButton.IsButtonPressed(buttonPosition))
            {
                // Press the button
                form.levelLogic.tileButton.PressButton(buttonPosition);

                // Change spike tiles to grasss
                form.levelLogic.ChangeSpikeTilesToGrassDOWN(17, 22, 36);
            }

            if (snakeHeadPosition.getRowNo() == keyPosition.getRowNo() && snakeHeadPosition.getColNo() == keyPosition.getColNo())
            {
                form.levelLogic.ChangeSpikeTilesToGrassDOWN(43, 45, 30);
                form.levelLogic.ChangeKeyTileToGrass(keyPosition);
            }
        }
    }
}