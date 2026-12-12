using PeopleCollectionsDemo.Task1;
using PeopleCollectionsDemo.Task2;
using PeopleCollectionsDemo.Task3;

Console.OutputEncoding = System.Text.Encoding.UTF8;

bool running = true;

while (running)
{
    PrintMainMenu();
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            new Task1Menu().Run();
            break;
        case "2":
            new Task2Menu().Run();
            break;
        case "3":
            new Task3Menu().Run();
            break;
        case "0":
            running = false;
            break;
        default:
            Console.WriteLine("Неизвестная команда.");
            break;
    }
}

void PrintMainMenu()
{
    Console.WriteLine();
    Console.WriteLine("Лаба 11, вариант 10");
    Console.WriteLine("1 - задание 1 (SortedList)");
    Console.WriteLine("2 - задание 2 (SortedDictionary<K,T>)");
    Console.WriteLine("3 - задание 3 (замер скорости поиска)");
    Console.WriteLine("0 - выход");
    Console.Write("Выбор: ");
}
