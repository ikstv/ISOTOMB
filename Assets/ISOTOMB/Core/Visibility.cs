using System;

namespace Isotomb.Core
{
    public enum Sight { Unseen, Remembered, Visible }

    public readonly struct MapCell
    {
        public Sight Sight { get; }
        public Tile? Layout { get; }
        public bool HasNpc { get; }
        internal MapCell(Sight sight, Tile? layout, bool hasNpc = false)
        { Sight = sight; Layout = layout; HasNpc = hasNpc; }
    }

    public sealed class RaidView
    {
        readonly MapCell[,] cells;
        public int Width => cells.GetLength(0);
        public int Height => cells.GetLength(1);
        public bool CarriesDatapad { get; }
        public bool SawNpcLootThisPhase { get; }
        internal RaidView(MapCell[,] cells, bool carries, bool sawNpcLoot)
        { this.cells = cells; CarriesDatapad = carries; SawNpcLootThisPhase = sawNpcLoot; }
        public MapCell At(Cell cell) => cells[cell.X, cell.Y];
    }

    internal static class Visibility
    {
        internal const int FixtureRange = 4;
        internal static int Distance(Cell a, Cell b) => Math.Abs(a.X-b.X) + Math.Abs(a.Y-b.Y);
        internal static bool CanSee(Grid grid, Cell from, Cell to)
        {
            if (!grid.Contains(to) || Distance(from, to) > FixtureRange) return false;
            int x = from.X, y = from.Y;
            int dx = Math.Abs(to.X-x), dy = -Math.Abs(to.Y-y);
            int sx = Math.Sign(to.X-x), sy = Math.Sign(to.Y-y), error = dx+dy;
            while (x != to.X || y != to.Y)
            {
                int twice = error*2;
                bool moveX = twice >= dy, moveY = twice <= dx;
                if (moveX && moveY &&
                    grid.TileAt(new Cell(x+sx,y)) == Tile.Wall &&
                    grid.TileAt(new Cell(x,y+sy)) == Tile.Wall) return false;
                if (moveX) { error += dy; x += sx; }
                if (moveY) { error += dx; y += sy; }
                if ((x != to.X || y != to.Y) && grid.TileAt(new Cell(x,y)) == Tile.Wall)
                    return false;
            }
            return true;
        }
    }
}
