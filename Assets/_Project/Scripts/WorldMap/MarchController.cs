using System;
using System.Collections.Generic;
using LegacyOfWar.Core;
using LegacyOfWar.Economy;
using LegacyOfWar.Military;
using LegacyOfWar.Monetization;
using UnityEngine;

namespace LegacyOfWar.WorldMap
{
    public class MarchController : Singleton<MarchController>
    {
        [SerializeField] private float baseTilesPerSecond = 0.05f;

        private readonly List<March> _activeMarches = new List<March>();
        private readonly List<PendingReturn> _pendingReturns = new List<PendingReturn>();

        public IReadOnlyList<March> ActiveMarches => _activeMarches;

        public void InitializeDefaults()
        {
            _activeMarches.Clear();
            _pendingReturns.Clear();
        }

        public bool TryMarchToNearest(MarchType type, List<TroopStack> troopsToSend, ResourceType? gatherResource = null)
        {
            if (WorldMapManager.Instance == null)
            {
                return false;
            }

            TileType tileType;
            switch (type)
            {
                case MarchType.Gather:
                    tileType = TileType.ResourceNode;
                    break;
                case MarchType.Attack:
                    tileType = TileType.Wilds;
                    break;
                default:
                    return false;
            }

            if (!WorldMapManager.Instance.TryFindNearest(tileType, out var tile, gatherResource))
            {
                return false;
            }

            return TrySendMarch(type, tile.x, tile.y, troopsToSend);
        }

        public bool TrySendMarch(MarchType type, int targetX, int targetY, List<TroopStack> troopsToSend)
        {
            if (troopsToSend == null || troopsToSend.Count == 0 || TroopManager.Instance == null || WorldMapManager.Instance == null)
            {
                return false;
            }

            var tile = WorldMapManager.Instance.GetTile(targetX, targetY);
            if (!IsValidMarchTarget(type, tile))
            {
                return false;
            }

            var homeArmy = TroopManager.Instance.HomeArmy;
            foreach (var stack in troopsToSend)
            {
                if (homeArmy.GetCount(stack.type, stack.tier) < stack.count)
                {
                    return false;
                }
            }

            foreach (var stack in troopsToSend)
            {
                homeArmy.TryRemove(stack.type, stack.tier, stack.count);
            }

            var home = WorldMapManager.Instance.HomeCoordinate;
            var distance = WorldMapManager.Instance.GetDistance(home.x, home.y, targetX, targetY);
            var slowestSpeed = GetSlowestSpeed(troopsToSend);
            var travelSeconds = distance / Mathf.Max(0.01f, baseTilesPerSecond * slowestSpeed);
            travelSeconds *= VipBonuses.TimerMultiplier(VipBonuses.CurrentVip());

            var march = new March
            {
                marchType = type,
                targetX = targetX,
                targetY = targetY,
                outboundArmy = CloneStacks(troopsToSend),
                departUtcTicks = GameClock.UtcNowTicks,
                arriveUtcTicks = GameClock.SecondsFromNow(travelSeconds)
            };

            _activeMarches.Add(march);
            return true;
        }

        private static bool IsValidMarchTarget(MarchType type, WorldTile tile)
        {
            switch (type)
            {
                case MarchType.Gather:
                    return tile.tileType == TileType.ResourceNode && tile.resourceAmount > 0;
                case MarchType.Attack:
                    return tile.tileType == TileType.Wilds;
                default:
                    return false;
            }
        }

        private static List<TroopStack> CloneStacks(List<TroopStack> source)
        {
            var clone = new List<TroopStack>(source.Count);
            foreach (var stack in source)
            {
                clone.Add(new TroopStack(stack.type, stack.tier, stack.count));
            }
            return clone;
        }

        private float GetSlowestSpeed(List<TroopStack> stacks)
        {
            var slowest = float.MaxValue;
            var catalog = TroopManager.Instance.Catalog;
            foreach (var stack in stacks)
            {
                var definition = catalog != null ? catalog.Get(stack.type) : null;
                var tierData = definition != null ? definition.GetTier(stack.tier) : null;
                if (tierData != null)
                {
                    slowest = Mathf.Min(slowest, tierData.speed);
                }
            }
            return slowest == float.MaxValue ? 1f : slowest;
        }

