using NUnit.Framework;
using UnityEngine;

namespace RopeMonster.Menu.Tests
{
    public class PortraitDisplayTests
    {
        [TestCase(1080, 513, 912)]
        [TestCase(1440, 540, 960)]
        [TestCase(2160, 540, 960)]
        [TestCase(768, 360, 640)]
        public void WindowSize_FitsTheMonitorInPortrait(int monitorHeight, int expectedWidth, int expectedHeight)
        {
            Assert.That(PortraitDisplay.WindowSize(monitorHeight), Is.EqualTo(new Vector2Int(expectedWidth, expectedHeight)));
        }

        [TestCase(720)]
        [TestCase(1080)]
        [TestCase(1600)]
        [TestCase(100)]
        public void WindowSize_IsAlwaysExactly9By16(int monitorHeight)
        {
            Vector2Int size = PortraitDisplay.WindowSize(monitorHeight);

            Assert.That(size.x * 16, Is.EqualTo(size.y * 9));
            Assert.That(size.y, Is.LessThanOrEqualTo(PortraitDisplay.MaxWindowHeight));
            Assert.That(size.y, Is.GreaterThanOrEqualTo(320));
        }
    }
}
