using System;
using Isotomb.Core;
using Isotomb.Prototype;

namespace Isotomb.Tests
{
    public static class ExtractionContract
    {
        static Cell At(int x, int y) => new Cell(x, y);
        static readonly Cell[] ShortRoute = {
            At(1,3), At(1,2), At(1,1), At(2,1), At(3,1), At(4,1), At(5,1), At(6,1)
        };
        static void Check(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }

        public static void OffExitCannotExtract()
        {
            var raid = WarehouseFixture.Start();
            Check(!raid.TryExtract() && !raid.IsAtBase && !raid.ReturnToWarehouse(), "stay in raid away from exit");
            Check(raid.Datapad.Holder == Holder.Body && !raid.IsTechnologyAvailable, "no state change");
        }

        public static void EmptyExtractionFreezesSector()
        {
            var raid = WarehouseFixture.Start();
            Walk(raid, ShortRoute);
            int phase = raid.Phase;
            var npc = raid.Npc;
            Check(raid.Ap == 0 && raid.TryExtract(), "extraction is explicit, immediate and free");
            Check(raid.IsAtBase && !raid.IsTechnologyAvailable && raid.Datapad.Holder == Holder.Npc,
                "an empty exit does not deliver or reset the item");
            raid.EndPlayerPhase();
            Check(!raid.TryMove(At(5,1)) && !raid.TryTakeDatapadFrom(Holder.Npc) && !raid.TryExtract(),
                "no raid actions while at base");
            Check(raid.Phase == phase && raid.Npc.Equals(npc) && !raid.GetVisibleView().At(npc).HasNpc,
                "world stays frozen and no live occupant view at base");
        }

        public static void ReturnPreservesHolderAndExploredLayout()
        {
            var raid = WarehouseFixture.Start();
            var originalId = raid.Datapad.Id;
            Walk(raid, ShortRoute);
            int phase = raid.Phase;
            var npc = raid.Npc;
            Check(raid.TryExtract() && raid.ReturnToWarehouse(), "can return after withdrawing");
            Check(raid.Player.Equals(At(1,4)) && raid.Ap == 2 && raid.Phase == phase, "spawn resets without time passing");
            Check(raid.Npc.Equals(npc) && raid.Datapad.Holder == Holder.Npc && raid.Datapad.Id == originalId,
                "the same NPC still has the same item");
            var remembered = raid.GetVisibleView().At(At(6,1));
            Check(remembered.Sight == Sight.Remembered && remembered.Layout == Tile.Exit,
                "explored exit is remembered on return");
            Check(!raid.TryTakeDatapadFrom(Holder.Body), "body remains empty");
            Check(raid.TryMove(At(2,4)) && raid.TryTakeDatapadFrom(Holder.Npc), "can recover after returning");
            Check(!raid.IsTechnologyAvailable, "recovery alone still not delivery");
            Walk(raid, new[] {At(1,4), At(1,3), At(1,2), At(1,1), At(2,1), At(3,1), At(4,1), At(5,1), At(6,1)});
            Check(raid.TryExtract() && raid.IsTechnologyAvailable && raid.Datapad.Id == originalId,
                "NPC-first path really delivers the same item");
        }

        public static void DeliveryUnlocksOnceOnlyAtBase()
        {
            var raid = WarehouseFixture.Start();
            int id = raid.Datapad.Id;
            Check(raid.TryTakeDatapadFrom(Holder.Body), "recover from body first");
            Check(!raid.IsTechnologyAvailable, "picking up must not unlock");
            Walk(raid, ShortRoute);
            Check(!raid.IsTechnologyAvailable, "standing on the exit must not unlock");
            Check(raid.TryExtract() && raid.IsAtBase && raid.IsTechnologyAvailable, "carry the item to base once");
            Check(raid.Datapad.Holder == Holder.Base && raid.Datapad.Id == id && !raid.GetVisibleView().CarriesDatapad,
                "the single item now belongs to base");
            Check(!raid.TryExtract() && !raid.ReturnToWarehouse(), "no repeat delivery or reset");
        }

        static void Walk(RaidSession raid, Cell[] steps)
        {
            foreach (var target in steps)
            {
                if (raid.Ap == 0) raid.EndPlayerPhase();
                Check(raid.TryMove(target), "fixture path traversable");
            }
        }
    }
}
