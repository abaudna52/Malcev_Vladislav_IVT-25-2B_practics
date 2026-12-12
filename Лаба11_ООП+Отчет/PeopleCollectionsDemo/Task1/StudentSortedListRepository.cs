using System.Collections;
using PeopleLibrary.Models;

namespace PeopleCollectionsDemo.Task1;

public class StudentSortedListRepository
{
    private readonly SortedList students;

    public int Count => students.Count;

    public StudentSortedListRepository()
    {
        students = new SortedList(new PersonNameComparer());
    }

    public void Add(Person key, Student student)
    {
        students.Add(key, student);
    }

    public bool RemoveByKey(Person key)
    {
        if (!students.ContainsKey(key))
        {
            return false;
        }

        students.Remove(key);
        return true;
    }

    public void ShowAll()
    {
        foreach (DictionaryEntry entry in students)
        {
            Person key = (Person)entry.Key;
            Student student = (Student)entry.Value;

            Console.WriteLine($"Ключ: {key}");
            student.Show();
            Console.WriteLine();
        }
    }

    public int CountByCourse(int course)
    {
        int count = 0;

        foreach (DictionaryEntry entry in students)
        {
            if (((Student)entry.Value).Course == course)
            {
                count++;
            }
        }

        return count;
    }

    public void PrintByMinAverageGrade(double minAverageGrade)
    {
        foreach (DictionaryEntry entry in students)
        {
            Student student = (Student)entry.Value;

            if (student.AverageGrade >= minAverageGrade)
            {
                student.Show();
                Console.WriteLine();
            }
        }
    }

    public int CountPartTimeStudents()
    {
        int count = 0;

        foreach (DictionaryEntry entry in students)
        {
            if (entry.Value is PartTimeStudent)
            {
                count++;
            }
        }

        return count;
    }

    public SortedList Clone()
    {
        return (SortedList)students.Clone();
    }

    public void SortByAverageGrade()
    {
        ArrayList values = new ArrayList(students.GetValueList());
        values.Sort(new StudentGradeComparer());

        SortedList sortedByOriginalKey = new SortedList(new PersonNameComparer());

        foreach (Student student in values)
        {
            sortedByOriginalKey.Add(
                new Person(student.Name, student.Age, student.Gender),
                student);
        }

        Console.WriteLine("Значения, отсортированные по среднему баллу:");
        foreach (Student student in values)
        {
            student.Show();
            Console.WriteLine();
        }
    }

    public bool ContainsStudent(Student student)
    {
        foreach (DictionaryEntry entry in students)
        {
            if (entry.Value.Equals(student))
            {
                return true;
            }
        }

        return false;
    }

    public Student GetFirstOrDefault()
    {
        return students.Count > 0 ? (Student)students.GetValueList()[0] : null;
    }
}

internal class PersonNameComparer : IComparer
{
    public int Compare(object x, object y)
    {
        return ((Person)x).CompareTo((Person)y);
    }
}

internal class StudentGradeComparer : IComparer
{
    public int Compare(object x, object y)
    {
        return ((Student)x).AverageGrade.CompareTo(((Student)y).AverageGrade);
    }
}
