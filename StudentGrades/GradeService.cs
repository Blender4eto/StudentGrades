namespace StudentGrades;

public class GradeService
{
    public double CalculateAverage(int[] grades)
    {
        if (grades == null) throw new ArgumentNullException(nameof(grades));
        if (grades.Length == 0) throw new ArgumentException();

        int sum = 0;
        foreach (int grade in grades)
        {
            sum += grade;
        }
        return (double)sum / grades.Length;
    }

    public bool IsPassing(double average)
    {
        return average >= 3.0;
    }

    public int GetHighestGrade(int[] grades)
    {
        if (grades == null) throw new ArgumentNullException(nameof(grades));
        if (grades.Length == 0) throw new ArgumentException();

        int max = grades[0];
        for (int i = 1; i < grades.Length; i++)
        {
            if (grades[i] > max) max = grades[i];
        }
        return max;
    }

    public int CountExcellent(int[] grades)
    {
        if (grades == null) throw new ArgumentNullException(nameof(grades));

        int count = 0;
        foreach (int grade in grades)
        {
            if (grade == 6) count++;
        }
        return count;
    }
}
