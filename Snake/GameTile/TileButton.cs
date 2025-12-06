using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    internal class TileButton
    {
        public ConcurrentDictionary<Position, bool> ButtonStates { get; private set; }

        public TileButton()
        {
            ButtonStates = new ConcurrentDictionary<Position, bool>();
        }

        public void AddButton(Position position)
        {
            ButtonStates.TryAdd(position, false); // Initialize button state to false
        }

        public bool IsButtonPressed(Position position)
        {
            return ButtonStates.TryGetValue(position, out bool state) && state;
        }

        public void PressButton(Position position)
        {
            ButtonStates[position] = true; // Set button state to true
        }
    }
}
