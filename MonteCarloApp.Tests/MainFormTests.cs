using NUnit.Framework;

namespace MonteCarloApp.Tests
{
    [TestFixture]
    public class MainFormTests
    {
        private MainForm form;

        [SetUp]
        public void Setup()
        {
            form = new MainForm();
        }

        [Test]
        public void Test_PointInsideCircleAndBelowLine_ReturnsTrue()
        {
            bool result = form.IsPointInSegment(1.0, 0.5);
            Assert.That(result, Is.EqualTo(true));
        }

        [Test]
        public void Test_PointInsideCircleButAboveLine_ReturnsFalse()
        {
            bool result = form.IsPointInSegment(1.0, 1.5);
            Assert.That(result, Is.EqualTo(false));
        }

        [Test]
        public void Test_PointOutsideCircle_ReturnsFalse()
        {
            bool result = form.IsPointInSegment(3.5, 0.0);
            Assert.That(result, Is.EqualTo(false));
        }

        [Test]
        public void Test_PointOnCircleBoundary_ReturnsTrue()
        {
            bool result = form.IsPointInSegment(3.0, 0.0);
            Assert.That(result, Is.EqualTo(true));
        }

        [Test]
        public void Test_PointOnLineBoundary_ReturnsTrue()
        {
            bool result = form.IsPointInSegment(1.0, 1.0);
            Assert.That(result, Is.EqualTo(true));
        }
    }
}