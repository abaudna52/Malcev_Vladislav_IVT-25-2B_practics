using PeopleLibrary.Models;

namespace PeopleCollectionsDemo.Task3;

public class TestCollections
{
    public Stack<Student> Collection1 { get; private set; }
    public Stack<string> Collection1AsString { get; private set; }
    public SortedDictionary<Person, Student> Collection2 { get; }
    public SortedDictionary<string, Student> Collection2AsString { get; }

    public Student FirstElement { get; private set; }
    public Student MiddleElement { get; private set; }
    public Student LastElement { get; private set; }
    public Student MissingElement { get; private set; }

    public TestCollections(int elementCount)
    {
        Collection1 = new Stack<Student>();
        Collection1AsString = new Stack<string>();
        Collection2 = new SortedDictionary<Person, Student>();
        Collection2AsString = new SortedDictionary<string, Student>();

        GenerateElements(elementCount);
    }

    public void Add(Student student)
    {
        Person key = new Person(student.Name, student.Age, student.Gender);

        Collection1.Push(student);
        Collection1AsString.Push(student.ToString());
        Collection2[key] = student;
        Collection2AsString[student.ToString()] = student;
    }

    public void Remove(Student student)
    {
        // у Stack нет Remove(T), приходится пересобирать без нужного элемента
        Collection1 = new Stack<Student>(Collection1.Where(s => !s.Equals(student)).Reverse());
        Collection1AsString = new Stack<string>(
            Collection1AsString.Where(s => s != student.ToString()).Reverse());

        Person key = new Person(student.Name, student.Age, student.Gender);
        Collection2.Remove(key);
        Collection2AsString.Remove(student.ToString());
    }

    private void GenerateElements(int elementCount)
    {
        Student[] generated = new Student[elementCount];

        for (int i = 0; i < elementCount; i++)
        {
            Student student = new Student(
                $"Студент{i:D5}",
                18 + i % 40,
                i % 2 == 0 ? "Мужской" : "Женский",
                1 + i % 6,
                2 + i % 4);

            generated[i] = student;
            Add(student);
        }

        FirstElement = CopyOf(generated[0]);
        MiddleElement = CopyOf(generated[elementCount / 2]);
        LastElement = CopyOf(generated[elementCount - 1]);
        MissingElement = new Student("НетВКоллекции", 99, "Мужской", 1, 2);
    }

    private static Student CopyOf(Student source)
    {
        // важно искать копию, а не саму ссылку из коллекции
        return new Student(
            source.Name,
            source.Age,
            source.Gender,
            source.Course,
            source.AverageGrade);
    }
}
