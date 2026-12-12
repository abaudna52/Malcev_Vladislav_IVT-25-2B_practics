namespace PeopleLibrary.Models;

public class Student : Person
{
    protected int course;
    protected double averageGrade;
    protected List<string> subjects;

    public int Course
    {
        get => course;
        set => course = value is >= 1 and <= 6 ? value : 1;
    }

    public double AverageGrade
    {
        get => averageGrade;
        set => averageGrade = value is >= 2 and <= 5 ? value : 2;
    }

    public List<string> Subjects => subjects;

    public Student() : base()
    {
        Course = 1;
        AverageGrade = 2;
        subjects = new List<string>();
    }

    public Student(
        string name,
        int age,
        string gender,
        int course,
        double averageGrade) : base(name, age, gender)
    {
        Course = course;
        AverageGrade = averageGrade;
        subjects = new List<string>();
    }

    public Student(Student other) : base(other)
    {
        ArgumentNullException.ThrowIfNull(other);

        Course = other.Course;
        AverageGrade = other.AverageGrade;
        subjects = new List<string>(other.subjects);
    }

    public override void Show()
    {
        base.Show();
        Console.WriteLine($"Курс: {Course}, средний балл: {AverageGrade}");
        Console.WriteLine($"Предметы: {string.Join(", ", Subjects)}");
    }

    public override void Init()
    {
        base.Init();

        Console.Write("Введите курс (1–6): ");
        if (int.TryParse(Console.ReadLine(), out int courseValue))
        {
            Course = courseValue;
        }

        Console.Write("Введите средний балл (2–5): ");
        if (double.TryParse(Console.ReadLine(), out double gradeValue))
        {
            AverageGrade = gradeValue;
        }

        Console.Write("Введите предметы через запятую: ");
        string input = Console.ReadLine();
        subjects = string.IsNullOrWhiteSpace(input)
            ? new List<string>()
            : input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(subject => subject.Trim())
                .ToList();
    }

    public override void RandomInit()
    {
        base.RandomInit();

        Course = Random.Next(1, 7);
        AverageGrade = Random.Next(2, 6);
        subjects = new List<string> { "Математика", "Программирование", "Физика" };
    }

    public override bool Equals(object obj)
    {
        if (obj is not Student other || GetType() != other.GetType())
        {
            return false;
        }

        return base.Equals(obj)
            && Course == other.Course
            && AverageGrade.Equals(other.AverageGrade)
            && Subjects.SequenceEqual(other.Subjects);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            base.GetHashCode(),
            Course,
            AverageGrade,
            string.Join("|", Subjects));
    }

    public override object Clone()
    {
        Student clone = (Student)base.Clone();
        clone.subjects = new List<string>(subjects);
        return clone;
    }

    public override string ToString()
    {
        return $"{base.ToString()}, курс {Course}, балл {AverageGrade}";
    }
}
