using System;

namespace TicTacToe;
public class TicTacToe
{
    char currentPlayer = 'X';
    char [,] board = new char [3, 3];
    public void PlayGame()
    {
        bool playAgain = true;
        
        while (playAgain)
        {
            bool isWinner = false;
            bool isTie = false;
    
            InitializeBoard();
    
            do
            {
                Console.Clear();
                PrintBoard();
                TakeTurn();
                isWinner = CheckForWinner();
    
                if (isWinner)
                {
                    Console.Clear();
                    PrintBoard();
                    Console.WriteLine($"Congratulations player {currentPlayer}. You won!");
                    break;
                }
    
                isTie = CheckForTie();
                if (isTie)
                {
                    Console.Clear();
                    PrintBoard();
                    Console.WriteLine($"Game over! It's a tie.");
                    break;
                }
    
                SwitchPlayer();
    
            } while (!isWinner && !isTie);

            playAgain = AskToPlayAgain();
        }
    }

    private bool AskToPlayAgain()
    {
        Console.WriteLine("Would you like to try again? (yes/no)");

        var answer = Console.ReadLine()?.ToLower();
        return answer == "tak";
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
                Console.Write(board[i, j]);
            }
            Console.WriteLine();
        }
    }

    private void SwitchPlayer()
    {
        currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
    }

    private void TakeTurn()
    {
        int row = -1, column = -1;
        bool isValidInput = false;

        while(!isValidInput)
        {
            Console.WriteLine($"Player {currentPlayer}");
            Console.WriteLine("Select row (1-3): ");
            isValidInput = int.TryParse(Console.ReadLine(), out row) && row >= 1 && row <= 3;

            if (isValidInput)
            {
                Console.WriteLine("Select column (1-3)");
                isValidInput = int.TryParse(Console.ReadLine(), out column) && column >= 1 && column <= 3;
            }

            if (!isValidInput || board[row - 1, column - 1] != '.')
            {
                Console.WriteLine("Selected position is wrong. Try again");
                isValidInput = false;
            }
        }

        // Update board
        board[row - 1, column -1] = currentPlayer;
    }

    private bool CheckForWinner()
    {
        for (int i = 0; i < 3; i++)
        {
            if ((board[i, 0] == currentPlayer && board[i, 1] == currentPlayer && board[i, 2] == currentPlayer) 
                || (board[0, i] == currentPlayer && board[1, i] == currentPlayer && board[2, i] == currentPlayer))
            {
                return true;
            }
        }

        if ((board[0, 0] == currentPlayer && board[1, 1] == currentPlayer && board[2, 2] == currentPlayer)
            || (board[0,2] == currentPlayer && board[1, 1] == currentPlayer && board[2, 0] == currentPlayer))
        {
            return true;
        }

        return false;
    }

    private bool CheckForTie()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if(board[i, j] == '.')
                {
                    return false;
                }
            }
        }

        return true;
    }
}