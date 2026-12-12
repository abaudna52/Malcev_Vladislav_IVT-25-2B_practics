namespace PeopleCollectionsDemo.Task3;

public class Task3Menu
{
    private const int ElementCount = 1000;

    public void Run()
    {
        Console.WriteLine();
        Console.WriteLine("Задание 3. Сравнение скорости поиска");
        Console.WriteLine($"готовим {ElementCount} элементов...");

        TestCollections testCollections = new TestCollections(ElementCount);
        PerformanceTester tester = new PerformanceTester(testCollections);

        tester.RunAllTests();

        Console.WriteLine();
        Console.WriteLine("Stack просто перебирает элементы один за другим, поэтому поиск");
        Console.WriteLine("первого добавленного элемента (он лежит в самом низу) занимает");
        Console.WriteLine("больше времени, чем поиск последнего. SortedDictionary хранит");
        Console.WriteLine("ключи в дереве и находит нужный почти сразу, независимо от того,");
        Console.WriteLine("когда элемент был добавлен. А вот ContainsValue у словаря всё равно");
        Console.WriteLine("медленный - дерево построено по ключам, а не по значениям, так что");
        Console.WriteLine("тут опять обычный перебор.");

        Console.WriteLine();
        Console.Write("Enter - в меню...");
        Console.ReadLine();
    }
}
