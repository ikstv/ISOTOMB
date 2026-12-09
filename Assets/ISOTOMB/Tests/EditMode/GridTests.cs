using NUnit.Framework;

namespace Isotomb.Tests
{
    public class GridTests
    {
        [Test] public void RejectsDiagonalWallAndOccupiedWithoutSpendingAp() =>
            GridContract.RejectsDiagonalWallAndOccupiedWithoutSpendingAp();
        [Test] public void BudgetResetsAfterNpcPhase() => GridContract.BudgetResetsAfterNpcPhase();
        [Test] public void BothRoutesReachExitAndOnlyShortRouteCrossesRadiation() =>
            GridContract.BothRoutesReachExitAndOnlyShortRouteCrossesRadiation();
    }
}
