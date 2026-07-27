namespace TicTacToe;
public class TicTacToe
{
    char currentPlayer = 'X';
    char [,] board = new char [3, 3];
    public void PlayGame()
    {
        // Here will start a magic of game
    }

    private void InitializeBoard()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                board[i, j] = '.';
            }
        }
    }
    
    private void PrintBoard()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                System.Console.Write(board[i, j]);
            }
            System.Console.WriteLine();
        }
    }

    private void SwitchPlayer()
    {
        currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
    }
}