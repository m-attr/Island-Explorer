using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snake
{
    internal class TileKey
    {
        public ConcurrentDictionary<Position, bool> hasKey { get; private set; }

        public TileKey()
        {
            hasKey = new ConcurrentDictionary<Position, bool>();
        }

        public void AddKey(Position position)
        {
            hasKey.TryAdd(position, false); // Initialize button state to false
        }

        public bool hasObtainedKey(Position position)
        {
            return hasKey.TryGetValue(position, out bool state) && state;
        }

        public void ObtaintedKey(Position position)
        {
            hasKey[position] = true; // Set button state to true
        }
    }
}
