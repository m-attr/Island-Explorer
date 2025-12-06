using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    internal class TileSign
    {
        private Dictionary<Position, string> signMessages; // Dictionary to hold messages for each position

        public TileSign()
        {
            signMessages = new Dictionary<Position, string>();
        }

        public void AddSignMessage(Position position, string message)
        {
            signMessages[position] = message; // Add or update the message for the given position
        }

        public string GetSignMessage(Position position)
        {
            return signMessages.TryGetValue(position, out var message) ? message : null; // Retrieve the message for the position
        }

        public bool IsAdjacent(Position position1, Position position2)
        {
            return (Math.Abs(position1.getRowNo() - position2.getRowNo()) <= 1 &&
                    Math.Abs(position1.getColNo() - position2.getColNo()) <= 1);
        }
    }
}
