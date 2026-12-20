using NUnit.Framework;
using App;

namespace App.Tests
{
    [TestFixture]
    public class SequentialSearchTests
    {
        // ---------- Поиск: позитивные ----------

        [Test]
        public void Search_FirstElement_ReturnsZero()
        {
            double[] array = { 10, 20, 30 };
            Assert.That(Program.SequentialSearch(array, 10), Is.EqualTo(0));
        }

        [Test]
        public void Search_MiddleElement_ReturnsOne()
        {
            double[] array = { 10, 20, 30 };
            Assert.That(Program.SequentialSearch(array, 20), Is.EqualTo(1));
        }

        [Test]
        public void Search_LastElement_ReturnsTwo()
        {
            double[] array = { 10, 20, 30 };
            Assert.That(Program.SequentialSearch(array, 30), Is.EqualTo(2));
        }

        [Test]
        public void Search_DuplicateElement_ReturnsFirstIndex()
        {
            double[] array = { 5, 10, 5, 20 };
            Assert.That(Program.SequentialSearch(array, 5), Is.EqualTo(0));
        }

        [Test]
        public void Search_NegativeElement_ReturnsCorrectIndex()
        {
            double[] array = { -10, -20, -30 };
            Assert.That(Program.SequentialSearch(array, -20), Is.EqualTo(1));
        }

        [Test]
        public void Search_BoundaryValues_Found()
        {
            double[] array = { -10000, 0, 10000 };
            Assert.That(Program.SequentialSearch(array, -10000), Is.EqualTo(0));
            Assert.That(Program.SequentialSearch(array, 10000), Is.EqualTo(2));
        }

        [Test]
        public void Search_FractionalValues_Found()
        {
            double[] array = { 3.5, -2, 7.25, 0, 12 };
            Assert.That(Program.SequentialSearch(array, 7.25), Is.EqualTo(2));
        }

        [Test]
        public void Search_EmptyArray_ReturnsMinusOne()
        {
            double[] array = { };
            Assert.That(Program.SequentialSearch(array, 1), Is.EqualTo(-1));
        }

        // ---------- Поиск: негативные ----------

        [Test]
        public void Search_MissingElement_ReturnsMinusOne()
        {
            double[] array = { 10, 20, 30 };
            Assert.That(Program.SequentialSearch(array, 40), Is.EqualTo(-1));
        }

        [Test]
        public void Search_MissingFractional_ReturnsMinusOne()
        {
            double[] array = { 3.5, -2, 7.25, 0, 12 };
            Assert.That(Program.SequentialSearch(array, 9999), Is.EqualTo(-1));
        }

        // ---------- Валидация n ----------

        [Test]
        public void ValidateN_Minimum_ReturnsTrue()
        {
            Assert.That(Program.ValidateN(1), Is.True);
        }

        [Test]
        public void ValidateN_Maximum_ReturnsTrue()
        {
            Assert.That(Program.ValidateN(1000), Is.True);
        }

        [Test]
        public void ValidateN_Zero_ReturnsFalse()
        {
            Assert.That(Program.ValidateN(0), Is.False);
        }

        [Test]
        public void ValidateN_TooLarge_ReturnsFalse()
        {
            Assert.That(Program.ValidateN(1001), Is.False);
        }

        [Test]
        public void ValidateN_Negative_ReturnsFalse()
        {
            Assert.That(Program.ValidateN(-5), Is.False);
        }

        // ---------- Валидация элементов и ключа ----------

        [Test]
        public void ValidateValue_Minimum_ReturnsTrue()
        {
            Assert.That(Program.ValidateValue(-10000), Is.True);
        }

        [Test]
        public void ValidateValue_Maximum_ReturnsTrue()
        {
            Assert.That(Program.ValidateValue(10000), Is.True);
        }

        [Test]
        public void ValidateValue_Zero_ReturnsTrue()
        {
            Assert.That(Program.ValidateValue(0), Is.True);
        }

        [Test]
        public void ValidateValue_TooSmall_ReturnsFalse()
        {
            Assert.That(Program.ValidateValue(-10001), Is.False);
        }

        [Test]
        public void ValidateValue_TooLarge_ReturnsFalse()
        {
            Assert.That(Program.ValidateValue(10001), Is.False);
        }

        [Test]
        public void ValidateValue_NaN_ReturnsFalse()
        {
            Assert.That(Program.ValidateValue(double.NaN), Is.False);
        }

        [Test]
        public void ValidateValue_Infinity_ReturnsFalse()
        {
            Assert.That(Program.ValidateValue(double.PositiveInfinity), Is.False);
            Assert.That(Program.ValidateValue(double.NegativeInfinity), Is.False);
        }
    }
}