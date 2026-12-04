using System;
using System.Diagnostics;

namespace GuessTheAnswer
{
    /// <summary>
    /// Класс для работы с массивом: создание, сортировки и измерение времени.
    /// </summary>
    public class ArrayWorker
    {
        /// <summary>
        /// Количество элементов по умолчанию.
        /// </summary>
        public const int DefaultLength = 10;

        // Количество элементов в массиве
        private int length;

        // Сам массив
        private int[] numbers;

        /// <summary>
        /// Количество элементов в массиве.
        /// </summary>
        public int Length
        {
            get { return length; }
        }

        /// <summary>
        /// Исходный массив.
        /// </summary>
        public int[] Numbers
        {
            get { return numbers; }
        }

        /// <summary>
        /// Конструктор без параметров. Создаёт массив из 10 элементов.
        /// </summary>
        public ArrayWorker() : this(DefaultLength)
        {
        }

        /// <summary>
        /// Конструктор с параметром. Создаёт массив и заполняет его случайными числами от -100 до 100.
        /// </summary>
        /// <param name="length">Количество элементов (число больше 0).</param>
        public ArrayWorker(int length)
        {
            this.length = length;
            numbers = new int[length];

            Random random = new Random();
            for (int i = 0; i < length; i++)
            {
                numbers[i] = random.Next(-100, 101);
            }
        }

        /// <summary>
        /// Создаёт копию исходного массива.
        /// </summary>
        /// <returns>Новый массив с теми же значениями.</returns>
        public int[] GetCopy()
        {
            int[] clone = new int[length];
            Array.Copy(numbers, clone, length);
            return clone;
        }

        // ---------- Гномья сортировка ----------
        private static int[] GnomeSort(int[] array)
        {
            int index = 0;

            while (index < array.Length)
            {
                // Если порядок верный - двигаемся вперёд, если нарушен - меняем местами и откатываемся назад
                if (index == 0 || array[index] >= array[index - 1])
                {
                    index++;
                }
                else
                {
                    int temp = array[index];
                    array[index] = array[index - 1];
                    array[index - 1] = temp;
                    index--;
                }
            }

            return array;
        }

        // ---------- Сортировка вставками ----------
        private static int[] InsertionSort(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                int key = array[i];
                int j = i - 1;

                // Сдвигаем элементы отсортированной части вправо, пока не найдём место для key
                while (j >= 0 && array[j] > key)
                {
                    array[j + 1] = array[j];
                    j--;
                }

                array[j + 1] = key;
            }

            return array;
        }

        /// <summary>
        /// Возвращает отсортированную копию массива (гномья сортировка). Исходный массив не меняется.
        /// </summary>
        /// <returns>Отсортированный массив.</returns>
        public int[] GetGnomeSorted()
        {
            int[] copy = GetCopy();
            GnomeSort(copy);
            return copy;
        }

        /// <summary>
        /// Возвращает отсортированную копию массива (сортировка вставками). Исходный массив не меняется.
        /// </summary>
        /// <returns>Отсортированный массив.</returns>
        public int[] GetInsertionSorted()
        {
            int[] copy = GetCopy();
            InsertionSort(copy);
            return copy;
        }

        // Измерение времени одной сортировки.
        // Func<int[], int[]> - делегат, позволяющий передавать разные методы сортировки как параметр
        private long MeasureSortTime(Func<int[], int[]> sortMethod)
        {
            int[] arrayCopy = GetCopy(); // Копия нужна, чтобы не испортить исходный массив между замерами
            Stopwatch stopwatch = Stopwatch.StartNew();
            sortMethod(arrayCopy);
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }

        // Серия запусков и вычисление среднего времени
        private double RunMultipleTimesAndGetAverage(Func<int[], int[]> sortMethod, int runsCount)
        {
            long totalTicks = 0;

            for (int run = 0; run < runsCount; run++)
            {
                totalTicks += MeasureSortTime(sortMethod);
            }

            return (double)totalTicks / runsCount;
        }

        /// <summary>
        /// Считает среднее время гномьей сортировки.
        /// </summary>
        /// <param name="runsCount">Количество запусков.</param>
        /// <returns>Среднее время в тиках.</returns>
        public double GetAverageGnomeTime(int runsCount)
        {
            return RunMultipleTimesAndGetAverage(GnomeSort, runsCount);
        }

        /// <summary>
        /// Считает среднее время сортировки вставками.
        /// </summary>
        /// <param name="runsCount">Количество запусков.</param>
        /// <returns>Среднее время в тиках.</returns>
        public double GetAverageInsertionTime(int runsCount)
        {
            return RunMultipleTimesAndGetAverage(InsertionSort, runsCount);
        }
    }
}
