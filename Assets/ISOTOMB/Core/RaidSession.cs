using System;

namespace Isotomb.Core
{
    public sealed class RaidSession
    {
        public const int PhaseBudget = 2;
        public Grid Grid { get; }
        public Cell Player { get; private set; }
        public int Ap { get; private set; } = PhaseBudget;
        public int Exposure { get; private set; }
        public int Phase { get; private set; } = 1;

        public RaidSession(Grid grid)
        {
            Grid = grid ?? throw new ArgumentNullException(nameof(grid));
            Player = grid.Spawn;
        }

        public bool TryMove(Cell destination)
        {
            if (Ap == 0 || !Grid.Contains(destination) || destination.Equals(Grid.Npc))
                return false;
            var distance = Math.Abs(destination.X - Player.X) + Math.Abs(destination.Y - Player.Y);
            var tile = Grid.TileAt(destination);
            if (distance != 1 || tile == Tile.Wall)
                return false;

            Player = destination;
            Ap--;
            if (tile == Tile.Radiation) Exposure++;
            return true;
        }

        public void EndPlayerPhase()
        {
            // The stage-one NPC is a static blocker. Its actions belong to the next stage.
            Phase++;
            Ap = PhaseBudget;
        }
    }
}
