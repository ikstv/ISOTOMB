using Isotomb.Core;

namespace Isotomb.Prototype
{
    public static class WarehouseFixture
    {
        public static RaidSession Start() => new RaidSession(Create(), new[] {
            new Cell(1,4), new Cell(1,3), new Cell(1,2), new Cell(1,1),
            new Cell(2,1), new Cell(3,1), new Cell(4,1)
        });

        public static Grid Create() => new Grid(
            "#########",
            "#..R..E.#",
            "#.#####.#",
            "#B.C.N..#",
            "#S......#",
            "#########");
    }
}
