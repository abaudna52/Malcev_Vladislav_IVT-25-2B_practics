using PeopleLibrary.Models;

namespace PeopleCollectionsDemo.Task2;

public class Task2Menu
{
    private readonly StudentSortedDictionaryRepository repository = new();

    public void Run()
    {
        SeedData();

        while (true)
        {
            PrintMenu();
            string choice = Console.ReadLine();

            if (choice == "0")
            {
                return;
            }

            switch (choice)
            {
                case "1":
                    Console.WriteLine($"\nВсего элементов: {repository.Count}");
                    repository.ShowAll();
                    break;
                case "2":
                    AddStudent();
                    break;
                case "3":
                    RemoveStudent();
                    break;
                case "4":
                    QueryCountByCourse();
                    break;
                case "5":
                    QueryByMinAverageGrade();
                    break;
                case "6":
                    Console.WriteLine($"Количество заочников: {repository.CountPartTimeStudents()}");
                    break;
                case "7":
                    var clone = repository.Clone();
                    Console.WriteLine($"Готово. В копии элементов: {clone.Count}");
                    break;
                case "8":
                    repository.SortByAverageGradeAndShow();
                    break;
                case "9":
                    SearchStudent();
                    break;
                default:
                    Console.WriteLine("такой команды нет");
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("Задание 2 (SortedDictionary<Person, Student>)");
        Console.WriteLine("1. Вывести коллекцию");
        Console.WriteLine("2. Добавить студента");
        Console.WriteLine("3. Удалить по имени");
        Console.WriteLine("4. Количество студентов на курсе");
        Console.WriteLine("5. Студенты с баллом выше заданного");
        Console.WriteLine("6. Количество заочников");
        Console.WriteLine("7. Клонировать");
        Console.WriteLine("8. Сортировка по баллу");
        Console.WriteLine("9. Поиск по содержимому");
        Console.WriteLine("0. Назад");
        Console.Write("Команда: ");
    }

    private void SeedData()
    {
        Register(new Student("Антонов", 18, "Мужской", 1, 3.0));
        Register(new Student("Белова", 22, "Женский", 4, 4.5));
        Register(new PartTimeStudent("Григорьев", 24, "Мужской", 5, 3.5, "Завод №3", 3));
        Register(new PartTimeStudent("Дмитриева", 20, "Женский", 2, 4.0, "Магазин", 1));
        Register(new Student("Егоров", 19, "Мужской", 1, 2.5));
    }

    private void Register(Student student)
    {
        repository.Add(new Person(student.Name, student.Age, student.Gender), student);
    }

    private void AddStudent()
    {
        var student = new Student();
        student.Init();
        Register(student);
        Console.WriteLine("ок, добавлено");
    }

    private void RemoveStudent()
    {
        Console.Write("Имя: ");
        string name = Console.ReadLine();

        bool removed = repository.RemoveByKey(new Person(name, 1, "Мужской"));
        if (!removed)
        {
            removed = repository.RemoveByKey(new Person(name, 1, "Женский"));
        }

        if (removed)
        {
            Console.WriteLine("удалено");
        }
        else
        {
            Console.WriteLine("не нашёл такого ключа (имя+возраст+пол должны совпасть)");
        }
    }

    private void QueryCountByCourse()
    {
        Console.Write("Курс: ");
        if (int.TryParse(Console.ReadLine(), out int course))
        {
            Console.WriteLine($"На {course} курсе: {repository.CountByCourse(course)}");
        }
    }

    private void QueryByMinAverageGrade()
    {
        Console.Write("Минимальный балл: ");
        if (double.TryParse(Console.ReadLine(), out double minGrade))
        {
            repository.PrintByMinAverageGrade(minGrade);
        }
    }

    private void SearchStudent()
    {
        Student existing = repository.GetFirstOrDefault();

        if (existing is null)
        {
            Console.WriteLine("коллекция пустая");
            return;
        }

        var target = new Student(
            existing.Name,
            existing.Age,
            existing.Gender,
            existing.Course,
            existing.AverageGrade);

        Console.WriteLine(repository.ContainsStudent(target) ? "элемент есть" : "элемента нет");
    }
}
