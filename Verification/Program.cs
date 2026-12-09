using System;
using Isotomb.Tests;
using Isotomb.Core;
using Isotomb.Prototype;

if (args.Length == 1 && args[0] == "--snapshot")
{
    var raid = new RaidSession(WarehouseFixture.Create());
    var rows = new string[raid.Grid.Height];
    for (var y = 0; y < raid.Grid.Height; y++)
    {
        var row = new char[raid.Grid.Width];
        for (var x = 0; x < row.Length; x++)
        {
            var cell = new Cell(x, y);
            row[x] = cell.Equals(raid.Player) ? 'S' : cell.Equals(raid.Npc) ? 'N'
                : raid.Grid.TileAt(cell) switch
                {
                    Tile.Wall => '#', Tile.Body => 'B', Tile.Container => 'C',
                    Tile.Exit => 'E', Tile.Radiation => 'R', _ => '.'
                };
        }
        rows[y] = new string(row);
    }
    Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new
    {
        rows, raid.Ap, raid.Phase, raid.Exposure
    }));
    return 0;
}

var checks = new Action[]
{
    GridContract.RejectsDiagonalWallAndOccupiedWithoutSpendingAp,
    GridContract.BudgetResetsAfterNpcPhase,
    GridContract.BothRoutesReachExitAndOnlyShortRouteCrossesRadiation,
    RecoveryContract.PlayerFirstPreservesSingleDatapad,
    RecoveryContract.NpcFirstActsOnlyInNpcPhaseAndReturnsSameItem,
    RecoveryContract.SearchRespectsReachAndCostsNoApOrTime,
    RecoveryContract.FogPreservesOnlyLayoutAndHidesUnseenTransfer
};
int failures = 0;
foreach (var check in checks)
{
    try { check(); Console.WriteLine($"PASS {check.Method.Name}"); }
    catch (Exception exception)
    {
        failures++;
        Console.Error.WriteLine($"FAIL {check.Method.Name}: {exception.Message}");
    }
}
Console.WriteLine($"{checks.Length - failures}/{checks.Length} checks passed");
return failures == 0 ? 0 : 1;
