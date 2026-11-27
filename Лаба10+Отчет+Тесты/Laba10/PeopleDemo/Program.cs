using PeopleLibrary.Comparers;
using PeopleLibrary.Interfaces;
using PeopleLibrary.Models;

public class Program
{
    public static void Main()
    {
        Person[] people = CreatePeople(12);

        Console.WriteLine("ИСХОДНЫЙ МАССИВ");
        ShowPeople(people);

        RunTypeQueries(people);
        DemonstrateMethods(people);
        DemonstrateSortingAndSearch(people);
        DemonstrateInitInterface();
        DemonstrateCopying();
    }

    private static Person[] CreatePeople(int count)
    {
        Person[] people = new Person[count];

        for (int i = 0; i < people.Length; i++)
        {
            people[i] = (i % 3) switch
            {
                0 => new Student(),
                1 => new SchoolStudent(),
                _ => new PartTimeStudent()
            };

            people[i].RandomInit();
        }

        return people;
    }

    private static void ShowPeople(Person[] people)
    {
        foreach (Person person in people)
        {
            person.Show();
            Console.WriteLine();
        }
    }

    private static void RunTypeQueries(Person[] people)
    {
        Console.Write("Введите курс студента (1–6): ");
        int course = ReadIntOrDefault(1);
        FindStudentsByCourse(people, course);

        Console.Write("\nВведите класс школьника (1–11): ");
        int schoolClass = ReadIntOrDefault(1);
        FindSchoolStudentsByClass(people, schoolClass);

        CountPartTimeStudents(people);
    }

    private static void FindStudentsByCourse(
        Person[] people,
        int requiredCourse)
    {
        Console.WriteLine($"\nСтуденты курса {requiredCourse}:");

        foreach (Person person in people)
        {
            if (person is Student student
                && student.Course == requiredCourse)
            {
                Console.WriteLine(student.Name);
            }
        }
    }

    private static void FindSchoolStudentsByClass(
        Person[] people,
        int requiredClass)
    {
        Console.WriteLine($"\nШкольники класса {requiredClass}:");

        foreach (Person person in people)
        {
            SchoolStudent student = person as SchoolStudent;

            if (student != null && student.SchoolClass == requiredClass)
            {
                Console.WriteLine(student.Name);
            }
        }
    }

    private static void CountPartTimeStudents(Person[] people)
    {
        int count = 0;

        foreach (Person person in people)
        {
            if (person.GetType() == typeof(PartTimeStudent))
            {
                count++;
            }
        }

        Console.WriteLine($"\nКоличество студентов-заочников: {count}");
    }
    private static void DemonstrateMethods(Person[] people)
    {
        Console.WriteLine("\nДЕМОНСТРАЦИЯ МЕТОДОВ");

        Person personReference = people[0];

        Console.WriteLine("Обычный метод:");
        personReference.ShowBase();

        Console.WriteLine("Виртуальный метод:");
        personReference.Show();
    }

    private static void DemonstrateSortingAndSearch(Person[] people)
    {
        Array.Sort(people);

        Console.WriteLine("\nСОРТИРОВКА ПО ИМЕНИ");
        ShowPeople(people);

        Person nameKey = new Person(people[0].Name, 1, "Мужской");
        int nameIndex = Array.BinarySearch(people, nameKey);

        Console.WriteLine($"Бинарный поиск по имени: индекс = {nameIndex}");

        Array.Sort(people, new PersonAgeComparer());

        Console.WriteLine("\nСОРТИРОВКА ПО ВОЗРАСТУ");
        ShowPeople(people);

        Person ageKey = new Person("", people[0].Age, "Мужской");
        int ageIndex = Array.BinarySearch(
            people,
            ageKey,
            new PersonAgeComparer());

        Console.WriteLine($"Бинарный поиск по возрасту: индекс = {ageIndex}");
    }

    private static void DemonstrateInitInterface()
    {
        IInit[] initializedObjects =
        {
            new Student(),
            new SchoolStudent(),
            new PartTimeStudent(),
            new TrainingCourse()
        };

        Console.WriteLine("\nМАССИВ ОБЪЕКТОВ IINIT");

        foreach (IInit item in initializedObjects)
        {
            item.RandomInit();
            ShowInitializedObject(item);
        }

    }

    private static void ShowInitializedObject(IInit item)
    {
        if (item is Person person)
        {
            person.Show();
        }
        else if (item is TrainingCourse trainingCourse)
        {
            trainingCourse.Show();
        }

        Console.WriteLine();
    }

    private static void DemonstrateCopying()
    {
        Student original = new Student(
            "Иван",
            20,
            "Мужской",
            2,
            4.5);

        original.Subjects.Add("Программирование");

        Student shallowCopy = (Student)original.ShallowCopy();
        Student deepCopy = (Student)original.Clone();

        shallowCopy.Subjects.Add("Физика");

        Console.WriteLine("\nДЕМОНСТРАЦИЯ КОПИРОВАНИЯ");

        Console.WriteLine(
            $"Предметы оригинала: {string.Join(", ", original.Subjects)}");

        Console.WriteLine(
            $"Предметы поверхностной копии: {string.Join(", ", shallowCopy.Subjects)}");

        Console.WriteLine(
            $"Предметы глубокой копии: {string.Join(", ", deepCopy.Subjects)}");
    }

    private static int ReadIntOrDefault(int defaultValue)
    {
        return int.TryParse(Console.ReadLine(), out int value)
            ? value
            : defaultValue;
    }
}
