using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    internal class GameTile
    {
        public enum TileType
        {
            Grass,
            Flower,
            Water,
            Sign,
            Explosion,
            Teleportation,
            TeleportationFixed,
            Spikes,
            Hill,
            HillFront,
            HillFrontCornerLeft,
            HillFrontCornerRight,
            HillSideLeft,
            HillSideRight,
            HillSideCornerLeft,
            HillSideCornerRight,
            HillBack,
            HillCentre,
            Button,
            Reward,
            Key
        }

        public TileType Type { get; private set; }
        public Image Texture { get; private set; }
        public bool IsWalkable { get; private set; }

        public GameTile(TileType type, Image texture, bool isWalkable)
        {
            Type = type;
            Texture = texture;
            IsWalkable = isWalkable;
        }

        public bool CheckIfWalkable()
        {
            return IsWalkable;
        }
    }
}
