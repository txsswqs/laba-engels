namespace GuessTheAnswer
{
    /// <summary>
    /// Класс с логикой игры "Крестики-нолики 10x10".
    /// Класс ничего не выводит на экран, поле рисует главный класс программы.
    /// </summary>
    public class TicTacToeGame
    {
        /// <summary>
        /// Размер поля.
        /// </summary>
        public const int BoardSize = 10;

        /// <summary>
        /// Сколько символов подряд нужно для победы.
        /// </summary>
        public const int WinLength = 5;

        /// <summary>
        /// Обозначение пустой клетки.
        /// </summary>
        public const char EmptyCell = '.';

        /// <summary>
        /// Обозначение первого игрока.
        /// </summary>
        public const char PlayerX = 'X';

        /// <summary>
        /// Обозначение второго игрока.
        /// </summary>
        public const char PlayerO = 'O';

        // Игровое поле
        private char[,] board;

        // Символ игрока, который ходит сейчас
        private char currentPlayer;

        // Сколько ходов уже сделано
        private int movesCount;

        /// <summary>
        /// Символ игрока, который ходит сейчас.
        /// </summary>
        public char CurrentPlayer
        {
            get { return currentPlayer; }
        }

        /// <summary>
        /// Конструктор. Создаёт пустое поле, первым ходит X.
        /// </summary>
        public TicTacToeGame()
        {
            board = new char[BoardSize, BoardSize];
            InitBoard();
            currentPlayer = PlayerX;
            movesCount = 0;
        }

        // Заполняет поле пустыми клетками
        private void InitBoard()
        {
            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    board[row, col] = EmptyCell;
                }
            }
        }

        /// <summary>
        /// Возвращает символ, который стоит в клетке.
        /// </summary>
        /// <param name="row">Номер строки (с 0).</param>
        /// <param name="col">Номер столбца (с 0).</param>
        /// <returns>Символ клетки.</returns>
        public char GetCell(int row, int col)
        {
            return board[row, col];
        }

        /// <summary>
        /// Проверяет, свободна ли клетка.
        /// </summary>
        /// <param name="row">Номер строки (с 0).</param>
        /// <param name="col">Номер столбца (с 0).</param>
        /// <returns>true, если клетка пустая.</returns>
        public bool IsCellEmpty(int row, int col)
        {
            return board[row, col] == EmptyCell;
        }

        /// <summary>
        /// Ставит символ текущего игрока в клетку.
        /// </summary>
        /// <param name="row">Номер строки (с 0).</param>
        /// <param name="col">Номер столбца (с 0).</param>
        public void ApplyMove(int row, int col)
        {
            board[row, col] = currentPlayer;
            movesCount++;
        }

        /// <summary>
        /// Передаёт ход другому игроку.
        /// </summary>
        public void SwitchPlayer()
        {
            if (currentPlayer == PlayerX)
            {
                currentPlayer = PlayerO;
            }
            else
            {
                currentPlayer = PlayerX;
            }
        }

        // Считает, сколько одинаковых символов подряд идёт от клетки (row, col) в направлении (dRow, dCol)
        private int CountInDirection(int row, int col, int dRow, int dCol, char symbol)
        {
            int count = 0;
            int r = row + dRow;
            int c = col + dCol;

            while (r >= 0 && r < BoardSize && c >= 0 && c < BoardSize && board[r, c] == symbol)
            {
                count++;
                r += dRow;
                c += dCol;
            }

            return count;
        }

        // Проверка победы. Проверяем только линии, проходящие через последний поставленный символ
        private bool CheckWin(int row, int col)
        {
            char symbol = board[row, col];

            // 4 направления: горизонталь, вертикаль, диагональ "\" и диагональ "/"
            int[,] directions = { { 0, 1 }, { 1, 0 }, { 1, 1 }, { 1, -1 } };

            for (int i = 0; i < directions.GetLength(0); i++)
            {
                int dRow = directions[i, 0];
                int dCol = directions[i, 1];

                // 1 (сама клетка) + символы в одну сторону + символы в противоположную сторону
                int total = 1
                    + CountInDirection(row, col, dRow, dCol, symbol)
                    + CountInDirection(row, col, -dRow, -dCol, symbol);

                if (total >= WinLength)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Проверяет, закончилась ли игра после последнего хода.
        /// </summary>
        /// <param name="row">Строка последнего хода (с 0).</param>
        /// <param name="col">Столбец последнего хода (с 0).</param>
        /// <returns>0 - игра продолжается, 1 - победа, 2 - ничья.</returns>
        public int CheckGameResult(int row, int col)
        {
            if (CheckWin(row, col))
            {
                return 1;
            }

            if (movesCount == BoardSize * BoardSize)
            {
                return 2;
            }

            return 0;
        }
    }
}
