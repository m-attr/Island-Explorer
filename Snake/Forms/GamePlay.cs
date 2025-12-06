using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Snake.Forms;

namespace Snake
{
    public partial class GamePlay : Form
    {
        internal CharacterPlayer mySnake;
        internal Board mainBoard;
        internal Rewards apples;
        internal GameStateManager gameStateManager;
        internal GameTimeLogic gameTimeLogic;
        internal GameDrawingLogic gameDrawLogic;
        internal GameLevelLogic levelLogic;
        internal MiniMap miniMap;
        internal SoundPlayer player;
        internal SoundPlayer gameSoundManagerHome;
        internal CharacterEnemyChaser enemy;
        internal List<CharacterEnemyChaser> enemies;
        internal List<Tuple<int, int>> validPositions;
        internal Image backgroundImage;

        public string mode;
        public string gamemode;
        public double scoreMultiplier;
        public int level;

        public bool isRunning;
        public bool isSprinting;
        private System.Windows.Forms.Timer gameTimer; // Timer for game updates

        private int randomRow;
        private int randomCol;

        public string signMessage;

        internal GamePlay(double scoreMultiplier, string gamemode, int lives, SoundPlayer soundManager)
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.AutoSize = true;
            backgroundImage = Properties.Resources.background_image;

            this.scoreMultiplier = scoreMultiplier;
            this.gamemode = gamemode;
            this.gameSoundManagerHome = soundManager;
            boardPanel.AutoSize = true;
            isSprinting = false;

            // Initialize GameStateManager
            mainBoard = new Board(this, 1);

            // Initialize other objects
            int spawnrow = 10;
            int spawncol = 23;
            mySnake = new CharacterPlayer(this, mainBoard, spawnrow, spawncol, lives); // start position for information

            // Initialize GameStateManager
            gameStateManager = new GameStateManager(this, mySnake, mainBoard, null);

            // Enemy Spawning
            enemies = new List<CharacterEnemyChaser>();

            mainBoard.moveCamera(spawnrow - 5, spawncol - 10);

            gameTimeLogic = new GameTimeLogic(this);
            gameDrawLogic = new GameDrawingLogic(this, gameStateManager);
            levelLogic = new GameLevelLogic(this, gameStateManager, lives);
            levelLogic.gotoNextLevel(1);
            gameStateManager.UpdateRewards(levelLogic.reward);
            gameStateManager.GetBoard().DrawVisibleAreaRaw();

            // MOVEMENT
            this.KeyDown += KeyDOWNMovement;
            this.KeyDown += new KeyEventHandler(OnKeyDown); // Press 'E'
            this.KeyPress += KeyPRESSMovement;
            this.KeyUp += KeyUPMovement;

            mode = "REST";
            modeLBL.Text = mode;
            //sprintLBL.Text = isSprinting.ToString();

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = GameTimeLogic.frameInterval;
            gameTimer.Tick += new EventHandler(gameTimeLogic.GameTimer_Tick);

