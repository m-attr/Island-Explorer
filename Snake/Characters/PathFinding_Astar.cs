using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    // Estimated Cost Function h(n) +  wActual Cost
    // h(n) allows to prioritze node that are more likely to reach the end node quicker since it doesn't overestimates the node length
    internal class A_star_PathFinding
    {
        private Board board; // Reference to the game board

        public A_star_PathFinding(Board board)
        {
            this.board = board;
        }

        public List<Position> FindPath(Position start, Position target)
        {
            List<PathFinding_Node> openSet = new List<PathFinding_Node>();
            HashSet<PathFinding_Node> closedSet = new HashSet<PathFinding_Node>();

            PathFinding_Node startNode = new PathFinding_Node(start);
            PathFinding_Node targetNode = new PathFinding_Node(target);
            openSet.Add(startNode);

            while (openSet.Count > 0)
            {
                // Ensures that first node is most probable node to look at first using the lowes
                // Problem causing lag due to complex backtracking causing overload -> movement overload -> solution : detection radius
                PathFinding_Node currentNode = openSet.OrderBy(node => node.FCost).ThenBy(node => node.HCost).First();

                if (currentNode.Position.getRowNo() == target.getRowNo() && currentNode.Position.getColNo() == target.getColNo())
                {
                    return RetracePath(startNode, currentNode);
                }

                openSet.Remove(currentNode);
                closedSet.Add(currentNode);

                // moves to next node
                foreach (var neighbor in GetNeighbors(currentNode))
                {
                    if (closedSet.Contains(neighbor) || !IsWalkable(neighbor.Position)) // if not walkable tile or already inadmissable and inside closet set
                    {
                        continue; // skip if neighbor is already evaluated or not walkable
                    }

                    // update the new actual cost
                    int newCostToNeighbor = currentNode.GCost + GetDistance(currentNode, neighbor);
                    if (newCostToNeighbor < neighbor.GCost || !openSet.Contains(neighbor))
                    {
                        neighbor.GCost = newCostToNeighbor; // actual cost value
                        neighbor.HCost = GetDistance(neighbor, targetNode); // estimated cost value
                        neighbor.Parent = currentNode; // keeps track of the current node visit for backtracking when moved to the new node

                        // if the new neighbour of current tile not in openset, add it to the list
                        if (!openSet.Contains(neighbor))
                        {
                            openSet.Add(neighbor);
                        }
                    }
                }
            }

            return null; // No path found
        }

        private List<PathFinding_Node> GetNeighbors(PathFinding_Node node)
        {
            List<PathFinding_Node> neighbors = new List<PathFinding_Node>();

            // Define possible movements as a nested list
            List<List<int>> directions = new List<List<int>>
            {
                new List<int> { -1, 0 }, // Up
                new List<int> { 1, 0 },  // Down
                new List<int> { 0, -1 }, // Left
                new List<int> { 0, 1 }   // Right
            };

            foreach (var direction in directions)
            {
                int newRow = node.Position.getRowNo() + direction[0];
                int newCol = node.Position.getColNo() + direction[1];
                neighbors.Add(new PathFinding_Node(new Position(newRow, newCol)));
            }

            return neighbors;
        }

        private bool IsWalkable(Position position)
        {
            // Check if the position is within bounds and if it exists in the tileIDs dictionary
            if (board.tileIDs.ContainsKey(position))
            {
                // Assuming 2 is the ID for bushes and 4 is the ID for water
                return board.tileIDs[position] != 2 && board.tileIDs[position] != 4; // Return true if the tile is walkable
            }
            return true; // If the position is not in the dictionary, consider it walkable
        }


        private int GetDistance(PathFinding_Node a, PathFinding_Node b)
        {
            int dstX = Math.Abs(a.Position.getRowNo() - b.Position.getRowNo());
            int dstY = Math.Abs(a.Position.getColNo() - b.Position.getColNo());
            return dstX + dstY; // Manhattan distance estimate function
        }

        // goes back to paretn node oringally set
        private List<Position> RetracePath(PathFinding_Node startNode, PathFinding_Node endNode)
        {
            List<Position> path = new List<Position>();
            PathFinding_Node currentNode = endNode;

            while (currentNode != startNode)
            {
                path.Add(currentNode.Position);
                currentNode = currentNode.Parent;
            }

            path.Reverse(); // Reverse the path to get it from start to end
            return path;
        }
    }
}
