using NUnit.Framework;
using StudentGrades;

namespace StudentGrades.Tests;

[TestFixture]
public class GradeServiceTests
{
    // Примерен тест: служи само за проверка на настройката.
    [Test]
    public void IsPassing_AverageFour_ReturnsTrue()
    {
        var service = new GradeService();

        bool result = service.IsPassing(4.0);

        Assert.That(result, Is.True);
    }

    // Добавете тук своите тестове за четирите метода.
    // Използвайте [Test], [TestCase], Assert.That и Assert.Throws.

    private GradeService service = new GradeService();

    //1
    [TestCase(new int[] { 2, 3, 6 }, 11.0 / 3.0)]
    [TestCase(new int[] { 4, 4, 4 }, 4.0)]
    public void CalculateAverage_Test(int[] grades, double expected)
    {
        double result = service.CalculateAverage(grades);

        Assert.That(result, Is.EqualTo(expected).Within(0.001));
    }

    //2
    [TestCase(2.99, false)]
    [TestCase(3.00, true)]
    [TestCase(3.01, true)]
    public void IsPassing_Test(double average, bool expected)
    {
        bool result = service.IsPassing(average);

        Assert.That(result, Is.EqualTo(expected));
    }

    //3
    [TestCase(new int[] { 3, 5, 6 }, 6)]
    [TestCase(new int[] { 6, 4, 3 }, 6)]
    [TestCase(new int[] { 4 }, 4)]
    public void GetHighestGrade_Test(int[] grades, int expected)
    {
        int result = service.GetHighestGrade(grades);

        Assert.That(result, Is.EqualTo(expected));
    }

    //4
    [TestCase(new int[] { 6, 4, 5, 6 }, 2)]
    [TestCase(new int[] { 5, 5 }, 0)]
    [TestCase(new int[] { 2, 3, 4 }, 0)]
    public void CountExcellent_Test(int[] grades, int expected)
    {
        int result = service.CountExcellent(grades);

        Assert.That(result, Is.EqualTo(expected));
    }

    //dopulnitelno
    [Test]
    public void CalculateAverage_Null()
    {
        Assert.Throws<ArgumentNullException>(() => service.CalculateAverage(null));
    }

    [Test]
    public void CalculateAverage_Empty()
    {
        Assert.Throws<ArgumentException>(() => service.CalculateAverage(new int[0]));
    }

    [Test]
    public void GetHighestGrade_Null()
    {
        Assert.Throws<ArgumentNullException>(() => service.GetHighestGrade(null));
    }

    [Test]
    public void GetHighestGrade_Empty()
    {
        Assert.Throws<ArgumentException>(() => service.GetHighestGrade(new int[0]));
    }

    [Test]
    public void CountExcellent_Null()
    {
        Assert.Throws<ArgumentNullException>(() => service.CountExcellent(null));
    }

    [Test]
    public void CountExcellent_Empty()
    {
        Assert.That(service.CountExcellent(new int[0]), Is.EqualTo(0));
    }
}
