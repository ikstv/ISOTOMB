using NUnit.Framework;
namespace Isotomb.Tests
{
    public class ExtractionTests
    {
        [Test] public void OffExitCannotExtract() => ExtractionContract.OffExitCannotExtract();
        [Test] public void EmptyExtractionFreezesSector() => ExtractionContract.EmptyExtractionFreezesSector();
        [Test] public void ReturnPreservesHolderAndExploredLayout() => ExtractionContract.ReturnPreservesHolderAndExploredLayout();
        [Test] public void DeliveryUnlocksOnceOnlyAtBase() => ExtractionContract.DeliveryUnlocksOnceOnlyAtBase();
    }
}
