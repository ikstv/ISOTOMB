using System;
using System.Collections.Generic;

namespace Isotomb.Core
{
    public sealed class RaidSession
    {
        public const int PhaseBudget = 2;
        static readonly Cell[] Directions = { new Cell(0,-1), new Cell(1,0), new Cell(0,1), new Cell(-1,0) };
        readonly Tile?[,] remembered;
        bool sawNpcLoot;
        public Grid Grid { get; }
        public Cell Player { get; private set; }
        public Cell Npc { get; private set; }
        public Datapad Datapad { get; private set; } = new Datapad(1, Holder.Body);
        public int Ap { get; private set; } = PhaseBudget;
        public int Exposure { get; private set; }
        public int Phase { get; private set; } = 1;
        public bool IsAtBase { get; private set; }
        public bool IsTechnologyAvailable => Datapad.Holder == Holder.Base;

        public RaidSession(Grid grid, IEnumerable<Cell> previousLayout = null)
        {
            Grid = grid ?? throw new ArgumentNullException(nameof(grid));
            Player = grid.Spawn;
            Npc = grid.Npc;
            remembered = new Tile?[grid.Width, grid.Height];
            if (previousLayout != null)
                foreach (var cell in previousLayout)
                    if (grid.Contains(cell)) Remember(cell);
            Observe();
        }

        public bool TryMove(Cell destination)
        {
            if (IsAtBase || Ap == 0 || !Grid.Contains(destination) || destination.Equals(Npc)) return false;
            var tile = Grid.TileAt(destination);
            if (Visibility.Distance(Player, destination) != 1 || tile == Tile.Wall) return false;
            Player = destination;
            Ap--;
            if (tile == Tile.Radiation) Exposure++;
            Observe();
            return true;
        }

        public bool CanInteractWith(Holder source)
        {
            if (IsAtBase || (source != Holder.Body && source != Holder.Npc)) return false;
            var target = source == Holder.Body ? Grid.Body : Npc;
            return Visibility.Distance(Player, target) == 1 && Visibility.CanSee(Grid, Player, target);
        }

        public bool TryTakeDatapadFrom(Holder source)
        {
            if (!CanInteractWith(source) || Datapad.Holder != source) return false;
            Datapad = Datapad.MoveTo(Holder.Player);
            return true;
        }

        public void EndPlayerPhase()
        {
            if (IsAtBase) return;
            sawNpcLoot = false;
            if (Datapad.Holder == Holder.Body && Visibility.CanSee(Grid, Npc, Grid.Body))
            {
                if (Visibility.Distance(Npc, Grid.Body) > 1) Npc = NextNpcStep();
                if (Visibility.Distance(Npc, Grid.Body) == 1)
                {
                    Datapad = Datapad.MoveTo(Holder.Npc);
                    sawNpcLoot = Visibility.CanSee(Grid, Player, Npc) && Visibility.CanSee(Grid, Player, Grid.Body);
                }
            }
            Phase++;
            Ap = PhaseBudget;
            Observe();
        }

        public bool TryExtract()
        {
            if (IsAtBase || Grid.TileAt(Player) != Tile.Exit) return false;
            IsAtBase = true;
            sawNpcLoot = false;
            if (Datapad.Holder == Holder.Player) Datapad = Datapad.MoveTo(Holder.Base);
            return true;
        }

        public bool ReturnToWarehouse()
        {
            if (!IsAtBase || IsTechnologyAvailable) return false;
            IsAtBase = false;
            Player = Grid.Spawn;
            Ap = PhaseBudget;
            Observe();
            return true;
        }

        Cell NextNpcStep()
        {
            var queue = new Queue<(Cell current, Cell first)>();
            var seen = new HashSet<Cell> { Npc };
            queue.Enqueue((Npc, Npc));
            while (queue.Count > 0)
            {
                var (current, first) = queue.Dequeue();
                if (Visibility.Distance(current, Grid.Body) == 1) return first;
                foreach (var offset in Directions)
                {
                    var next = new Cell(current.X + offset.X, current.Y + offset.Y);
                    if (!Grid.Contains(next) || Grid.TileAt(next) == Tile.Wall ||
                        next.Equals(Player) || next.Equals(Grid.Body) || !seen.Add(next)) continue;
                    queue.Enqueue((next, current.Equals(Npc) ? next : first));
                }
            }
            return Npc;
        }

        void Remember(Cell cell)
        {
            var tile = Grid.TileAt(cell);
            remembered[cell.X, cell.Y] = tile == Tile.Body || tile == Tile.Container ? Tile.Floor : tile;
        }

        void Observe()
        {
            for (int y=0; y<Grid.Height; y++)
                for (int x=0; x<Grid.Width; x++)
                {
                    var cell = new Cell(x,y);
                    if (Visibility.CanSee(Grid, Player, cell)) Remember(cell);
                }
        }

        public RaidView GetVisibleView()
        {
            var view = new MapCell[Grid.Width, Grid.Height];
            for (int y=0; y<Grid.Height; y++)
                for (int x=0; x<Grid.Width; x++)
                {
                    var cell = new Cell(x,y);
                    view[x,y] = !IsAtBase && Visibility.CanSee(Grid, Player, cell)
                        ? new MapCell(Sight.Visible, Grid.TileAt(cell), cell.Equals(Npc))
                        : remembered[x,y].HasValue
                            ? new MapCell(Sight.Remembered, remembered[x,y])
                            : new MapCell(Sight.Unseen, null);
                }
            return new RaidView(view, Datapad.Holder == Holder.Player, sawNpcLoot);
        }
    }
}
