using System;
using System.Diagnostics;
using System.IO;

namespace ConsoleApp2
{
    public class SearchAlgorithms
    {
        // Структура для хранения результатов поиска
        public struct SearchResult
        {
            public int Position { get; set; }
            public TimeSpan Time { get; set; }
            public int Comparisons { get; set; }
        }

        // Линейный поиск
        public static SearchResult LinearSearch(int[] array, int target)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            int comparisons = 0;

            for (int i = 0; i < array.Length; i++)
            {
                comparisons++;
                if (array[i] == target)
                {
                    stopwatch.Stop();
                    return new SearchResult
                    {
                        Position = i,
                        Time = stopwatch.Elapsed,
                        Comparisons = comparisons
                    };
                }
            }

            stopwatch.Stop();
            return new SearchResult
            {
                Position = -1,
                Time = stopwatch.Elapsed,
                Comparisons = comparisons
            };
        }

        // Бинарный поиск
        public static SearchResult BinarySearch(int[] array, int target)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            int comparisons = 0;
            int left = 0;
            int right = array.Length - 1;

            while (left <= right)
            {
                int mid = (left + right) / 2;
                comparisons++;

                if (array[mid] == target)
                {
                    stopwatch.Stop();
                    return new SearchResult
                    {
                        Position = mid,
                        Time = stopwatch.Elapsed,
                        Comparisons = comparisons
                    };
                }

                if (array[mid] < target)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            stopwatch.Stop();
            return new SearchResult
            {
                Position = -1,
                Time = stopwatch.Elapsed,
                Comparisons = comparisons
            };
        }

        // Интерполяционный поиск
        public static SearchResult InterpolationSearch(int[] array, int target)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            int comparisons = 0;
            int left = 0;
            int right = array.Length - 1;

            while (left <= right && target >= array[left] && target <= array[right])
            {
                if (left == right)
                {
                    comparisons++;
                    if (array[left] == target)
                    {
                        stopwatch.Stop();
                        return new SearchResult
                        {
                            Position = left,
                            Time = stopwatch.Elapsed,
                            Comparisons = comparisons
                        };
                    }
                    break;
                }

                // Проверка на деление на ноль
                if (array[right] == array[left])
                {
                    stopwatch.Stop();
                    return new SearchResult
                    {
                        Position = -1,
                        Time = stopwatch.Elapsed,
                        Comparisons = comparisons
                    };
                }

                int pos = left + ((right - left) * (target - array[left]) / (array[right] - array[left]));
                comparisons++;

                if (array[pos] == target)
                {
                    stopwatch.Stop();
                    return new SearchResult
                    {
                        Position = pos,
                        Time = stopwatch.Elapsed,
                        Comparisons = comparisons
                    };
                }

                if (array[pos] < target)
                    left = pos + 1;
                else
                    right = pos - 1;
            }

            stopwatch.Stop();
            return new SearchResult
            {
                Position = -1,
                Time = stopwatch.Elapsed,
                Comparisons = comparisons
            };
        }

        // Простой поиск подстроки
        public static SearchResult SimpleStringSearch(string text, string pattern)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            int comparisons = 0;

            for (int i = 0; i <= text.Length - pattern.Length; i++)
            {
                bool found = true;
                for (int j = 0; j < pattern.Length; j++)
                {
                    comparisons++;
                    if (text[i + j] != pattern[j])
                    {
                        found = false;
                        break;
                    }
                }
                if (found)
                {
                    stopwatch.Stop();
                    return new SearchResult
                    {
                        Position = i,
                        Time = stopwatch.Elapsed,
                        Comparisons = comparisons
                    };
                }
            }

            stopwatch.Stop();
            return new SearchResult
            {
                Position = -1,
                Time = stopwatch.Elapsed,
                Comparisons = comparisons
            };
        }

        // Алгоритм Кнута-Морриса-Пратта (КМП)
        public static SearchResult KMPSearch(string text, string pattern)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            int comparisons = 0;

            int[] lps = new int[pattern.Length];
            ComputeLPSArray(pattern, lps);

            int i = 0; // индекс для text
            int j = 0; // индекс для pattern

            while (i < text.Length)
            {
                comparisons++;
                if (pattern[j] == text[i])
                {
                    j++;
                    i++;
                }

                if (j == pattern.Length)
                {
                    stopwatch.Stop();
                    return new SearchResult
                    {
                        Position = i - j,
                        Time = stopwatch.Elapsed,
                        Comparisons = comparisons
                    };
                }
                else if (i < text.Length && pattern[j] != text[i])
                {
                    if (j != 0)
                        j = lps[j - 1];
                    else
                        i++;
                }
            }

            stopwatch.Stop();
            return new SearchResult
            {
                Position = -1,
                Time = stopwatch.Elapsed,
                Comparisons = comparisons
            };
        }

        private static void ComputeLPSArray(string pattern, int[] lps)
        {
            int len = 0;
            int i = 1;
            lps[0] = 0;

            while (i < pattern.Length)
            {
                if (pattern[i] == pattern[len])
                {
                    len++;
                    lps[i] = len;
                    i++;
                }
                else
                {
                    if (len != 0)
                    {
                        len = lps[len - 1];
                    }
                    else
                    {
                        lps[i] = len;
                        i++;
                    }
                }
            }
        }

        // Алгоритм Бойера-Мура
        public static SearchResult BoyerMooreSearch(string text, string pattern)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            int comparisons = 0;

            int[] badChar = new int[256];
            BadCharHeuristic(pattern, badChar);

            int s = 0;
            while (s <= (text.Length - pattern.Length))
            {
                int j = pattern.Length - 1;

                while (j >= 0 && pattern[j] == text[s + j])
                {
                    comparisons++;
                    j--;
                }

                if (j < 0)
                {
                    stopwatch.Stop();
                    return new SearchResult
                    {
                        Position = s,
                        Time = stopwatch.Elapsed,
                        Comparisons = comparisons
                    };
                }
                else
                {
                    s += Math.Max(1, j - badChar[text[s + j]]);
                }
            }

            stopwatch.Stop();
            return new SearchResult
            {
                Position = -1,
                Time = stopwatch.Elapsed,
                Comparisons = comparisons
            };
        }

        private static void BadCharHeuristic(string pattern, int[] badChar)
        {
            for (int i = 0; i < 256; i++)
                badChar[i] = -1;

            for (int i = 0; i < pattern.Length; i++)
                badChar[pattern[i]] = i;
        }
    }
} 