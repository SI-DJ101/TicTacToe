namespace TicTacToe
{
    public class Player
    {
        public char Symbol { get; private set; }

        public Player(char symbol)
        {
            Symbol = symbol;
        }

        public override ToString()
        {
            return string.Format(GameTexts.PlayerRepresentation, Symbol);
        }
    }
}
