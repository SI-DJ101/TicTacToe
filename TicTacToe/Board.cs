namespace TicTacToe;

public class Board
{
    private char[,] board;
    private const int Size = 3;

    public Board()
    {
        board = new char[Size, Size];

        InitializeBoard();
    }

    public void InitializeBoard()
    {
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                board[i, j] = '.';
            }
        }
    }

    public void PrintBoard()
    {
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                Console.Write(board[i, j]);
            }
            Console.WriteLine();
        }
    }

    public char[,] GetBoard()
    {
        return board;
    }

    public void SetMove(int row, int col, char player)
    {
        if (row >= 0 && row < Size && col >= 0 && col < Size)
        {
            board[row, col] = player;
        }
    }

    public bool IsFieldEmpty(int row, int col)
    {
        return board[row, col] == '.';
    }
}
