using System;

namespace GuessTheAnswer
{
    /// <summary>
    /// Статический класс с логикой игры "Отгадай ответ".
    /// Класс ничего не выводит на экран, он только считает и проверяет.
    /// </summary>
    public static class GuessGame
    {
        /// <summary>
        /// Количество попыток, которое даётся игроку.
        /// </summary>
        public const int MaxAttempts = 3;

        /// <summary>
        /// Вычисляет значение функции sin²(log5(b) / √cos(2a)) и округляет до двух знаков.
        /// </summary>
        /// <param name="a">Значение a.</param>
        /// <param name="b">Значение b.</param>
        /// <returns>Значение функции, округлённое до 2 знаков после запятой.</returns>
        public static double CalculateFunctionValue(double a, double b)
        {
            double result = Math.Pow(Math.Sin(Math.Log(b, 5) / Math.Pow(Math.Cos(2 * a), 0.5)), 2);
            return Math.Round(result, 2);
        }

        /// <summary>
        /// Проверяет, что для значений a и b функцию можно вычислить.
        /// </summary>
        /// <param name="a">Значение a.</param>
        /// <param name="b">Значение b.</param>
        /// <returns>Текст ошибок. Если значения корректны, возвращается пустая строка.</returns>
        public static string CheckValues(double a, double b)
        {
            string errors = "";

            // Аргумент логарифма должен быть положительным
            if (b <= 0)
            {
                errors += "Ошибка! Значение 'b' должно быть строго больше 0 (ограничение логарифма log5(b)).\n";
            }

            double cos2a = Math.Cos(2 * a);

            // Подкоренное выражение не может быть отрицательным
            if (cos2a < 0)
            {
                errors += "Ошибка! Значение cos(2a) не может быть отрицательным (ограничение квадратного корня √cos(2a)).\n";
            }

            // Знаменатель дроби не может быть равен нулю
            if (cos2a == 0)
            {
                errors += "Ошибка! Значение cos(2a) не может быть равно 0 (деление на ноль под корнем).\n";
            }

            return errors;
        }

        /// <summary>
        /// Сравнивает ответ игрока с правильным ответом.
        /// </summary>
        /// <param name="userAnswer">Ответ игрока.</param>
        /// <param name="correctAnswer">Правильный ответ.</param>
        /// <returns>true, если ответ верный (сравнение до 2 знаков после запятой).</returns>
        public static bool IsAnswerCorrect(double userAnswer, double correctAnswer)
        {
            return Math.Round(userAnswer, 2) == correctAnswer;
        }
    }
}
