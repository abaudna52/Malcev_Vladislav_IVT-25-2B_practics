namespace PeopleLibrary.Models;

public class PartTimeStudent : Student
{
    private string workplace;
    private int workExperience;

    public string Workplace
    {
        get => workplace;
        set => workplace = string.IsNullOrWhiteSpace(value)
            ? "Неизвестно"
            : value.Trim();
    }

    public int WorkExperience
    {
        get => workExperience;
        set => workExperience = value >= 0 ? value : 0;
    }

    public PartTimeStudent() : base()
    {
        Workplace = "Неизвестно";
        WorkExperience = 0;
    }

    public PartTimeStudent(
        string name,
        int age,
        string gender,
        int course,
        double averageGrade,
        string workplace,
        int workExperience) :
        base(name, age, gender, course, averageGrade)
    {
        Workplace = workplace;
        WorkExperience = workExperience;
    }

    public PartTimeStudent(PartTimeStudent other) : base(other)
    {
        ArgumentNullException.ThrowIfNull(other);

        Workplace = other.Workplace;
        WorkExperience = other.WorkExperience;
    }

    public override void Show()
    {
        base.Show();
        Console.WriteLine(
            $"Место работы: {Workplace}, стаж: {WorkExperience} лет");
    }

    public override void Init()
    {
        base.Init();

        Console.Write("Введите место работы: ");
        Workplace = Console.ReadLine();

        Console.Write("Введите стаж работы (лет): ");
        if (int.TryParse(Console.ReadLine(), out int experience))
        {
            WorkExperience = experience;
        }
    }

    public override void RandomInit()
    {
        base.RandomInit();

        Workplace = $"Компания №{Random.Next(1, 20)}";
        WorkExperience = Random.Next(0, 15);
    }

    public override bool Equals(object obj)
    {
        if (obj is not PartTimeStudent other)
        {
            return false;
        }

        return base.Equals(obj)
            && Workplace == other.Workplace
            && WorkExperience == other.WorkExperience;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            base.GetHashCode(),
            Workplace,
            WorkExperience);
    }

    public override object Clone()
    {
        return new PartTimeStudent(this);
    }

    public override string ToString()
    {
        return $"{base.ToString()}, место работы {Workplace}, стаж {WorkExperience}";
    }
}
