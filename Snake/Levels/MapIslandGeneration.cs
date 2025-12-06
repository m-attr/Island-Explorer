using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    internal class IslandGeneration
    {
        private PerlinNoise noise; 

        public IslandGeneration(ConcurrentDictionary<Position, int> tileIDs, int maxRow, int maxCol, int seed) 
        {
            this.noise = new PerlinNoise(seed); // initialize custom PerlinNoise with a seed

            GenerateIsland(tileIDs, maxRow, maxCol);
        }

        public void GenerateIsland(ConcurrentDictionary<Position, int> tileIDs, int maxRow, int maxCol)
        {
            float scale = 1f;
            float noiseScale = 0.1f * scale;

            // Center of the island
            float centerX = maxCol / 2f;
            float centerY = maxRow / 2f;

            // Maximum distance from the center
            float maxDistance = (float)Math.Sqrt(centerX * centerX + centerY * centerY);

            for (int row = 0; row < maxRow; row++)
            {
                for (int col = 0; col < maxCol; col++)
                {
                    // Calculate distance from the center at current point
                    float distance = (float)Math.Sqrt((col - centerX) * (col - centerX) + (row - centerY) * (row - centerY));

                    // Get the distance ratio from center
                    float normalizedDistance = distance / maxDistance;

                    // Calculate altitude based on distance (further away returns a higher value)
                    float altitude = 0.75f - 2f * distance / maxDistance; 

                    // Apply Perlin noise to the altitude using custom PerlinNoise
                    altitude += 2 * (float)noise.Noise(col * noiseScale, row * noiseScale) - 1; // Scale the noise effect -> -1 to only have values from -1 to 1

                    // Determine tile ID based on altitude
                    int tileID = DetermineTileID(altitude);

                    // Update the tileIDs dictionary
                    Position pos = new Position(row, col);
                    tileIDs[pos] = tileID;
                }
            }

            UpdateHillTileIDs(tileIDs,50,50);
        }

        private int DetermineTileID(float altitude)
        {
            // Example logic to determine tile ID based on altitude
            if (altitude < 0f)
            {
                return 4; //water
            }
            else if (altitude >= 0f && altitude < 0.4f)
            {
                return 1; //grass
            }
            else
            {
                return 2; //hill
            }
        }

        public void UpdateHillTileIDs(ConcurrentDictionary<Position, int> tileIDs, int maxRow, int maxCol)
        {
            ConcurrentDictionary<Position, int> defaultTileIDs = CloneConcurrentDictionary(tileIDs);

            // Iterate through all positions in the tileIDs dictionary
            foreach (var kvp in defaultTileIDs)
            {
                Position pos = kvp.Key;
                int currentTileID = kvp.Value;
                
                // Check if the current tile is a hill tile
                if (currentTileID == 2) // Hill tile
                {
                    // Determine the new tile ID based on its position
                    int newTileID = DetermineHillTilePosition(defaultTileIDs, pos, maxRow, maxCol);
                    tileIDs[pos] = newTileID; // Update the tile ID
                }
            }
        }

        private int DetermineHillTilePosition(ConcurrentDictionary<Position, int> tileIDs, Position pos, int maxRow, int maxCol)
        {
            int row = pos.getRowNo();
            int col = pos.getColNo();

            // Check neighboring tiles
            bool hasBack = (row > 0 && tileIDs.TryGetValue(new Position(row - 1, col), out int frontTileID) && frontTileID == 2);
            bool hasLeft = (col > 0 && tileIDs.TryGetValue(new Position(row, col - 1), out int leftTileID) && leftTileID == 2);
            bool hasRight = (col < maxCol - 1 && tileIDs.TryGetValue(new Position(row, col + 1), out int rightTileID) && rightTileID == 2);
            bool hasFront = (row < maxRow - 1 && tileIDs.TryGetValue(new Position(row + 1, col), out int backTileID) && backTileID == 2);

            // Determine the new tile ID based on the position
            if (hasFront && hasLeft && hasRight && hasBack)
            {
                return 29; // Centre 
            }
            else if (!hasFront && hasLeft && hasRight && hasBack)
            {
                return 21; // Front 
            }
            else if (!hasFront && !hasLeft && hasRight && hasBack)
            {
                return 22; // Front Left Corner 
            }
            else if (!hasFront && hasLeft && !hasRight && hasBack)
            {
                return 23; // Front Right Corner
            }
            else if (!hasBack && hasLeft && hasRight && hasFront)
            {
                return 28; // Back
            }
            else if (hasBack && !hasLeft && hasRight && hasFront)
            {
                return 24; // Side Left 
            }
            else if (hasBack && hasLeft && !hasRight && hasFront)
            {
                return 25; // Side Right 
            }
            else if (!hasBack && !hasLeft && hasRight && hasFront)
            {
                return 26; // Side Left Corner
            }
            else if (!hasBack && hasLeft && !hasRight && hasFront)
            {
                return 27; // Side Right Corner
            }
            else
            {
                return 2; // Centre (default case)
            }
        }

        public static ConcurrentDictionary<Position, int> CloneConcurrentDictionary(ConcurrentDictionary<Position, int> originalDict)
        {
            var clonedDict = new ConcurrentDictionary<Position, int>();

            foreach (var kvp in originalDict)
            {
                clonedDict.TryAdd(kvp.Key, kvp.Value);
            }

            return clonedDict;
        }

    }
}
