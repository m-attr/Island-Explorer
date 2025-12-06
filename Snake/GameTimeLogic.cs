using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snake
{
    internal class GameTimeLogic
    {
        private GamePlay form;
        private Timer gameUpdate; // Timer for game updates
        private Timer gameTimer; // Timer for updating the timer label
        private Timer gameFPS; // Timer for calculating frames per second

        private int secondsElapsed = 0; // Counter for seconds
        private int frameCount = 0; // Count frames for FPS calculation
        private int fps = 0; // Current FPS
        private DateTime lastUpdateTime; // To track the last update time

        public const int frameInterval = 1000 / 60; // Target FPS interval
        private const int updateInterval = 100; // Update game logic every 100 ms

        public GameTimeLogic(GamePlay form)
        {
            this.form = form;

            // Initialize game update timer
            gameUpdate = new Timer();
            gameUpdate.Interval = frameInterval; 
            gameUpdate.Tick += GameUpdate_Tick; 
            gameUpdate.Start();

            // Initialize game timer
            gameTimer = new Timer();
            gameTimer.Interval = 1000; // Update every second
            gameTimer.Tick += GameTimer_Tick; 

            // Initialize FPS timer
            gameFPS = new Timer();
            gameFPS.Interval = 1000; // Update FPS every second
            gameFPS.Tick += GameFPSTick; 
            gameFPS.Start();

            lastUpdateTime = DateTime.Now; // Initialize last update time
        }

        private void GameUpdate_Tick(object sender, EventArgs e)
        {
            form.gameDrawLogic.UpdateGame(); 
            IncrementFrameCount();
        }

        internal void GameTimer_Tick(object sender, EventArgs e)
        {
            secondsElapsed++; // Increment seconds elapsed
            form.timerLBL.Text = secondsElapsed.ToString(); // Update timer label
        }

        // Add a method to start the timer
        public void StartTimer()
        {
            gameTimer.Start(); // Start the timer
            gameUpdate.Start();
        }

        // Add a method to stop the timer
        public void StopTimer()
        {
            gameTimer.Stop(); // Stop the timer
            gameUpdate.Stop();
        }

        private void GameFPSTick(object sender, EventArgs e)
        {
            fps = frameCount; // Set FPS to the number of frames counted
            form.fpsLBL.Text = fps.ToString(); // Update FPS label
            frameCount = 0; // Reset frame count for the next second
        }

        public void IncrementFrameCount()
        {
            frameCount++; // increment frame count
        }

        // New method to get elapsed time since the last update
        public int GetElapsedTime()
        {
            TimeSpan elapsed = DateTime.Now - lastUpdateTime; // Calculate elapsed time
            lastUpdateTime = DateTime.Now; // Update last update time
            return (int)elapsed.TotalMilliseconds; // Return elapsed time in milliseconds
        }
    }
}