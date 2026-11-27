using PeopleLibrary.Interfaces;

namespace PeopleLibrary.Models;
public class TrainingCourse : IInit
{
    private static readonly Random Random = new();

    public string Title { get; set; }
    public int Hours { get; set; }

    public TrainingCourse()
    {
        Title = "Неизвестный курс";
        Hours = 1;
    }

    public void Init()
    {
        Console.Write("Введите название учебного курса: ");
        string inputTitle = Console.ReadLine();
        Title = string.IsNullOrWhiteSpace(inputTitle)
            ? "Неизвестный курс"
            : inputTitle.Trim();

        Console.Write("Введите количество часов: ");
        if (int.TryParse(Console.ReadLine(), out int hours))
        {
            Hours = hours > 0 ? hours : 1;
        }
    }

    public void RandomInit()
    {
        string[] titles = { "C#", "Java", "Python", "SQL" };

        Title = titles[Random.Next(titles.Length)];
        Hours = Random.Next(10, 100);
    }

    public void Show()
    {
        Console.WriteLine($"Учебный курс: {Title}, количество часов: {Hours}");
    }
}