        private void Update()
        {
            ProcessCompletedMarches();
        }

        public void ProcessCompletedMarches()
        {
            for (var i = _activeMarches.Count - 1; i >= 0; i--)
            {
                var march = _activeMarches[i];
                if (!march.resolved && GameClock.HasPassed(march.arriveUtcTicks))
                {
                    ResolveArrival(march);
                }

                if (march.resolved && GameClock.HasPassed(march.returnUtcTicks))
                {
                    _activeMarches.RemoveAt(i);
                }
            }

            if (TroopManager.Instance == null)
            {
                return;
            }

            for (var i = _pendingReturns.Count - 1; i >= 0; i--)
            {
                var pending = _pendingReturns[i];
                if (GameClock.HasPassed(pending.readyUtcTicks))
                {
                    foreach (var stack in pending.stacks)
                    {
                        TroopManager.Instance.HomeArmy.Add(stack.type, stack.tier, stack.count);
                    }
                    _pendingReturns.RemoveAt(i);
                }
            }
        }

        private void ResolveArrival(March march)
        {
            march.resolved = true;
            var tile = WorldMapManager.Instance.GetTile(march.targetX, march.targetY);
            var travelling = new Army();
            foreach (var stack in march.outboundArmy)
            {
                travelling.Add(stack.type, stack.tier, stack.count);
            }

            switch (march.marchType)
            {
                case MarchType.Gather:
                    ResolveGather(march, tile, travelling);
                    break;
                case MarchType.Attack:
                    ResolveAttack(march, tile, travelling);
                    break;
            }

            var travelSeconds = (march.arriveUtcTicks - march.departUtcTicks) / (double)TimeSpan.TicksPerSecond;
            march.returnUtcTicks = GameClock.SecondsFromNow(travelSeconds);
            march.survivors = travelling.CaptureState();
            _pendingReturns.Add(new PendingReturn { readyUtcTicks = march.returnUtcTicks, stacks = march.survivors });
        }

        private void ResolveGather(March march, WorldTile tile, Army travelling)
        {
            if (tile.tileType != TileType.ResourceNode || ResourceManager.Instance == null)
            {
                return;
            }

            var capacity = travelling.TotalLoad(TroopManager.Instance.Catalog);
            var freeCapacity = ResourceManager.Instance.GetFreeCapacity(tile.resourceType);
            var gathered = Math.Min(capacity, Math.Min(tile.resourceAmount, freeCapacity));
            if (gathered <= 0)
            {
                return;
            }

            WorldMapManager.Instance.DepleteResourceNode(tile.x, tile.y, gathered);
            ResourceManager.Instance.Add(tile.resourceType, gathered);
            march.rewardResourceType = tile.resourceType;
            march.rewardAmount = gathered;
            march.won = true;
        }

        private void ResolveAttack(March march, WorldTile tile, Army travelling)
        {
            if (tile.tileType != TileType.Wilds)
            {
                march.won = false;
                return;
            }

            var result = CombatResolver.ResolveAgainstMonster(travelling, tile.monsterLevel, TroopManager.Instance.Catalog);
            march.won = result.Won;
            march.rewardResourceType = ResourceType.Gold;
            march.rewardAmount = result.RewardAmount;

            if (result.RewardAmount > 0 && ResourceManager.Instance != null)
            {
                ResourceManager.Instance.TryAddUpTo(ResourceType.Gold, result.RewardAmount);
            }

            EventBus.Publish(new CombatResolvedEvent(result.Won));
        }

        public WorldMapSaveData CaptureState()
        {
            return new WorldMapSaveData
            {
                activeMarches = new List<March>(_activeMarches),
                pendingReturns = new List<PendingReturn>(_pendingReturns),
                tileDeltas = WorldMapManager.Instance != null
                    ? WorldMapManager.Instance.CaptureDeltas()
                    : new List<WorldTileDelta>()
            };
        }

        public void RestoreState(WorldMapSaveData data)
        {
            InitializeDefaults();
            if (data == null)
            {
                return;
            }

            _activeMarches.AddRange(data.activeMarches ?? new List<March>());
            _pendingReturns.AddRange(data.pendingReturns ?? new List<PendingReturn>());
        }
    }
}
