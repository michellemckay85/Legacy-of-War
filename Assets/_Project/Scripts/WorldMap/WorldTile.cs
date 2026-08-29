using LegacyOfWar.Economy;

namespace LegacyOfWar.WorldMap
{
    public class WorldTile
    {
        public int x;
        public int y;
        public TileType tileType = TileType.Empty;
        public ResourceType resourceType;
        public long resourceAmount;
        public int monsterLevel;
        public string ownerId;
    }
}
