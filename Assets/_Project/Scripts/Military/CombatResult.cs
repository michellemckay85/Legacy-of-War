namespace LegacyOfWar.Military
{
    public class CombatResult
    {
        public bool AttackerWon;
        public Army AttackerLosses = new Army();
        public Army DefenderLosses = new Army();
        public double AttackerPower;
        public double DefenderPower;
    }
}
