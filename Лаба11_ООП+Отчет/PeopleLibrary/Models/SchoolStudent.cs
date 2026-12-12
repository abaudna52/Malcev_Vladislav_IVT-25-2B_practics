namespace PeopleLibrary.Models;

public class SchoolStudent : Person
{
    private int schoolClass;
    private string schoolName;

    public int SchoolClass
    {
        get => schoolClass;
        set => schoolClass = value is >= 1 and <= 11 ? value : 1;
    }

    public string SchoolName
    {
        get => schoolName;
        set => schoolName = string.IsNullOrWhiteSpace(value)
            ? "Неизвестная школа"
            : value.Trim();
    }

    public SchoolStudent() : base()
    {
        SchoolClass = 1;
        SchoolName = "Неизвестная школа";
    }

    public SchoolStudent(
        string name,
        int age,
        string gender,
        int schoolClass,
        string schoolName) : base(name, age, gender)
    {
        SchoolClass = schoolClass;
        SchoolName = schoolName;
    }

    public SchoolStudent(SchoolStudent other) : base(other)
    {
        ArgumentNullException.ThrowIfNull(other);

        SchoolClass = other.SchoolClass;
        SchoolName = other.SchoolName;
    }

    public override void Show()
    {
        base.Show();
        Console.WriteLine($"Класс: {SchoolClass}, школа: {SchoolName}");
    }

    public override void Init()
    {
        base.Init();

        Console.Write("Введите класс (1–11): ");
        if (int.TryParse(Console.ReadLine(), out int classValue))
        {
            SchoolClass = classValue;
        }

        Console.Write("Введите название школы: ");
        SchoolName = Console.ReadLine();
    }

    public override void RandomInit()
    {
        base.RandomInit();

        Age = Random.Next(7, 18);
        SchoolClass = Random.Next(1, 12);
        SchoolName = $"Школа №{Random.Next(1, 30)}";
    }

    public override bool Equals(object obj)
    {
        if (obj is not SchoolStudent other)
        {
            return false;
        }

        return base.Equals(obj)
            && SchoolClass == other.SchoolClass
            && SchoolName == other.SchoolName;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), SchoolClass, SchoolName);
    }

    public override object Clone()
    {
        return new SchoolStudent(this);
    }

    public override string ToString()
    {
        return $"{base.ToString()}, класс {SchoolClass}, {SchoolName}";
    }
}
