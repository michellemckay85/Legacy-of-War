using System;
using System.Collections.Generic;

namespace LegacyOfWar.Military
{
    /// <summary>
    /// Simplified power-comparison combat model: the loser always takes heavier
    /// casualties, and closer fights are bloodier for both sides. This is a
    /// deliberately basic first pass meant to be tuned once real playtesting data exists.
    /// </summary>
    public static class CombatResolver
    {
        public static CombatResult Resolve(Army attacker, Army defender, TroopCatalog catalog, float defenderWallBonusPercent, Random rng = null)
        {
            rng ??= new Random();

            var attackPower = attacker.TotalPower(catalog, true) * RandomVariance(rng);
            var defensePower = defender.TotalPower(catalog, false) * (1.0 + defenderWallBonusPercent / 100.0) * RandomVariance(rng);

            var attackerWon = attackPower > defensePower;
            var closeness = ComputeCloseness(attackPower, defensePower);

            var attackerLossFraction = attackerWon ? closeness * 0.3 : 0.5 + closeness * 0.3;
            var defenderLossFraction = attackerWon ? 0.5 + closeness * 0.3 : closeness * 0.3;

            var result = new CombatResult
            {
                AttackerWon = attackerWon,
                AttackerPower = attackPower,
                DefenderPower = defensePower,
                AttackerLosses = ApplyLosses(attacker, attackerLossFraction),
                DefenderLosses = ApplyLosses(defender, defenderLossFraction)
            };

            return result;
        }

        public static MonsterCombatResult ResolveAgainstMonster(Army attacker, int monsterLevel, TroopCatalog catalog, Random rng = null)
        {
            rng ??= new Random();

            const double powerPerLevel = 500;
            const long rewardPerLevel = 2000;

            var monsterPower = monsterLevel * powerPerLevel;
            var attackPower = attacker.TotalPower(catalog, true) * RandomVariance(rng);

            var won = attackPower > monsterPower;
            var closeness = ComputeCloseness(attackPower, monsterPower);
            var lossFraction = won ? closeness * 0.2 : 0.6 + closeness * 0.2;

            return new MonsterCombatResult
            {
                Won = won,
                Losses = ApplyLosses(attacker, lossFraction),
                RewardAmount = won ? monsterLevel * rewardPerLevel : 0
            };
        }

        private static double RandomVariance(Random rng)
        {
            return 0.9 + rng.NextDouble() * 0.2;
        }

        private static double ComputeCloseness(double a, double b)
        {
            var high = Math.Max(a, b);
            var low = Math.Min(a, b);
            return high <= 0 ? 0 : low / high;
        }

        private static Army ApplyLosses(Army army, double fraction)
        {
            var losses = new Army();
            var snapshot = new List<TroopStack>(army.Stacks);
            foreach (var stack in snapshot)
            {
                var lost = Math.Min(stack.count, (long)Math.Round(stack.count * fraction));
                if (lost <= 0)
                {
                    continue;
                }

                army.TryRemove(stack.type, stack.tier, lost);
                losses.Add(stack.type, stack.tier, lost);
            }
            return losses;
        }
    }
}
