using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    internal class GameTileManager
    {
        private Dictionary<GameTile.TileType, GameTile> tiles;

        public GameTileManager()
        {
            tiles = new Dictionary<GameTile.TileType, GameTile>
            {
                // Terrain Tiles
                { GameTile.TileType.Grass, new GameTile(GameTile.TileType.Grass, Properties.Resources.Grass, true) },
                { GameTile.TileType.Flower, new GameTile(GameTile.TileType.Flower, Properties.Resources.Flower, true) },
                { GameTile.TileType.Water, new GameTile(GameTile.TileType.Water, Properties.Resources.Water, false) },
                { GameTile.TileType.Sign, new GameTile(GameTile.TileType.Sign, Properties.Resources.sign, false) },
                { GameTile.TileType.Button, new GameTile(GameTile.TileType.Button, Properties.Resources.buttonup, true) },
                { GameTile.TileType.Reward, new GameTile(GameTile.TileType.Reward, Properties.Resources.Coin, true) },
                { GameTile.TileType.Key, new GameTile(GameTile.TileType.Key, Properties.Resources.Key, true) },

                // Terrain Hill Tile
                { GameTile.TileType.Hill, new GameTile(GameTile.TileType.Hill, Properties.Resources.HillBackUp, false) },
                { GameTile.TileType.HillFront, new GameTile(GameTile.TileType.Hill, Properties.Resources.HillFront, false) },
                { GameTile.TileType.HillFrontCornerLeft, new GameTile(GameTile.TileType.Hill, Properties.Resources.HillFrontCornerLeft, false) },
                { GameTile.TileType.HillFrontCornerRight, new GameTile(GameTile.TileType.Hill, Properties.Resources.HillFrontCornerRight, false) },
                { GameTile.TileType.HillSideLeft, new GameTile(GameTile.TileType.Hill, Properties.Resources.HillSideLeft, false) },
                { GameTile.TileType.HillSideRight, new GameTile(GameTile.TileType.Hill, Properties.Resources.HillSideRight, false) },
                { GameTile.TileType.HillSideCornerLeft, new GameTile(GameTile.TileType.Hill, Properties.Resources.HillSideCornerLeft, false) },
                { GameTile.TileType.HillSideCornerRight, new GameTile(GameTile.TileType.Hill, Properties.Resources.HillSideCornerRight, false) },
                { GameTile.TileType.HillBack, new GameTile(GameTile.TileType.Hill, Properties.Resources.HillBack, false) },
                { GameTile.TileType.HillCentre, new GameTile(GameTile.TileType.HillCentre, Properties.Resources.HillCentre, false) },

                // Special Tiles
                { GameTile.TileType.Explosion, new GameTile(GameTile.TileType.Explosion, Properties.Resources.explosion, true) },
                { GameTile.TileType.Teleportation, new GameTile(GameTile.TileType.Teleportation, Properties.Resources.teleport, true) },
                { GameTile.TileType.TeleportationFixed, new GameTile(GameTile.TileType.TeleportationFixed, Properties.Resources.teleport, true) },
                { GameTile.TileType.Spikes, new GameTile(GameTile.TileType.Spikes, Properties.Resources.spike, false) }
            };
        } 

        public GameTile.TileType GetTileType(int tileID)
        {
            switch (tileID)
            {
                case 1: return GameTile.TileType.Grass;
                case 2: return GameTile.TileType.Hill;
                case 3: return GameTile.TileType.Flower;
                case 4: return GameTile.TileType.Water;
                case 5: return GameTile.TileType.Explosion;
                case 6: return GameTile.TileType.Teleportation;
                case 7: return GameTile.TileType.Spikes;
                case 8: return GameTile.TileType.Sign;
                case 9: return GameTile.TileType.TeleportationFixed;
                case 10: return GameTile.TileType.Button;
                case 11: return GameTile.TileType.Reward;
                case 12: return GameTile.TileType.Key;
                case 21: return GameTile.TileType.HillFront;
                case 22: return GameTile.TileType.HillFrontCornerLeft;
                case 23: return GameTile.TileType.HillFrontCornerRight;
                case 24: return GameTile.TileType.HillSideLeft;
                case 25: return GameTile.TileType.HillSideRight;
                case 26: return GameTile.TileType.HillSideCornerLeft;
                case 27: return GameTile.TileType.HillSideCornerRight;
                case 28: return GameTile.TileType.HillBack;
                case 29: return GameTile.TileType.HillCentre;

                // Add more cases for additional tile types
                default: throw new ArgumentException($"Invalid tile ID: {tileID}");
            }
        }

        public Image GetTileImage(int tileID)
        {
            GameTile.TileType type = GetTileType(tileID);
            return GetTileImage(type);
        }

        public Image GetTileImage(GameTile.TileType type)
        {
            if (tiles.ContainsKey(type)) // if dict contains requested tile type
            {
                return tiles[type].Texture; // return the image
            }
            return null; // Return no picture (default)
        }

        public bool IsTileWalkable(GameTile.TileType type)
        {
            if (tiles.ContainsKey(type))
            {
                return tiles[type].CheckIfWalkable();
            }
            return false; // Default to not walkable if tile type is not found
        }
    }
}
