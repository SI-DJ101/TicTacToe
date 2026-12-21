namespace TicTacToe
{
    public static class GameTexts
    {
        public const char SymbolX = 'X';
        public const char SymbolO = 'O';
        public const string ConfirmYes = "yes";
        public const string PlayerRepresentation = "Player {0}";
        public const string PromptPlayerMove = "Player {0}, your move: ";
        public const string PromptRow = "Select row (1-3): ";
        public const string PromptColumn = "Select column (1-3): ";
        public const string GameTie = "It's a tie!";
        public const string GameWin = "Player {0} wins!";
        public const string PromptPlayAgain = "Do you want to play again? (yes/no): ";
        public const string ErrorInvalidInputOrOccupied = "Invalid input or the field is already taken. Try again.";
        public const string ErrorInputRange = "Please enter a number from {0} to {1}.";

    }
}
