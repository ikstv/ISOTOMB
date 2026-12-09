using System;
using Isotomb.Core;
using Isotomb.Prototype;

namespace Isotomb.Tests
{
    public static class RecoveryContract
    {
        static Cell At(int x, int y) => new Cell(x, y);
        static void Check(bool condition, string detail) { if (!condition) throw new InvalidOperationException(detail); }

        public static void PlayerFirstPreservesSingleDatapad()
        {
            var raid = WarehouseFixture.Start();
            var id = raid.Datapad.Id;
            Check(raid.Datapad.Holder == Holder.Body, "one item initially on the body");
            Check(raid.TryTakeDatapadFrom(Holder.Body), "adjacent player recovers item");
            Check(raid.Datapad.Id == id && raid.Datapad.Holder == Holder.Player, "same ID, new holder");
            Check(!raid.TryTakeDatapadFrom(Holder.Body), "original holder cannot duplicate it");
            raid.EndPlayerPhase();
            Check(raid.Datapad.Holder == Holder.Player, "NPC cannot move a missing item");
        }

        public static void NpcFirstActsOnlyInNpcPhaseAndReturnsSameItem()
        {
            var raid = WarehouseFixture.Start();
            var id = raid.Datapad.Id;
            Check(raid.TryMove(At(2,4)), "first step");
            Check(raid.Npc.Equals(At(5,3)) && raid.Datapad.Holder == Holder.Body, "player movement never triggers NPC");
            raid.EndPlayerPhase();
            Check(raid.Npc.Equals(At(4,3)) && raid.Datapad.Holder == Holder.Body, "first NPC phase takes one step");
            raid.EndPlayerPhase();
            raid.EndPlayerPhase();
            Check(raid.Npc.Equals(At(2,3)) && raid.Datapad.Holder == Holder.Npc, "NPC must reach adjacent body");
            Check(raid.TryTakeDatapadFrom(Holder.Npc), "prototype interaction recovers adjacent, visible NPC's item");
            Check(raid.Datapad.Id == id && raid.Datapad.Holder == Holder.Player &&
                  !raid.TryTakeDatapadFrom(Holder.Npc), "same item moves exactly once");
        }

        public static void SearchRespectsReachAndCostsNoApOrTime()
        {
            var raid = WarehouseFixture.Start();
            Check(!raid.TryTakeDatapadFrom(Holder.Npc), "distant NPC cannot be searched");
            Check(raid.TryMove(At(2,4)) && raid.TryMove(At(1,4)), "exhaust AP beside body");
            Check(raid.TryTakeDatapadFrom(Holder.Body), "allowed at zero AP");
            Check(raid.Ap == 0 && raid.Phase == 1 && raid.Npc.Equals(At(5,3)), "search does not advance time");
            var other = WarehouseFixture.Start();
            Check(other.TryMove(At(2,4)), "move diagonally relative to body");
            Check(!other.TryTakeDatapadFrom(Holder.Body), "diagonally adjacent search rejected");
        }

        public static void FogPreservesOnlyLayoutAndHidesUnseenTransfer()
        {
            var raid = WarehouseFixture.Start();
            var view = raid.GetVisibleView();
            Check(view.At(At(3,1)).Sight == Sight.Remembered && view.At(At(3,1)).Layout == Tile.Radiation,
                "inherited hazard layout is known; contents are not exposed");
            Check(view.At(At(7,1)).Sight == Sight.Unseen && view.At(At(7,1)).Layout == null,
                "unexplored geometry stays hidden");
            Check(raid.TryMove(At(1,3)) && raid.TryMove(At(1,2)), "move out of sight before NPC transfer");
            raid.EndPlayerPhase();
            Check(raid.TryMove(At(1,1)) && raid.TryMove(At(2,1)), "round the corner");
            raid.EndPlayerPhase();
            Check(raid.TryMove(At(3,1)), "take cover behind the solid wall");
            raid.EndPlayerPhase();
            Check(raid.Datapad.Holder == Holder.Npc, "hidden simulation actually moved item");
            view = raid.GetVisibleView();
            Check(view.At(At(1,3)).Sight == Sight.Remembered && view.At(At(1,3)).Layout == Tile.Floor,
                "remembered body location has only geometry");
            Check(!view.At(raid.Npc).HasNpc && !view.SawNpcLootThisPhase && !view.CarriesDatapad,
                "no live actor, transfer marker or cargo in player projection");
        }
    }
}
