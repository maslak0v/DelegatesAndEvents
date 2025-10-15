using System;
using System.Collections.Generic;
using DelegatesAndEvents.Events;
using DelegatesAndEvents.Models;
using DelegatesAndEvents.Extensions;

namespace DelegatesAndEvents
{
    class Program
    {
        static void Main()
        {
            // Демонстрация события
            var searcher = new FileSearcher();

            searcher.FileFound += (sender, e) =>
            {
                Console.WriteLine($"Найден файл: {e.FileName}");

                // Отмена при нахождении .exe файла
                if (e.FileName.EndsWith(".exe"))
                {
                    Console.WriteLine("Найден .exe файл — поиск прекращён.");
                    e.Cancel = true;
                }
            };

            Console.Write("Введите путь к каталогу для поиска: ");
            string? path = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("Путь не может быть пустым.");
                return;
            }
            searcher.Search(path);

            Console.WriteLine("\n==== Демонстрация делегатов ====");
            // Демонстрация функции расширения
            var people = new List<Person>
            {
                new Person("Анна", 25),
                new Person("Игорь", 32),
                new Person("Света", 29)
            };

            var oldest = people.GetMax(p => p.Age);
            Console.WriteLine($"Самый старший человек: {oldest.Name}, возраст: {oldest.Age}");
        }
    }
}
