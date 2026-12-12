using PeopleLibrary.Models;

namespace PeopleCollectionsDemo.Task2;

public class StudentSortedDictionaryRepository
{
    private readonly SortedDictionary<Person, Student> students = new();

    public int Count => students.Count;

    public void Add(Person key, Student student)
    {
        students.Add(key, student);
    }

    public bool RemoveByKey(Person key)
    {
        return students.Remove(key);
    }

    public void ShowAll()
    {
        foreach (KeyValuePair<Person, Student> pair in students)
        {
            Console.WriteLine($"Ключ: {pair.Key}");
            pair.Value.Show();
            Console.WriteLine();
        }
    }

    public int CountByCourse(int course)
    {
        return students.Values.Count(student => student.Course == course);
    }

    public void PrintByMinAverageGrade(double minAverageGrade)
    {
        foreach (Student student in students.Values)
        {
            if (student.AverageGrade >= minAverageGrade)
            {
                student.Show();
                Console.WriteLine();
            }
        }
    }

    public int CountPartTimeStudents()
    {
        return students.Values.Count(student => student is PartTimeStudent);
    }

    public SortedDictionary<Person, Student> Clone()
    {
        return new SortedDictionary<Person, Student>(students, students.Comparer);
    }

    public void SortByAverageGradeAndShow()
    {
        var sorted = students.Values
            .OrderBy(student => student.AverageGrade)
            .ToList();

        Console.WriteLine("Значения, отсортированные по среднему баллу:");
        foreach (Student student in sorted)
        {
            student.Show();
            Console.WriteLine();
        }
    }

    public bool ContainsStudent(Student student)
    {
        return students.Values.Any(value => value.Equals(student));
    }

    public Student GetFirstOrDefault()
    {
        return students.Count > 0 ? students.Values.First() : null;
    }
}
