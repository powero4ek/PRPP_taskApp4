using System;
using System.Threading;

namespace ConsoleApp6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool running = true;

            while (running)
            {
                ShowMainMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunLibraryProgram();
                        break;
                    case "2":
                        RunVisitorCounterProgram();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("\nДо свидания!");
                        break;
                    default:
                        Console.WriteLine("\nНеверный выбор! Нажмите Enter...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("ГЛАВНОЕ МЕНЮ");
            Console.WriteLine();
            Console.WriteLine("1. Книжная полка");
            Console.WriteLine("2. Умный счетчик");
            Console.WriteLine("0. Выход");
            Console.WriteLine();
            Console.Write("Выберите программу: ");
        }

        static void RunLibraryProgram()
        {
            bool inLibrary = true;

            while (inLibrary)
            {
                Console.Clear();
                Console.WriteLine("КНИЖНАЯ ПОЛКА");
                Console.WriteLine();
                Console.WriteLine("1. Создать \"Войну и мир\"");
                Console.WriteLine("2. Создать неизвестную книгу");
                Console.WriteLine("3. Создать свою книгу");
                Console.WriteLine("0. Назад");
                Console.WriteLine();
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateWarAndPeace();
                        break;
                    case "2":
                        CreateUnknownBook();
                        break;
                    case "3":
                        CreateCustomBook();
                        break;
                    case "0":
                        inLibrary = false;
                        break;
                    default:
                        Console.WriteLine("\nНеверный выбор!");
                        Thread.Sleep(1000);
                        break;
                }
            }
        }

        static void CreateWarAndPeace()
        {
            Console.Clear();
            Console.WriteLine("Создание книги \"Война и мир\"");
            Console.WriteLine();

            Book myBook = new Book();
            myBook.title = "Война и мир";
            myBook.author = "Лев Толстой";
            myBook.year = 1869;

            Console.WriteLine("Книга создана:");
            myBook.GetInfo();
            Console.WriteLine();
            Console.WriteLine($"Название: {myBook.title}");
            Console.WriteLine($"Автор: {myBook.author}");
            Console.WriteLine($"Год: {myBook.year}");

            Console.WriteLine();
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }

        static void CreateUnknownBook()
        {
            Console.Clear();
            Console.WriteLine("Создание неизвестной книги");
            Console.WriteLine();

            Book unknownBook = new Book();

            Console.WriteLine("Книга создана со значениями по умолчанию:");
            unknownBook.GetInfo();
            Console.WriteLine();
            Console.WriteLine($"Название: {unknownBook.title} (по умолчанию)");
            Console.WriteLine($"Автор: {unknownBook.author} (по умолчанию)");
            Console.WriteLine($"Год: {unknownBook.year} (по умолчанию)");

            Console.WriteLine();
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }

        static void CreateCustomBook()
        {
            Console.Clear();
            Console.WriteLine("Создание своей книги");
            Console.WriteLine();

            Book customBook = new Book();

            Console.Write("Название: ");
            customBook.title = Console.ReadLine();

            Console.Write("Автор: ");
            customBook.author = Console.ReadLine();

            Console.Write("Год: ");
            int.TryParse(Console.ReadLine(), out customBook.year);

            Console.WriteLine();
            Console.WriteLine("Книга создана:");
            customBook.GetInfo();

            Console.WriteLine();
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }

        static void RunVisitorCounterProgram()
        {
            bool inCounter = true;

            while (inCounter)
            {
                Console.Clear();
                Console.WriteLine("УМНЫЙ СЧЕТЧИК");
                Console.WriteLine();
                Console.WriteLine("1. Добавить Анну");
                Console.WriteLine("2. Добавить Бориса");
                Console.WriteLine("3. Добавить Виктора");
                Console.WriteLine("4. Добавить своего посетителя");
                Console.WriteLine("5. Показать общий счет");
                Console.WriteLine("0. Назад");
                Console.WriteLine();
                Console.WriteLine($"Текущий счетчик: {Visitor.totalVisitors}");
                Console.WriteLine();
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateVisitor("Анна");
                        break;
                    case "2":
                        CreateVisitor("Борис");
                        break;
                    case "3":
                        CreateVisitor("Виктор");
                        break;
                    case "4":
                        CreateCustomVisitor();
                        break;
                    case "5":
                        ShowTotalVisitors();
                        break;
                    case "0":
                        inCounter = false;
                        break;
                    default:
                        Console.WriteLine("\nНеверный выбор!");
                        Thread.Sleep(1000);
                        break;
                }
            }
        }

        static void CreateVisitor(string name)
        {
            Console.Clear();
            Console.WriteLine("Добавление посетителя");
            Console.WriteLine();

            Visitor visitor = new Visitor(name);

            Console.WriteLine("Посетитель добавлен:");
            visitor.PrintInfo();
            Console.WriteLine();
            Console.WriteLine($"Всего посетителей: {Visitor.totalVisitors}");

            Console.WriteLine();
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }

        static void CreateCustomVisitor()
        {
            Console.Clear();
            Console.WriteLine("Добавление посетителя");
            Console.WriteLine();

            Console.Write("Имя: ");
            string name = Console.ReadLine();

            Visitor visitor = new Visitor(name);

            Console.WriteLine();
            Console.WriteLine("Посетитель добавлен:");
            visitor.PrintInfo();
            Console.WriteLine();
            Console.WriteLine($"Всего посетителей: {Visitor.totalVisitors}");

            Console.WriteLine();
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }

        static void ShowTotalVisitors()
        {
            Console.Clear();
            Console.WriteLine("Общая статистика");
            Console.WriteLine();

            Visitor.ShowTotalVisitors();

            Console.WriteLine();
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }
    }
}