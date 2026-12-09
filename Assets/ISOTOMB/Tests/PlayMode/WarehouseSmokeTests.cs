using System.Collections;
using Isotomb.Prototype;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Isotomb.Tests
{
    public class WarehouseSmokeTests
    {
        [UnityTest]
        public IEnumerator WarehouseSceneCanExtractEmptyAndReturn()
        {
            yield return SceneManager.LoadSceneAsync("Warehouse", LoadSceneMode.Single);
            var controller = Object.FindFirstObjectByType<WarehouseController>();
            Assert.That(controller, Is.Not.Null);
            Assert.That(controller.RequestExtraction(), Is.False);
            for (int i = 0; i < 8; i++)
            {
                if (i > 0 && i % 2 == 0) controller.EndPhase();
                Assert.That(controller.RequestMove(i < 3 ? 0 : 1, i < 3 ? -1 : 0), Is.True);
            }

            Assert.That(controller.RequestExtraction(), Is.True);
            Assert.That(controller.IsAtBase, Is.True);
            Assert.That(controller.RequestReturn(), Is.True);
            Assert.That(controller.IsAtBase, Is.False);
            Assert.That(controller.RequestMove(0, -1), Is.True);
        }
    }
}
