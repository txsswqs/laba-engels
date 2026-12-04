using System;
using System.IO;
using System.Media;
using Spectre.Console;

namespace GuessTheAnswer
{
    /// <summary>
    /// Главный класс программы: меню и вывод на экран.
    /// Вся логика игр находится в отдельных классах.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входа в программу. Показывает главное меню.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            bool exitProgram = false;
            //пункты "Игра"
            string[] menuItems = { "Отгадай ответ", "Сортировка массива", "О программе", "Крестики-нолики", "Выход" };
            int selectedIndex = 0;

            while (exitProgram == false)
            {
                Console.Clear();
                Console.WriteLine("=== ГЛАВНОЕ МЕНЮ ===");
                Console.WriteLine("Используйте стрелки ↑/↓ для навигации, Enter для выбора");
                Console.WriteLine();

                for (int i = 0; i < menuItems.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($" > {menuItems[i]} ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"   {menuItems[i]} ");
                    }
                }

                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex--;
                        if (selectedIndex < 0)
                        {
                            selectedIndex = menuItems.Length - 1; // Циклический переход к последнему пункту меню
                        }
                        break;

                    case ConsoleKey.DownArrow:
                        selectedIndex++;
                        if (selectedIndex > menuItems.Length - 1)
                        {
                            selectedIndex = 0; // Циклический переход к первому пункту меню
                        }
                        break;

                    case ConsoleKey.Enter:
                        switch (selectedIndex)
                        {
                            case 0:
                                PlayGame();
                                break;
                            case 1:
                                SortArrayMenu();
                                break;
                            case 2:
                                ShowAbout();
                                break;
                            case 3:
                                StartTicTacToe();
                                break;
                            case 4:
                                exitProgram = ExitProgram();
                                break;
                        }
                        break;
                }
            }

            Console.Clear();
            Console.WriteLine("До свидания!");
        }

        // ================== ЗВУК ==================

        static void PlaySound(string fileName)
        {
            string soundPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds", fileName);
            if (File.Exists(soundPath))
            {
                try
                {
                    SoundPlayer player = new SoundPlayer(soundPath);
                    player.Play();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Не удалось воспроизвести звук: {ex.Message}");
                }
            }
        }

        // ================== О ПРОГРАММЕ ==================

        static void ShowAbout()
        {
            Console.Clear();
            PlaySound("gogo.wav");
            Console.WriteLine("=== О ПРОГРАММЕ ===");
            Console.WriteLine("ФИО: Энгельс Артем Олегович");
            Console.WriteLine("Группа: 6103-09.03.01D ");
            Console.WriteLine();

            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "author.png");

            if (File.Exists(imagePath))
            {
                try
                {
                    var canvasImage = new CanvasImage(imagePath);
                    canvasImage.MaxWidth(60);
                    AnsiConsole.Write(canvasImage);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Не удалось отобразить изображение: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"Файл с фотографией не найден по пути: {imagePath}");
                Console.WriteLine("Убедитесь, что файл author.jpg находится в папке Images.");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        // ================== ВЫХОД ==================

        static bool ExitProgram()
        {
            return InputChecker.AskYesNo("Вы действительно хотите выйти? (д/н): ");
        }

        // ================== ИГРА "ОТГАДАЙ ОТВЕТ" ==================

        static void PlayGame()
        {
            Console.Clear();
            Console.WriteLine("=== ОТГАДАЙ ОТВЕТ ===");

            double a = InputChecker.ReadNumber<double>("Введите значение a: ");
            double b = InputChecker.ReadNumber<double>("Введите значение b: ");

            string errors = GuessGame.CheckValues(a, b);

            if (errors != "")
            {
                Console.WriteLine(errors);
                Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
                Console.ReadKey();
                return;
            }

            double correctAnswer = GuessGame.CalculateFunctionValue(a, b);

            Console.WriteLine($"\nВычислите значение выражения: ");
            Console.WriteLine($"где a = {a}, b = {b}");

            int attemptsLeft = GuessGame.MaxAttempts;
            bool isCorrect = false;

            while (attemptsLeft > 0 && isCorrect == false)
            {
                double userAnswer = InputChecker.ReadNumber<double>($"\nВведите ваш ответ (попыток осталось: {attemptsLeft}): ");

                if (GuessGame.IsAnswerCorrect(userAnswer, correctAnswer))
                {
                    Console.WriteLine("\n*** ПОЗДРАВЛЯЕМ! Ваш ответ верный! ***");
                    PlaySound("success.wav");
                    isCorrect = true;
                }
                else
                {
                    attemptsLeft = attemptsLeft - 1;
                    PlaySound("wrong.wav");
                    if (attemptsLeft > 0)
                    {
                        Console.WriteLine($"Ответ неверный. Осталось попыток: {attemptsLeft}");
                    }
                }
            }

            if (isCorrect == false)
            {
                Console.WriteLine("\n*** ВЫ ПРОИГРАЛИ! ***");
                PlaySound("fail.wav");
                Console.WriteLine($"Правильный ответ: {correctAnswer}");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        // ================== РАБОТА С МАССИВАМИ ==================

        static void PrintArray(int[] array, string title)
        {
            if (string.IsNullOrEmpty(title) == false)
            {
                Console.WriteLine(title);
            }

            if (array.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
            else
            {
                Console.WriteLine(string.Join(", ", array));
            }
        }

        static void SortArrayMenu()
        {
            Console.Clear();
            Console.WriteLine("=== СОРТИРОВКА МАССИВА ===");
            Console.WriteLine("Используемые алгоритмы: Гномья сортировка и Сортировка вставками");
            Console.WriteLine("Каждая сортировка будет выполнена 10 раз для вычисления среднего времени\n");

            ArrayWorker worker;

            // Демонстрация двух конструкторов: без параметров и с параметром
            bool useDefault = InputChecker.AskYesNo($"Создать массив по умолчанию ({ArrayWorker.DefaultLength} элементов)? (д/н): ");
            if (useDefault)
            {
                worker = new ArrayWorker();
            }
            else
            {
                int n = InputChecker.ReadArrayLength();
                worker = new ArrayWorker(n);
            }

            Console.WriteLine();
            Console.WriteLine($"Количество элементов: {worker.Length}");
            PrintArray(worker.Numbers, "Исходный массив:");

            const int runsCount = 10;

            double averageGnomeTicks = worker.GetAverageGnomeTime(runsCount);
            double averageInsertionTicks = worker.GetAverageInsertionTime(runsCount);

            Console.WriteLine();
            PrintArray(worker.GetGnomeSorted(), "Массив после гномьей сортировки:");
            Console.WriteLine($"Среднее время выполнения гномьей сортировки за {runsCount} запусков: {averageGnomeTicks:F2} тиков");

            Console.WriteLine();
            PrintArray(worker.GetInsertionSorted(), "Массив после сортировки вставками:");
            Console.WriteLine($"Среднее время выполнения сортировки вставками за {runsCount} запусков: {averageInsertionTicks:F2} тиков");

            Console.WriteLine("\n=== Сравнение среднего времени выполнения ===");
            if (averageGnomeTicks < averageInsertionTicks)
            {
                Console.WriteLine("Гномья сортировка в среднем выполняется быстрее.");
            }
            else if (averageGnomeTicks > averageInsertionTicks)
            {
                Console.WriteLine("Сортировка вставками в среднем выполняется быстрее.");
            }
            else
            {
                Console.WriteLine("Среднее время выполнения сортировок одинаково.");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        // ================== КРЕСТИКИ-НОЛИКИ 10x10 ==================

        // Точка входа в игру: после окончания партии предлагает сыграть снова
        static void StartTicTacToe()
        {
            bool playAgain = true;

            while (playAgain)
            {
                RunTicTacToeGame();
                playAgain = InputChecker.AskYesNo("\nНачать новую игру? (д/н): ");
            }
        }

        // Вывод поля: сверху буквы столбцов (A-J), слева номера строк (1-10)
        static void PrintBoard(TicTacToeGame game)
        {
            Console.Write("    ");
            for (int col = 0; col < TicTacToeGame.BoardSize; col++)
            {
                Console.Write((char)('A' + col) + " ");
            }
            Console.WriteLine();

            for (int row = 0; row < TicTacToeGame.BoardSize; row++)
            {
                Console.Write((row + 1).ToString().PadLeft(2) + "  ");

                for (int col = 0; col < TicTacToeGame.BoardSize; col++)
                {
                    char cell = game.GetCell(row, col);

                    // Раскрашиваем символы, чтобы поле было легче читать
                    if (cell == TicTacToeGame.PlayerX)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }
                    else if (cell == TicTacToeGame.PlayerO)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                    }

                    Console.Write(cell + " ");
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }

        // Одна партия игры
        static void RunTicTacToeGame()
        {
            TicTacToeGame game = new TicTacToeGame();
            int result = 0;

            while (result == 0)
            {
                // Поле перерисовывается после каждого хода
                Console.Clear();
                Console.WriteLine("=== КРЕСТИКИ-НОЛИКИ 10x10 ===");
                Console.WriteLine($"Соберите {TicTacToeGame.WinLength} своих символов подряд (по горизонтали, вертикали или диагонали)\n");
                PrintBoard(game);
                Console.WriteLine($"\nХодит игрок {game.CurrentPlayer}");

                (int row, int col) = InputChecker.ReadMove(game);
                game.ApplyMove(row, col);

                result = game.CheckGameResult(row, col);

                if (result == 0)
                {
                    game.SwitchPlayer();
                }
            }

            // Финальный вид поля и сообщение об итоге
            Console.Clear();
            Console.WriteLine("=== КРЕСТИКИ-НОЛИКИ 10x10 ===\n");
            PrintBoard(game);

            if (result == 1)
            {
                Console.WriteLine($"\n*** ПОБЕДИЛ ИГРОК {game.CurrentPlayer}! ***");
                PlaySound("success.wav");
            }
            else
            {
                Console.WriteLine("\n*** НИЧЬЯ! Все клетки заполнены. ***");
            }
        }
    }
}
