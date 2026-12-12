using PeopleLibrary.Models;

namespace PeopleCollectionsDemo.Task1;

public class Task1Menu
{
    private readonly StudentSortedListRepository repository = new();

    public void Run()
    {
        FillWithDefaults();

        bool working = true;
        while (working)
        {
            PrintMenu();
            string cmd = Console.ReadLine();

            switch (cmd)
            {
                case "1":
                    ShowAll();
                    break;
                case "2":
                    AddStudent();
                    break;
                case "3":
                    DeleteByName();
                    break;
                case "4":
                    ByCourse();
                    break;
                case "5":
                    ByGrade();
                    break;
                case "6":
                    Console.WriteLine($"заочников в коллекции: {repository.CountPartTimeStudents()}");
                    break;
                case "7":
                    var copy = repository.Clone();
                    Console.WriteLine($"склонировали, в копии {copy.Count} элементов");
                    break;
                case "8":
                    repository.SortByAverageGrade();
                    break;
                case "9":
                    Search();
                    break;
                case "0":
                    working = false;
                    break;
                default:
                    Console.WriteLine("нет такого пункта");
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("Задание 1 (SortedList)");
        Console.WriteLine("1 - показать всё");
        Console.WriteLine("2 - добавить");
        Console.WriteLine("3 - удалить по имени");
        Console.WriteLine("4 - сколько студентов на курсе");
        Console.WriteLine("5 - студенты с баллом не меньше");
        Console.WriteLine("6 - сколько заочников");
        Console.WriteLine("7 - клонировать");
        Console.WriteLine("8 - сортировка по баллу");
        Console.WriteLine("9 - поиск элемента");
        Console.WriteLine("0 - назад");
        Console.Write("> ");
    }

    private void FillWithDefaults()
    {
        Put(new Student("Иванов", 19, "Мужской", 1, 4.5));
        Put(new Student("Петрова", 20, "Женский", 2, 3.5));
        Put(new PartTimeStudent("Сидоров", 23, "Мужской", 3, 4.0, "ООО Ромашка", 2));
        Put(new PartTimeStudent("Кузнецова", 25, "Женский", 4, 5.0, "ИП Петров", 5));
        Put(new Student("Смирнов", 21, "Мужской", 2, 3.0));
    }

    private void Put(Student s)
    {
        repository.Add(new Person(s.Name, s.Age, s.Gender), s);
    }

    private void ShowAll()
    {
        Console.WriteLine($"элементов: {repository.Count}");
        repository.ShowAll();
    }

    private void AddStudent()
    {
        var s = new Student();
        s.Init();
        Put(s);
    }

    private void DeleteByName()
    {
        Console.Write("имя: ");
        string name = Console.ReadLine();

        bool ok = repository.RemoveByKey(new Person(name, 1, "Мужской"))
            || repository.RemoveByKey(new Person(name, 1, "Женский"));

        Console.WriteLine(ok ? "удалили" : "такого ключа нет (имя+возраст+пол не совпали)");
    }

    private void ByCourse()
    {
        Console.Write("курс: ");
        if (int.TryParse(Console.ReadLine(), out int course))
        {
            Console.WriteLine($"на курсе {course}: {repository.CountByCourse(course)} чел.");
        }
    }

    private void ByGrade()
    {
        Console.Write("минимальный балл: ");
        if (double.TryParse(Console.ReadLine(), out double grade))
        {
            repository.PrintByMinAverageGrade(grade);
        }
    }

    private void Search()
    {
        Student sample = repository.GetFirstOrDefault();
        if (sample is null)
        {
            Console.WriteLine("пусто");
            return;
        }

        // берём копию значений, а не саму ссылку из коллекции
        var copy = new Student(sample.Name, sample.Age, sample.Gender, sample.Course, sample.AverageGrade);
        Console.WriteLine(repository.ContainsStudent(copy) ? "нашли" : "не нашли");
    }
}
