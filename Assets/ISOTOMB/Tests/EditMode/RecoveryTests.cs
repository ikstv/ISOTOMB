using NUnit.Framework;
namespace Isotomb.Tests
{
    public class RecoveryTests
    {
        [Test] public void PlayerFirstPreservesSingleDatapad() => RecoveryContract.PlayerFirstPreservesSingleDatapad();
        [Test] public void NpcFirstActsOnlyInNpcPhaseAndReturnsSameItem() => RecoveryContract.NpcFirstActsOnlyInNpcPhaseAndReturnsSameItem();
        [Test] public void SearchRespectsReachAndCostsNoApOrTime() => RecoveryContract.SearchRespectsReachAndCostsNoApOrTime();
        [Test] public void FogPreservesOnlyLayoutAndHidesUnseenTransfer() => RecoveryContract.FogPreservesOnlyLayoutAndHidesUnseenTransfer();
    }
}
