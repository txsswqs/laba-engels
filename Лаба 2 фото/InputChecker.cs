using System;
using System;
using System.Globalization;

namespace GuessTheAnswer
{
    /// <summary>
    /// Статический класс для контроля вводимых данных.
    /// Пока пользователь не введёт корректное значение, ввод повторяется.
    /// </summary>
    public static class InputChecker
    {
        /// <summary>
        /// Читает число любого числового типа (int, double и т.д.).
        /// </summary>
        /// <typeparam name="T">Тип числа.</typeparam>
        /// <param name="prompt">Приглашение к вводу.</param>
        /// <returns>Корректно введённое число.</returns>
        public static T ReadNumber<T>(string prompt) where T : IConvertible
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                try
                {
                    T result = (T)Convert.ChangeType(input, typeof(T), CultureInfo.InvariantCulture);
                    return result;
                }
                catch
                {
                    Console.WriteLine("Ошибка! Необходимо ввести корректное число.");
                }
            }
        }

        /// <summary>
        /// Читает размер массива. Размер должен быть больше 0.
        /// </summary>
        /// <returns>Размер массива.</returns>
        public static int ReadArrayLength()
        {
            while (true)
            {
                int length = ReadNumber<int>("Введите размер массива: ");
                if (length > 0)
                {
                    return length;
                }
                Console.WriteLine("Ошибка! Размер массива должен быть больше 0.");
            }
        }

        /// <summary>
        /// Задаёт вопрос, на который отвечают "д" или "н".
        /// </summary>
        /// <param name="question">Текст вопроса.</param>
        /// <returns>true, если ответ "д", и false, если ответ "н".</returns>
        public static bool AskYesNo(string question)
        {
            while (true)
            {
                Console.Write(question);
                string answer = Console.ReadLine();

                if (answer == "д" || answer == "Д")
                {
                    return true;
                }
                if (answer == "н" || answer == "Н")
                {
                    return false;
                }
                Console.WriteLine("Ошибка! Введите 'д' или 'н'.");
            }
        }

        /// <summary>
        /// Читает ход игрока в виде "A3" и проверяет его.
        /// </summary>
        /// <param name="game">Текущая игра (нужна, чтобы проверить, что клетка свободна).</param>
        /// <returns>Кортеж из номера строки и номера столбца (с 0).</returns>
        public static (int row, int col) ReadMove(TicTacToeGame game)
        {
            while (true)
            {
                Console.Write("Введите координаты клетки (например, A3): ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка! Пустой ввод.");
                    continue;
                }

                input = input.Trim().ToUpper();

                // Первый символ - буква столбца (A=0, B=1, ...)
                int col = input[0] - 'A';
                if (col < 0 || col >= TicTacToeGame.BoardSize)
                {
                    Console.WriteLine("Ошибка! Столбец должен быть буквой от A до J.");
                    continue;
                }

                // Остальная часть строки - номер строки (1-10)
                int rowNumber;
                if (int.TryParse(input.Substring(1), out rowNumber) == false || rowNumber < 1 || rowNumber > TicTacToeGame.BoardSize)
                {
                    Console.WriteLine("Ошибка! Номер строки должен быть числом от 1 до 10.");
                    continue;
                }

                int row = rowNumber - 1; // Номера для игрока идут с 1, а индексы массива с 0

                if (game.IsCellEmpty(row, col) == false)
                {
                    Console.WriteLine("Ошибка! Эта клетка уже занята.");
                    continue;
                }

                return (row, col);
            }
        }
    }
}
