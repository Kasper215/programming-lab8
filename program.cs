using System;
using System.IO;
using System.Text;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Чтение данных из файла
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sorted.dat");
            int[] numbers = ReadNumbersFromFile(filePath);
            if (numbers == null)
            {
                Console.WriteLine($"Ошибка чтения файла {filePath}");
                return;
            }

            Console.WriteLine("Доступные алгоритмы поиска:");
            Console.WriteLine("1. Линейный поиск");
            Console.WriteLine("2. Бинарный поиск");
            Console.WriteLine("3. Интерполяционный поиск");
            Console.WriteLine("4. Простой поиск подстроки");
            Console.WriteLine("5. Алгоритм КМП");
            Console.WriteLine("6. Алгоритм Бойера-Мура");
            Console.WriteLine("0. Выход");

            while (true)
            {
                Console.Write("\nВыберите алгоритм (0-6): ");
                if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 6)
                {
                    Console.WriteLine("Неверный выбор. Пожалуйста, выберите число от 0 до 6.");
                    continue;
                }

                if (choice == 0)
                    break;

                if (choice <= 3)
                {
                    Console.Write("Введите число для поиска: ");
                    if (!int.TryParse(Console.ReadLine(), out int target))
                    {
                        Console.WriteLine("Неверный ввод. Пожалуйста, введите число.");
                        continue;
                    }

                    Console.WriteLine($"\nПоиск значения {target}:");
                    switch (choice)
                    {
                        case 1:
                            PrintSearchResult("Линейный поиск", SearchAlgorithms.LinearSearch(numbers, target));
                            break;
                        case 2:
                            PrintSearchResult("Бинарный поиск", SearchAlgorithms.BinarySearch(numbers, target));
                            break;
                        case 3:
                            PrintSearchResult("Интерполяционный поиск", SearchAlgorithms.InterpolationSearch(numbers, target));
                            break;
                    }
                }
                else
                {
                    Console.Write("Введите текст для поиска: ");
                    string text = Console.ReadLine();
                    Console.Write("Введите подстроку для поиска: ");
                    string pattern = Console.ReadLine();

                    Console.WriteLine($"\nПоиск подстроки '{pattern}' в тексте длиной {text.Length}:");
                    switch (choice)
                    {
                        case 4:
                            PrintSearchResult("Простой поиск", SearchAlgorithms.SimpleStringSearch(text, pattern));
                            break;
                        case 5:
                            PrintSearchResult("КМП", SearchAlgorithms.KMPSearch(text, pattern));
                            break;
                        case 6:
                            PrintSearchResult("Бойер-Мур", SearchAlgorithms.BoyerMooreSearch(text, pattern));
                            break;
                    }
                }
            }
        }

        static int[] ReadNumbersFromFile(string filename)
        {
            try
            {
                Console.WriteLine($"Попытка чтения файла: {filename}");
                if (!File.Exists(filename))
                {
                    Console.WriteLine($"Файл не существует: {filename}");
                    return null;
                }

                string[] lines = File.ReadAllLines(filename);
                Console.WriteLine($"Прочитано строк: {lines.Length}");
                
                int[] numbers = new int[lines.Length];
                for (int i = 0; i < lines.Length; i++)
                {
                    if (int.TryParse(lines[i], out int number))
                    {
                        numbers[i] = number;
                    }
                    else
                    {
                        Console.WriteLine($"Ошибка преобразования строки в число: {lines[i]}");
                    }
                }
                return numbers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении файла: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return null;
            }
        }

        static void PrintSearchResult(string algorithmName, SearchAlgorithms.SearchResult result)
        {
            Console.WriteLine($"{algorithmName}:");
            Console.WriteLine($"Позиция: {(result.Position >= 0 ? result.Position.ToString() : "Не найдено")}");
            Console.WriteLine($"Время: {result.Time.Seconds}:{result.Time.Milliseconds:D3}");
            Console.WriteLine($"Количество сравнений: {result.Comparisons}");
        }
    }
}
