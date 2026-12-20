using NUnit.Framework;
using laba1;

namespace Lab1.Tests
{
    [TestFixture]
    public class SequentialSearchTests
    {
        [Test] public void Search_FirstElement_ReturnsZero() { double[] a = { 10, 20, 30 }; Assert.That(SearchApp.SequentialSearch(a, 10), Is.EqualTo(0)); }
        [Test] public void Search_MiddleElement_ReturnsOne() { double[] a = { 10, 20, 30 }; Assert.That(SearchApp.SequentialSearch(a, 20), Is.EqualTo(1)); }
        [Test] public void Search_LastElement_ReturnsTwo() { double[] a = { 10, 20, 30 }; Assert.That(SearchApp.SequentialSearch(a, 30), Is.EqualTo(2)); }
        [Test] public void Search_MissingElement_ReturnsMinusOne() { double[] a = { 10, 20, 30 }; Assert.That(SearchApp.SequentialSearch(a, 40), Is.EqualTo(-1)); }
        [Test] public void Search_DuplicateElement_ReturnsFirstIndex() { double[] a = { 5, 10, 5, 20 }; Assert.That(SearchApp.SequentialSearch(a, 5), Is.EqualTo(0)); }
        [Test] public void Search_NegativeElement_ReturnsCorrectIndex() { double[] a = { -10, -20, -30 }; Assert.That(SearchApp.SequentialSearch(a, -20), Is.EqualTo(1)); }
        [Test] public void Search_BoundaryValues_Found() { double[] a = { -10000, 0, 10000 }; Assert.That(SearchApp.SequentialSearch(a, -10000), Is.EqualTo(0)); Assert.That(SearchApp.SequentialSearch(a, 10000), Is.EqualTo(2)); }
        [Test] public void Search_FractionalValues_Found() { double[] a = { 3.5, -2, 7.25, 0, 12 }; Assert.That(SearchApp.SequentialSearch(a, 7.25), Is.EqualTo(2)); }
        [Test] public void Search_EmptyArray_ReturnsMinusOne() { double[] a = { }; Assert.That(SearchApp.SequentialSearch(a, 1), Is.EqualTo(-1)); }

        [Test] public void ValidateN_Minimum_ReturnsTrue() { Assert.That(SearchApp.ValidateN(1), Is.True); }
        [Test] public void ValidateN_Maximum_ReturnsTrue() { Assert.That(SearchApp.ValidateN(1000), Is.True); }
        [Test] public void ValidateN_Zero_ReturnsFalse() { Assert.That(SearchApp.ValidateN(0), Is.False); }
        [Test] public void ValidateN_TooLarge_ReturnsFalse() { Assert.That(SearchApp.ValidateN(1001), Is.False); }
        [Test] public void ValidateN_Negative_ReturnsFalse() { Assert.That(SearchApp.ValidateN(-5), Is.False); }

        [Test] public void ValidateValue_Minimum_ReturnsTrue() { Assert.That(SearchApp.ValidateValue(-10000), Is.True); }
        [Test] public void ValidateValue_Maximum_ReturnsTrue() { Assert.That(SearchApp.ValidateValue(10000), Is.True); }
        [Test] public void ValidateValue_TooSmall_ReturnsFalse() { Assert.That(SearchApp.ValidateValue(-10001), Is.False); }
        [Test] public void ValidateValue_TooLarge_ReturnsFalse() { Assert.That(SearchApp.ValidateValue(10001), Is.False); }
        [Test] public void ValidateValue_NaN_ReturnsFalse() { Assert.That(SearchApp.ValidateValue(double.NaN), Is.False); }
        [Test] public void ValidateValue_Infinity_ReturnsFalse() { Assert.That(SearchApp.ValidateValue(double.PositiveInfinity), Is.False); Assert.That(SearchApp.ValidateValue(double.NegativeInfinity), Is.False); }
    }
}