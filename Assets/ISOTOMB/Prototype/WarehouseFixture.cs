using Isotomb.Core;

namespace Isotomb.Prototype
{
    public static class WarehouseFixture
    {
        public static Grid Create() => new Grid(
            "#########",
            "#..R..E.#",
            "#.#####.#",
            "#B.C.N..#",
            "#S......#",
            "#########");
    }
}
