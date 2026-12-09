using System;
using Isotomb.Tests;
using Isotomb.Core;
using Isotomb.Prototype;

if (args.Length == 1 && args[0] == "--snapshot")
{
    var raid = WarehouseFixture.Start();
    var view = raid.GetVisibleView();
    var rows = new string[view.Height];
    var sight = new string[view.Height];
    for (var y = 0; y < view.Height; y++)
    {
        var row = new char[view.Width];
        var shade = new char[view.Width];
        for (var x = 0; x < row.Length; x++)
        {
            var cell = new Cell(x, y);
            var tile = view.At(cell);
            shade[x] = tile.Sight == Sight.Visible ? 'V' : tile.Sight == Sight.Remembered ? 'M' : 'U';
            row[x] = cell.Equals(raid.Player) ? 'S' : tile.HasNpc ? 'N'
                : tile.Layout switch
                {
                    Tile.Wall => '#', Tile.Body => 'B', Tile.Container => 'C',
                    Tile.Exit => 'E', Tile.Radiation => 'R', null => '?', _ => '.'
                };
        }
        rows[y] = new string(row);
        sight[y] = new string(shade);
    }
    Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new
    {
        rows, sight, raid.Ap, raid.Phase, raid.Exposure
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
    RecoveryContract.FogPreservesOnlyLayoutAndHidesUnseenTransfer,
    ExtractionContract.OffExitCannotExtract,
    ExtractionContract.EmptyExtractionFreezesSector,
    ExtractionContract.ReturnPreservesHolderAndExploredLayout,
    ExtractionContract.DeliveryUnlocksOnceOnlyAtBase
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
