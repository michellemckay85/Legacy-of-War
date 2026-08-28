using System;
using System.Collections.Generic;
using LegacyOfWar.Core;
using LegacyOfWar.Economy;
using UnityEngine;

namespace LegacyOfWar.WorldMap
{
    /// <summary>
    /// A single-device stand-in for what a real shared world map needs a backend
    /// service for. Tiles regenerate deterministically each session (not persisted);
    /// see README "Multiplayer roadmap" for what a live shared map requires.
    /// </summary>
    public class WorldMapManager : Singleton<WorldMapManager>
    {
        [SerializeField] private int mapWidth = 200;
        [SerializeField] private int mapHeight = 200;
        [SerializeField] private int homeCityX = 100;
        [SerializeField] private int homeCityY = 100;
        [SerializeField] private string localPlayerId = "local_player";
        [SerializeField] private int proceduralTileCount = 500;
        [SerializeField] private int proceduralSeed = 12345;

        private readonly Dictionary<(int x, int y), WorldTile> _tiles = new Dictionary<(int, int), WorldTile>();

        public (int x, int y) HomeCoordinate => (homeCityX, homeCityY);

        public void InitializeDefaults()
        {
            _tiles.Clear();
            PlaceCity(homeCityX, homeCityY, localPlayerId);
            GenerateProceduralTiles();
        }

        private void GenerateProceduralTiles()
        {
            var rng = new Random(proceduralSeed);
            for (var i = 0; i < proceduralTileCount; i++)
            {
                var x = rng.Next(0, mapWidth);
                var y = rng.Next(0, mapHeight);
                if (_tiles.ContainsKey((x, y)))
                {
                    continue;
                }

                if (rng.NextDouble() < 0.5)
                {
                    var resourceType = (ResourceType)rng.Next(0, 4);
                    _tiles[(x, y)] = new WorldTile
                    {
                        x = x,
                        y = y,
                        tileType = TileType.ResourceNode,
                        resourceType = resourceType,
                        resourceAmount = 5000 + rng.Next(0, 20000)
                    };
                }
                else
                {
                    _tiles[(x, y)] = new WorldTile
                    {
                        x = x,
                        y = y,
                        tileType = TileType.Wilds,
                        monsterLevel = 1 + rng.Next(0, 10)
                    };
                }
            }
        }

        public void PlaceCity(int x, int y, string ownerId)
        {
            _tiles[(x, y)] = new WorldTile { x = x, y = y, tileType = TileType.PlayerCity, ownerId = ownerId };
        }

        public WorldTile GetTile(int x, int y)
        {
            return _tiles.TryGetValue((x, y), out var tile) ? tile : new WorldTile { x = x, y = y, tileType = TileType.Empty };
        }

        public void DepleteResourceNode(int x, int y, long amountTaken)
        {
            if (_tiles.TryGetValue((x, y), out var tile) && tile.tileType == TileType.ResourceNode)
            {
                tile.resourceAmount = Math.Max(0, tile.resourceAmount - amountTaken);
                if (tile.resourceAmount == 0)
                {
                    _tiles.Remove((x, y));
                }
            }
        }

        public float GetDistance(int x1, int y1, int x2, int y2)
        {
            return Vector2.Distance(new Vector2(x1, y1), new Vector2(x2, y2));
        }
    }
}
