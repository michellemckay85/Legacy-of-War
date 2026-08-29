using System;
using System.Collections.Generic;
using LegacyOfWar.Core;
using LegacyOfWar.Economy;
using UnityEngine;

namespace LegacyOfWar.WorldMap
{
    /// <summary>
    /// A single-device stand-in for what a real shared world map needs a backend
    /// service for. The base map regenerates from a fixed seed; depletes and
    /// removals are persisted as deltas so gather progress survives restarts.
    /// </summary>
    public class WorldMapManager : Singleton<WorldMapManager>
    {
        [SerializeField] private int mapWidth = 200;
        [SerializeField] private int mapHeight = 200;
        [SerializeField] private int homeCityX = 100;
        [SerializeField] private int homeCityY = 100;
        [SerializeField] private int proceduralTileCount = 500;
        [SerializeField] private int proceduralSeed = 12345;

        private readonly Dictionary<(int x, int y), WorldTile> _tiles = new Dictionary<(int, int), WorldTile>();
        private readonly HashSet<(int x, int y)> _removedTiles = new HashSet<(int, int)>();

        public (int x, int y) HomeCoordinate => (homeCityX, homeCityY);
        public int MapWidth => mapWidth;
        public int MapHeight => mapHeight;

        public void InitializeDefaults()
        {
            _tiles.Clear();
            _removedTiles.Clear();
            PlaceCity(homeCityX, homeCityY, PlayerProfile.PlayerId);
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
            _removedTiles.Remove((x, y));
        }

        public WorldTile GetTile(int x, int y)
        {
            if (_removedTiles.Contains((x, y)))
            {
                return new WorldTile { x = x, y = y, tileType = TileType.Empty };
            }

            return _tiles.TryGetValue((x, y), out var tile) ? tile : new WorldTile { x = x, y = y, tileType = TileType.Empty };
        }

        public void DepleteResourceNode(int x, int y, long amountTaken)
        {
            if (!_tiles.TryGetValue((x, y), out var tile) || tile.tileType != TileType.ResourceNode)
            {
                return;
            }

            tile.resourceAmount = Math.Max(0, tile.resourceAmount - amountTaken);
            if (tile.resourceAmount == 0)
            {
                _tiles.Remove((x, y));
                _removedTiles.Add((x, y));
            }
        }

        public float GetDistance(int x1, int y1, int x2, int y2)
        {
            return Vector2.Distance(new Vector2(x1, y1), new Vector2(x2, y2));
        }

        public bool TryFindNearest(TileType tileType, out WorldTile tile, ResourceType? resourceFilter = null)
        {
            tile = null;
            var bestDistance = float.MaxValue;
            var home = HomeCoordinate;

            foreach (var candidate in _tiles.Values)
            {
                if (candidate.tileType != tileType)
                {
                    continue;
                }

                if (tileType == TileType.ResourceNode && resourceFilter.HasValue && candidate.resourceType != resourceFilter.Value)
                {
                    continue;
                }

                if (tileType == TileType.ResourceNode && candidate.resourceAmount <= 0)
                {
                    continue;
                }

                var distance = GetDistance(home.x, home.y, candidate.x, candidate.y);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    tile = candidate;
                }
            }

            return tile != null;
        }

        public List<WorldTileDelta> CaptureDeltas()
        {
            var deltas = new List<WorldTileDelta>();
            var baseline = BuildBaselineAmounts();

            foreach (var removed in _removedTiles)
            {
                deltas.Add(new WorldTileDelta
                {
                    x = removed.x,
                    y = removed.y,
                    removed = true
                });
            }

            foreach (var pair in _tiles)
            {
                if (pair.Value.tileType != TileType.ResourceNode)
                {
                    continue;
                }

                if (!baseline.TryGetValue(pair.Key, out var originalAmount))
                {
                    continue;
                }

                if (pair.Value.resourceAmount != originalAmount)
                {
                    deltas.Add(new WorldTileDelta
                    {
                        x = pair.Key.x,
                        y = pair.Key.y,
                        removed = false,
                        resourceAmount = pair.Value.resourceAmount
                    });
                }
            }

            return deltas;
        }

        public void ApplyDeltas(List<WorldTileDelta> deltas)
        {
            if (deltas == null)
            {
                return;
            }

            foreach (var delta in deltas)
            {
                if (delta.removed)
                {
                    _tiles.Remove((delta.x, delta.y));
                    _removedTiles.Add((delta.x, delta.y));
                    continue;
                }

                if (_tiles.TryGetValue((delta.x, delta.y), out var tile) && tile.tileType == TileType.ResourceNode)
                {
                    tile.resourceAmount = Math.Max(0, delta.resourceAmount);
                    if (tile.resourceAmount == 0)
                    {
                        _tiles.Remove((delta.x, delta.y));
                        _removedTiles.Add((delta.x, delta.y));
                    }
                }
            }
        }

        private Dictionary<(int x, int y), long> BuildBaselineAmounts()
        {
            // Mirror GenerateProceduralTiles RNG consumption exactly so deltas
            // compare against the same original resource amounts.
            var amounts = new Dictionary<(int, int), long>();
            var occupied = new HashSet<(int, int)> { (homeCityX, homeCityY) };
            var rng = new Random(proceduralSeed);
            for (var i = 0; i < proceduralTileCount; i++)
            {
                var x = rng.Next(0, mapWidth);
                var y = rng.Next(0, mapHeight);
                if (!occupied.Add((x, y)))
                {
                    continue;
                }

                if (rng.NextDouble() < 0.5)
                {
                    rng.Next(0, 4); // resource type
                    amounts[(x, y)] = 5000 + rng.Next(0, 20000);
                }
                else
                {
                    rng.Next(0, 10); // monster level
                }
            }

            return amounts;
        }
    }
}
