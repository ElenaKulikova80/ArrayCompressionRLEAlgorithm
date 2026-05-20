namespace RleConsoleApp
{
    public static class RleCompressor
    {
        /// <summary>
        /// Сжимает входной массив по алгоритму Run-Length Encoding (RLE).
        /// Возвращает последовательность пар: (количество повторов, значение).
        /// </summary>
        /// <typeparam name="T">Тип элементов массива</typeparam>
        /// <param name="source">Исходный массив</param>
        /// <returns>Последовательность сжатых блоков</returns>
        public static IEnumerable<(int Count, T Value)> Compress<T>(T[] source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source), "Входной массив не может быть null");

            if (source.Length == 0)
                yield break; 

            var comparer = EqualityComparer<T>.Default;
            T currentValue = source[0];
            int count = 1;

            for (int i = 1; i < source.Length; i++)
            {
                // Сравниваем текущий элемент с предыдущим
                if (comparer.Equals(source[i], currentValue))
                {
                    count++;
                }
                else
                {
                    yield return (count, currentValue);
                    currentValue = source[i];
                    count = 1;
                }
            }

            // Фиксируем последнюю серию
            yield return (count, currentValue);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Базовый пример (числа)
            int[] numbers = { 1, 1, 1, 2, 2, 3, 4, 4, 4, 4 };
            Print("Цифры", RleCompressor.Compress(numbers));

            // Символы
            char[] chars = { 'A', 'A', 'B', 'B', 'B', 'C' };
            Print("Символы", RleCompressor.Compress(chars));

            // Строки
            string[] words = { "apple", "apple", "banana", "cherry", "cherry", "cherry" };
            Print("Слова", RleCompressor.Compress(words));

            // Граничные случаи
            Console.WriteLine("\nГраничные случаи");
            Print("Пустой массив", RleCompressor.Compress(Array.Empty<int>()));
            Print("Один элемент", RleCompressor.Compress(new[] { 42 }));
            Print("Все одинаковые", RleCompressor.Compress(new[] { 7, 7, 7, 7 }));
            Print("Без повторов", RleCompressor.Compress(new[] { 1, 2, 3, 4 }));

            // Демонстрация работы с null
            try
            {
                RleCompressor.Compress<int>(null);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Ожидаемая ошибка: {ex.Message}");
            }
        }

        private static void Print<T>(string label, IEnumerable<(int Count, T Value)> result)
        {
            var items = string.Join(", ", result);
            Console.WriteLine($"{label,-20} => [{items}]");
        }
    }
}