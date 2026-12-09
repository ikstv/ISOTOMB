using System;
using Isotomb.Core;
using Isotomb.Prototype;

namespace Isotomb.Tests
{
    public static class GridContract
    {
        static Cell At(int x, int y) => new Cell(x, y);
        static RaidSession NewRaid() => new RaidSession(WarehouseFixture.Create());
        static void Check(bool condition, string error)
        {
            if (!condition) throw new InvalidOperationException(error);
        }

        public static void RejectsDiagonalWallAndOccupiedWithoutSpendingAp()
        {
            // The body is beyond a bend: the NPC stays put while testing collision.
            var raid = new RaidSession(new Grid("#########", "#..R..EB#", "#.#####.#",
                "#..C.N..#", "#S......#", "#########"));
            Check(raid.Player.Equals(At(1, 4)), "start at the second stalker entry");
            Check(!raid.TryMove(At(2, 3)), "diagonal rejected");
            Check(!raid.TryMove(At(0, 4)), "wall rejected");
            Check(!raid.TryMove(At(-1, 4)), "outside rejected");
            Check(!raid.TryMove(At(3, 4)), "nonadjacent rejected");
            Check(raid.Ap == 2 && raid.Phase == 1 && raid.Exposure == 0, "rejected moves change no counters");
            foreach (int x in new[] { 2, 3, 4, 5 })
            {
                if (raid.Ap == 0) raid.EndPlayerPhase();
                Check(raid.TryMove(At(x, 4)), "approach below NPC");
            }
            raid.EndPlayerPhase();
            Check(!raid.TryMove(At(5, 3)), "occupied NPC cell rejected");
            Check(raid.Player.Equals(At(5, 4)) && raid.Ap == 2 && raid.Phase == 3,
                "occupied rejection leaves player, phase and AP unchanged");
        }

        public static void BudgetResetsAfterNpcPhase()
        {
            var raid = NewRaid();
            Check(raid.TryMove(At(2, 4)), "first legal step");
            Check(raid.Ap == 1 && raid.Phase == 1, "one AP spent without advancing phase");
            Check(raid.TryMove(At(3, 4)), "second legal step");
            Check(raid.Ap == 0 && raid.Phase == 1, "zero AP does not auto-end player phase");
            Check(!raid.TryMove(At(4, 4)), "cannot move with no AP");
            raid.EndPlayerPhase();
            Check(raid.Ap == 2 && raid.Phase == 2, "explicit phase end refreshes budget");
            Check(raid.TryMove(At(4, 4)), "can move again");
        }

        public static void BothRoutesReachExitAndOnlyShortRouteCrossesRadiation()
        {
            Cell[] shortRoute = { At(1,3), At(1,2), At(1,1), At(2,1), At(3,1), At(4,1), At(5,1), At(6,1) };
            Cell[] longRoute = { At(2,4), At(3,4), At(4,4), At(5,4), At(6,4), At(7,4), At(7,3), At(7,2), At(7,1), At(6,1) };
            Check(shortRoute.Length < longRoute.Length, "radiation route really is shorter");
            Walk(shortRoute, 1);
            Walk(longRoute, 0);
        }

        static void Walk(Cell[] path, int expectedExposure)
        {
            var raid = NewRaid();
            Check(raid.Grid.TileAt(At(3,1)) == Tile.Radiation, "radiation tile known before moving");
            foreach (var next in path)
            {
                if (raid.Ap == 0) raid.EndPlayerPhase();
                var before = raid.Exposure;
                Check(raid.TryMove(next), "every route step must be legal");
                Check(raid.Exposure == before + (next.Equals(At(3,1)) ? 1 : 0),
                    "each move applies exactly the expected exposure");
            }
            Check(raid.Grid.TileAt(raid.Player) == Tile.Exit, "route ends on the exit");
            Check(raid.Exposure == expectedExposure, "only the short route incurs exposure");
        }
    }
}
