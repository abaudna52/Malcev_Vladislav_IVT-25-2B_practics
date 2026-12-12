using System.Diagnostics;
using PeopleLibrary.Models;

namespace PeopleCollectionsDemo.Task3;

public class PerformanceTester
{
    private readonly TestCollections testCollections;

    public PerformanceTester(TestCollections testCollections)
    {
        this.testCollections = testCollections;
    }

    public void RunAllTests()
    {
        (string Label, Student Element)[] targets =
        {
            ("Первый", testCollections.FirstElement),
            ("Средний", testCollections.MiddleElement),
            ("Последний", testCollections.LastElement),
            ("Отсутствующий", testCollections.MissingElement),
        };

        Console.WriteLine();
        Console.WriteLine("Поиск Contains в Stack<Student> (Коллекция_1<TValue>):");
        foreach (var (label, element) in targets)
        {
            MeasureStackContains(label, element);
        }

        Console.WriteLine();
        Console.WriteLine("Поиск Contains в Stack<string> (Коллекция_1<string>):");
        foreach (var (label, element) in targets)
        {
            MeasureStackStringContains(label, element);
        }

        Console.WriteLine();
        Console.WriteLine("Поиск ContainsKey в SortedDictionary<Person, Student> (Коллекция_2<TKey,TValue>):");
        foreach (var (label, element) in targets)
        {
            MeasureDictionaryContainsKey(label, element);
        }

        Console.WriteLine();
        Console.WriteLine("Поиск ContainsKey в SortedDictionary<string, Student> (Коллекция_2<string,TValue>):");
        foreach (var (label, element) in targets)
        {
            MeasureDictionaryStringContainsKey(label, element);
        }

        Console.WriteLine();
        Console.WriteLine("Поиск ContainsValue в SortedDictionary<Person, Student> (значение):");
        foreach (var (label, element) in targets)
        {
            MeasureDictionaryContainsValue(label, element);
        }
    }

    private void MeasureStackContains(string label, Student element)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        bool found = testCollections.Collection1.Contains(element);
        stopwatch.Stop();

        PrintResult(label, found, stopwatch.ElapsedTicks);
    }

    private void MeasureStackStringContains(string label, Student element)
    {
        string value = element.ToString();

        Stopwatch stopwatch = Stopwatch.StartNew();
        bool found = testCollections.Collection1AsString.Contains(value);
        stopwatch.Stop();

        PrintResult(label, found, stopwatch.ElapsedTicks);
    }

    private void MeasureDictionaryContainsKey(string label, Student element)
    {
        Person key = new Person(element.Name, element.Age, element.Gender);

        Stopwatch stopwatch = Stopwatch.StartNew();
        bool found = testCollections.Collection2.ContainsKey(key);
        stopwatch.Stop();

        PrintResult(label, found, stopwatch.ElapsedTicks);
    }

    private void MeasureDictionaryStringContainsKey(string label, Student element)
    {
        string key = element.ToString();

        Stopwatch stopwatch = Stopwatch.StartNew();
        bool found = testCollections.Collection2AsString.ContainsKey(key);
        stopwatch.Stop();

        PrintResult(label, found, stopwatch.ElapsedTicks);
    }

    private void MeasureDictionaryContainsValue(string label, Student element)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        bool found = testCollections.Collection2.Values.Any(value => value.Equals(element));
        stopwatch.Stop();

        PrintResult(label, found, stopwatch.ElapsedTicks);
    }

    private static void PrintResult(string label, bool found, long ticks)
    {
        Console.WriteLine($"  {label,-15} найден: {(found ? "да" : "нет"),-4} время: {ticks} тиков");
    }
}