            player = new SoundPlayer(Properties.Resources._19___Where_The_Winds_Roam);
            player.Load();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Draw the background image scaled to fit the form
            e.Graphics.DrawImage(backgroundImage, this.ClientRectangle);
        }


        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (gameStateManager.GetSnake().isNearSign && e.KeyCode == Keys.E)
            {
                ShowSignMessage();
            }
        }

        private void ShowSignMessage()
        {
            foreach (var position in levelLogic.signPositions)
            {
                if (levelLogic.tileSign.IsAdjacent(gameStateManager.GetSnake().getHeadPosition(), position))
                {
                    string message = levelLogic.tileSign.GetSignMessage(position); // Get the message for the position
                    if (message != null)
                    {
                        SignMessage messageForm = new SignMessage(message);
                        messageForm.ShowDialog(); // Show the form as a dialog
                    }
                    return; // Exit after showing the message
                }
            }
        }

        public Tuple<int, int> spawnPosition(List<Tuple<int, int>> occupiedPositions)
        {
            validPositions = new List<Tuple<int, int>>();

            // Assuming mainBoard has a method GetTiles() that returns a 2D array of tiles
            for (int row = 0; row < mainBoard.getMaxRowNo(); row++)
            {
                for (int col = 0; col < mainBoard.getMaxColNo(); col++)
                {
                    Position position = new Position(row, col);
                    if (mainBoard.tileIDs[position] == 1 && !occupiedPositions.Contains(new Tuple<int, int>(row, col)))
                    {
                        validPositions.Add(new Tuple<int, int>(row, col));
                    }
                }
            }

            // Randomly select a position from the valid positions
            if (validPositions.Count > 0)
            {
                Random rand = new Random();
                int randomIndex = rand.Next(validPositions.Count);
                return validPositions[randomIndex];
            }

            // Return a default position if no valid positions are found
            return new Tuple<int, int>(0, 0); // or handle this case as needed
        }

        public void ShowLevelAnnouncement(string levelText)
        {
            // Create a new Label for the announcement
            Label announcementLabel = new Label
            {
                Text = levelText,
                Font = new Font("Arial", 48, FontStyle.Bold),
                ForeColor = Color.Red,
                BackColor = Color.Transparent,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.None
            };

            // Add the label to the form
            this.Controls.Add(announcementLabel);

            // Center the label on the form
            announcementLabel.Location = new Point((this.ClientSize.Width - announcementLabel.Width) / 2,
                                           (this.ClientSize.Height - announcementLabel.Height) / 2);

            announcementLabel.BringToFront();

            // Start the fade-out effect
            FadeOutAnnouncement(announcementLabel);
        }

        private async void FadeOutAnnouncement(Label announcementLabel)
        {
            // Set initial opacity
            announcementLabel.ForeColor = Color.FromArgb(255, 255, 0, 0); // Fully opaque red

            // Fade out over 2 seconds
            for (int i = 255; i >= 0; i -= 5)
            {
                announcementLabel.ForeColor = Color.FromArgb(i, 255, 0, 0); // Change opacity while keeping red color
                await Task.Delay(50); // Wait for a short duration
            }

            // Remove the label from the form after fading out
            this.Controls.Remove(announcementLabel);
        }

        private void upBTN_Click(object sender, EventArgs e)
        {
            mode = "UP";
            upBTN.BackColor = Color.Blue;
            gameStateManager.GetSnake().move(mode);
        }

        private void downBTN_Click(object sender, EventArgs e)
        {
            mode = "DOWN";
            downBTN.BackColor = Color.Blue;
            gameStateManager.GetSnake().move(mode);
        }

        private void leftBTN_Click(object sender, EventArgs e)
        {
            mode = "LEFT";
            leftBTN.BackColor = Color.Blue;
            gameStateManager.GetSnake().move(mode);
        }

        private void rightBTN_Click(object sender, EventArgs e)
        {
            mode = "RIGHT";
            rightBTN.BackColor = Color.Blue;
            gameStateManager.GetSnake().move(mode);
        }

        private void KeyDOWNMovement(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            ResetButtonColors();

            if (e.KeyCode == Keys.W)
            {
                mode = "UP"; // Set mode to UP
                upBTN.BackColor = Color.Blue; // Change button color
                //mySnake.SetSprinting(isSprinting); // Update sprinting state
                gameStateManager.GetSnake().move(mode);
            }
            else if (e.KeyCode == Keys.S)
            {
                mode = "DOWN"; // Set mode to DOWN
                downBTN.BackColor = Color.Blue; // Change button color
                //mySnake.SetSprinting(isSprinting);
                gameStateManager.GetSnake().move(mode);
            }
            else if (e.KeyCode == Keys.A)
            {
                mode = "LEFT"; // Set mode to LEFT
                leftBTN.BackColor = Color.Blue; // Change button color
                //mySnake.SetSprinting(isSprinting);
                gameStateManager.GetSnake().move(mode);
            }
            else if (e.KeyCode == Keys.D)
            {
                mode = "RIGHT"; // Set mode to RIGHT
                rightBTN.BackColor = Color.Blue; // Change button color
                //mySnake.SetSprinting(isSprinting);
                gameStateManager.GetSnake().move(mode);
            }
            else if (e.KeyCode == Keys.ShiftKey)
            {
                isSprinting = true; // Enable sprinting
                mySnake.SetSprinting(isSprinting);
                gameStateManager.GetSnake().move(mode);
                //sprintLBL.Text = isSprinting.ToString(); // Update sprint label
            }
        }

        private void KeyPRESSMovement(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == 'w')
            {
                if (mode != "DOWN")
                {
                    mode = "UP";
                    upBTN.BackColor = Color.Blue;
                    gameStateManager.GetSnake().move(mode);
                }
            }
            else if (e.KeyChar == 's')
            {
                if (mode != "DOWN") 
                {
                    mode = "DOWN"; 
                    downBTN.BackColor = Color.Blue;
                    gameStateManager.GetSnake().move(mode);
                }
            }
            else if (e.KeyChar == 'a')
            {
                if (mode != "LEFT") 
                {
                    mode = "LEFT"; 
                    leftBTN.BackColor = Color.Blue;
                    gameStateManager.GetSnake().move(mode);
                }
            }
            else if (e.KeyChar == 'd')
            {
                if (mode != "RIGHT") 
                {
                    mode = "RIGHT"; 
                    rightBTN.BackColor = Color.Blue;
                    gameStateManager.GetSnake().move(mode);
                }
            }
        }

        private void KeyUPMovement(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.S || e.KeyCode == Keys.A || e.KeyCode == Keys.D)
            {
                modeLBL.Text = "REST"; // Stop movement
                ResetButtonColors(); // Reset all button colors to default
            }
            else if (e.KeyCode == Keys.ShiftKey)
            {
                isSprinting = false; // Disable sprinting
                //sprintLBL.Text = isSprinting.ToString(); // Update sprint label
                gameStateManager.GetSnake().SetSprinting(isSprinting);
            }
        }

        private void ResetButtonColors()
        {
            upBTN.BackColor = SystemColors.Control;
            downBTN.BackColor = SystemColors.Control;
            leftBTN.BackColor = SystemColors.Control;
            rightBTN.BackColor = SystemColors.Control;
        }

        private void startBTN_Click(object sender, EventArgs e)
        {
            if (!isRunning) // Only start if not already running
            {
                isRunning = true;
                gameTimeLogic.StartTimer();

                gameDrawLogic.UpdateGame(); // Ensure the UI is refreshed to draw the snake and apples

                gameSoundManagerHome.Stop(); // stops home form music
                player.PlayLooping();
            }
        }

        private void pauseBTN_Click(object sender, EventArgs e)
        {
            if (isRunning) // If the game is currently running
            {
                isRunning = false; // Stop the game loop
                gameTimeLogic.StopTimer(); // Stop the timer
                pauseBTN.Text = "Resume"; // Change button text to "Resume"
                player.Stop();
                ResetButtonColors(); // Reset all button colors to default

                GamePause gamePause = new GamePause();
                gamePause.Owner = this;
                gamePause.ShowDialog();
            }
        }

        private void exitBTN_Click(object sender, EventArgs e)
        {
            player.Stop();
            gameTimeLogic.StopTimer();
            gameDrawLogic.GameOver();
        }

        private void mapBTN_Click(object sender, EventArgs e)
        {
            FullMapView mapView = new FullMapView(gameStateManager.GetBoard());
            mapView.Owner = this;
            mapView.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Controls controls = new Controls();
            controls.Owner = this;
            controls.ShowDialog();
        }
    }
}