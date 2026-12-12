using PeopleLibrary.Interfaces;

namespace PeopleLibrary.Models;

public class Person : IInit, IComparable<Person>, ICloneable
{
    protected static readonly Random Random = new();

    protected string name;
    protected int age;
    protected string gender;

    public string Name
    {
        get => name;
        set => name = string.IsNullOrWhiteSpace(value) ? "Неизвестно" : value.Trim();
    }

    public int Age
    {
        get => age;
        set => age = value is > 0 and <= 120 ? value : 1;
    }

    public string Gender
    {
        get => gender;
        set => gender = value is "Мужской" or "Женский" ? value : "Мужской";
    }

    public Person()
    {
        Name = "Неизвестно";
        Age = 1;
        Gender = "Мужской";
    }

    public Person(string name, int age, string gender)
    {
        Name = name;
        Age = age;
        Gender = gender;
    }

    public Person(Person other)
    {
        ArgumentNullException.ThrowIfNull(other);

        Name = other.Name;
        Age = other.Age;
        Gender = other.Gender;
    }

    public void ShowBase()
    {
        Console.WriteLine($"Имя: {Name}, возраст: {Age}, пол: {Gender}");
    }

    public virtual void Show()
    {
        Console.WriteLine($"Имя: {Name}, возраст: {Age}, пол: {Gender}");
    }

    public virtual void Init()
    {
        Console.Write("Введите имя: ");
        Name = Console.ReadLine();

        Console.Write("Введите возраст: ");
        if (int.TryParse(Console.ReadLine(), out int ageValue))
        {
            Age = ageValue;
        }

        Console.Write("Введите пол (Мужской/Женский): ");
        Gender = Console.ReadLine();
    }

    public virtual void RandomInit()
    {
        string[] names = { "Иван", "Пётр", "Анна", "Мария", "Алексей" };

        Name = names[Random.Next(names.Length)];
        Age = Random.Next(16, 60);
        Gender = Random.Next(2) == 0 ? "Мужской" : "Женский";
    }

    public override bool Equals(object obj)
    {
        if (obj is not Person other || GetType() != other.GetType())
        {
            return false;
        }

        return Name == other.Name
            && Age == other.Age
            && Gender == other.Gender;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Age, Gender);
    }

    public int CompareTo(Person other)
    {
        if (other is null)
        {
            return 1;
        }

        int nameComparison = string.Compare(
            Name,
            other.Name,
            StringComparison.OrdinalIgnoreCase);

        return nameComparison != 0 ? nameComparison : Age.CompareTo(other.Age);
    }

    public Person ShallowCopy()
    {
        return (Person)MemberwiseClone();
    }

    public virtual object Clone()
    {
        return MemberwiseClone();
    }

    public override string ToString()
    {
        return $"{Name}, {Age}, {Gender}";
    }
}
