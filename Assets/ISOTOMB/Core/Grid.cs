using System;

namespace Isotomb.Core
{
    public enum Tile { Floor, Wall, Radiation, Exit, Body, Container }

    public readonly struct Cell : IEquatable<Cell>
    {
        public int X { get; }
        public int Y { get; }
        public Cell(int x, int y) { X = x; Y = y; }
        public bool Equals(Cell other) => X == other.X && Y == other.Y;
        public override bool Equals(object other) => other is Cell cell && Equals(cell);
        public override int GetHashCode() => unchecked((X * 397) ^ Y);
    }

    public sealed class Grid
    {
        readonly Tile[,] tiles;
        public int Width => tiles.GetLength(0);
        public int Height => tiles.GetLength(1);
        public Cell Spawn { get; }
        public Cell Npc { get; }
        public Cell Body { get; }

        public Grid(params string[] rows)
        {
            if (rows == null || rows.Length == 0 || string.IsNullOrEmpty(rows[0]))
                throw new ArgumentException("The warehouse needs a nonempty grid.", nameof(rows));

            tiles = new Tile[rows[0].Length, rows.Length];
            bool hasSpawn = false, hasNpc = false, hasBody = false;
            int exits = 0;
            for (int y = 0; y < Height; y++)
            {
                if (rows[y] == null || rows[y].Length != Width)
                    throw new ArgumentException("The warehouse grid must be rectangular.", nameof(rows));
                for (int x = 0; x < Width; x++)
                {
                    switch (rows[y][x])
                    {
                        case '#': tiles[x, y] = Tile.Wall; break;
                        case '.': tiles[x, y] = Tile.Floor; break;
                        case 'R': tiles[x, y] = Tile.Radiation; break;
                        case 'B' when !hasBody: tiles[x, y] = Tile.Body; Body = new Cell(x, y); hasBody = true; break;
                        case 'C': tiles[x, y] = Tile.Container; break;
                        case 'E': tiles[x, y] = Tile.Exit; exits++; break;
                        case 'S' when !hasSpawn: Spawn = new Cell(x, y); hasSpawn = true; break;
                        case 'N' when !hasNpc: Npc = new Cell(x, y); hasNpc = true; break;
                        default: throw new ArgumentException("Unexpected or duplicate warehouse marker.", nameof(rows));
                    }
                }
            }

            if (!hasSpawn || !hasNpc || !hasBody || exits != 1)
                throw new ArgumentException("Expected one spawn, one NPC, one body and one exit.", nameof(rows));
        }

        public bool Contains(Cell cell) => cell.X >= 0 && cell.X < Width && cell.Y >= 0 && cell.Y < Height;
        public Tile TileAt(Cell cell) => Contains(cell) ? tiles[cell.X, cell.Y] : Tile.Wall;
    }
}
