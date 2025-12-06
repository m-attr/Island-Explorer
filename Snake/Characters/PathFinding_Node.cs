using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    internal class PathFinding_Node
    {
        public Position Position { get; set; }
        public PathFinding_Node Parent { get; set; }
        public int GCost { get; set; } // Cost from start to this node
        public int HCost { get; set; } // Heuristic cost to target
        public int FCost => GCost + HCost; // Total cost

        public PathFinding_Node(Position position)
        {
            Position = position;
        }
    }
}
