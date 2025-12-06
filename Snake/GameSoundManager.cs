using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio.Wave;

namespace Snake
{
    internal class GameSoundManager
    {
        private Dictionary<string, string> sounds; // Store sound file paths
        private IWavePlayer waveOutDevice; // For audio playback
        private AudioFileReader audioFileReader; // For reading audio files
        private string currentSound; // Track the currently playing sound
        private float volume;

        public GameSoundManager()
        {
            sounds = new Dictionary<string, string>
            {
                { "in-game", @"C:\Users\1007m\Downloads\xDeviruchi - 16 bit Fantasy & Adventure (2025)\xDeviruchi - 16 bit Fantasy & Adventure (2025)\mp3\19 - Where The Winds Roam.mp3" },
                { "home", @"C:\Users\1007m\Downloads\xDeviruchi - 16 bit Fantasy & Adventure (2025)\xDeviruchi - 16 bit Fantasy & Adventure (2025)\mp3\16 - The Calm Before The Storm.mp3" }
            };

            volume = 0.5f;
        }

        public void SetVolume(float newVolume)
        {
            // Ensure volume is between 0.0 and 1.0 without using Clamp
            if (newVolume < 0.0f)
            {
                volume = 0.0f; // Set to minimum
            }
            else if (newVolume > 1.0f)
            {
                volume = 1.0f; // Set to maximum
            }
            else
            {
                volume = newVolume; // Set to the new volume
            }

            if (audioFileReader != null)
            {
                audioFileReader.Volume = volume; // Set the volume of the audio file reader
            }
        }

        public void PlaySound(Form form, string soundName, bool loop = false)
        {
            if (sounds.ContainsKey(soundName))
            {
                // Stop any currently playing sound
                StopSound(currentSound);

                // Create a new wave out device and audio file reader
                waveOutDevice = new WaveOutEvent();
                audioFileReader = new AudioFileReader(sounds[soundName]);
                currentSound = soundName; // Set the current sound

                // Initialize the wave out device with the audio file reader
                waveOutDevice.Init(audioFileReader);
                waveOutDevice.Play(); // Play the sound

                if (loop)
                {
                    waveOutDevice.PlaybackStopped += (sender, e) =>
                    {
                        // Restart the sound when it finishes playing
                        PlaySound(form, soundName, true);
                    };
                }
            }
            else
            {
                Console.WriteLine($"Sound '{soundName}' not found.");
            }
        }

        public void StopSound(string soundName)
        {
            if (currentSound == soundName && waveOutDevice != null)
            {
                waveOutDevice.Stop(); // Stop playback
                waveOutDevice.Dispose(); // Dispose of the wave out device
                audioFileReader.Dispose(); // Dispose of the audio file reader
                waveOutDevice = null; // Reset the device
                audioFileReader = null; // Reset the reader
                currentSound = null; // Reset the current sound
            }
            else
            {
                Console.WriteLine($"No sound '{soundName}' is currently playing.");
            }
        }
    }
}
