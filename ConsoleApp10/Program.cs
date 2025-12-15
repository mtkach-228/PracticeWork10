using System;
using System.Collections.Generic;
using System.Linq;

namespace PracticeWork10
{
    // Клас для Завдання 3
    // Створюємо його окремо, щоб використовувати у коді
    public class Book
    {
        public string Author { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public int Year { get; set; }

        public Book(string author, string name, decimal price, string category, int year)
        {
            Author = author;
            Name = name;
            Price = price;
            Category = category;
            Year = year;
        }

        public override string ToString()
        {
            return $"{Author} - \"{Name}\" ({Year}), {Price} грн, Кат: {Category}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Щоб коректно відображалась кирилиця

            Console.WriteLine("=== Завдання 1 ===");
            Task1();

            Console.WriteLine("\n=== Завдання 2 ===");
            Task2();

            Console.WriteLine("\n=== Завдання 3 ===");
            Task3();

            Console.WriteLine("\n=== Завдання 4 ===");
            Task4();

            Console.WriteLine("\n=== Завдання 5 ===");
            Task5(); // Масив для завдання 5 використовується і в завданні 6, тому логіку можна поєднати, але я розділю для наочності.

            Console.WriteLine("\n=== Завдання 6 ===");
            Task6();

            Console.ReadKey();
        }

        // 1. З масиву адрес сайтів відібрати комерційні (com).
        static void Task1()
        {
            string[] sites = { "google.com", "meta.ua", "amazon.com", "wikipedia.org", "apple.com", "gov.ua" };

            // LINQ запит
            var comSites = from site in sites
                           where site.EndsWith(".com")
                           select site;

            // Або через методи розширення: sites.Where(s => s.EndsWith(".com"));

            Console.WriteLine("Сайти .com:");
            foreach (var site in comSites)
            {
                Console.WriteLine(site);
            }
        }

        // 2. Створити масив з 10 слів. Знайти в ньому 2 різні слова. З них вибрати найдовше.
        static void Task2()
        {
            string[] words = { "data", "object", "system", "linq", "code", "sharp", "data", "visual", "studio", "net" };

            // Знаходимо 2 унікальні слова (Distinct прибирає дублікати, Take бере перші 2)
            var twoDistinctWords = words.Distinct().Take(2).ToList();

            if (twoDistinctWords.Count >= 2)
            {
                Console.WriteLine($"Знайдені слова: {twoDistinctWords[0]}, {twoDistinctWords[1]}");

                // Вибираємо найдовше з цих двох
                var longest = twoDistinctWords.OrderByDescending(w => w.Length).First();
                Console.WriteLine($"Найдовше з них: {longest}");
            }
        }

        // 3. Робота з класом Book.
        static void Task3()
        {
            List<Book> books = new List<Book>
            {
                new Book("Шилдт", "C# 4.0", 150, "Програмування", 2010),
                new Book("Троєлсен", "C# і платформа .NET", 95, "Програмування", 2005), // Підходить
                new Book("Кінг", "Воно", 250, "Художня", 1986),
                new Book("Ріхтер", "CLR via C#", 99, "Програмування", 2006), // Підходить
                new Book("Скіннер", "Паттерни", 400, "Програмування", 2020),
                new Book("Шевченко", "Кобзар", 50, "Класика", 1840),
                new Book("Албахарі", "C# 9.0", 80, "Програмування", 2004), // Підходить
                new Book("Мартін", "Чистий код", 300, "Програмування", 2008),
                new Book("Оруелл", "1984", 120, "Художня", 1949),
                new Book("Кнут", "Мистецтво програмування", 900, "Програмування", 1999)
            };

            // Запит: Категорія "Програмування", рік <= 2006, ціна <= 100.
            // Сортування за автором.
            var selectedBooks = from b in books
                                where b.Category == "Програмування" && b.Year <= 2006 && b.Price <= 100
                                orderby b.Author
                                select b;

            Console.WriteLine("Відфільтровані книги:");
            foreach (var b in selectedBooks)
            {
                Console.WriteLine(b);
            }

            // Знайти найдешевшу книгу (з усієї колекції або з відібраної - зазвичай з усієї, якщо не вказано інакше)
            // Використаємо OrderBy + First або Min
            var cheapestBook = books.OrderBy(b => b.Price).First();
            Console.WriteLine($"\nНайдешевша книга в магазині: {cheapestBook.Name} ({cheapestBook.Price} грн)");
        }

        // 4. List<string> доменів. Відібрати .gov та .us
        static void Task4()
        {
            List<string> domains = new List<string>
            {
                "whitehouse.gov", "google.com", "nasa.gov", "ny.us", "example.org",
                "army.mil", "geo.us", "ukr.net", "school.edu", "library.us"
            };

            var filteredDomains = domains.Where(d => d.EndsWith(".gov") || d.EndsWith(".us"));

            Console.WriteLine("Домени .gov та .us:");
            foreach (var d in filteredDomains)
            {
                Console.WriteLine(d);
            }
        }

        // 5. Масив чисел {20,22,24,18,65, 85}. Знайти середнє арифметичне.
        static void Task5()
        {
            int[] numbers = { 20, 22, 24, 18, 65, 85 };

            // Метод Average()
            double average = numbers.Average();

            Console.WriteLine($"Масив: {string.Join(", ", numbers)}");
            Console.WriteLine($"Середнє арифметичне: {average:F2}");
        }

        // 6. З масиву завд.5 вибрати 2 числа, починаючи з першого.
        static void Task6()
        {
            int[] numbers = { 20, 22, 24, 18, 65, 85 };

            // Take(2) бере перші 2 елементи
            var firstTwo = numbers.Take(2);

            Console.WriteLine($"Перші 2 числа: {string.Join(", ", firstTwo)}");
        }
    }
}