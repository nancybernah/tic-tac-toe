namespace TicTacToe;
internal class Program
{
    static char [] board = new char[25];
    static char currentPlayer = 'X';
    private static void Main(string[] args)
    {
        int position = 0;
        InitializeBoard();
        bool ContinuePlay = true;
        do
        {  
            Console.Clear();  
            OutputBoard();  
            Console.SetCursorPosition(0, 0);
            Console.WriteLine($"Current player: {currentPlayer}");
            var key = Console.ReadKey(true);
            switch(key.Key)
        {
            case ConsoleKey.UpArrow:
            if (position > 4)
            {
                position = position -5;
            }
            break;
            case ConsoleKey.DownArrow:
             if (position <20)
            {
                position = position + 5;
            }
            break;
            case ConsoleKey.LeftArrow:
             if (position > 0 && position % 5 != 0)
            {
                position = position -1;
            }
            break;
            case ConsoleKey.RightArrow:
             if (position <24 && (position + 1) % 5 != 0)
            {
                position = position +1;
            }
            break;
            case ConsoleKey.Enter:
            if (board[position] == ' ')
            {
                board[position] = currentPlayer;
                if (IsGameWon())
                {
                    Console.Clear();
                    OutputBoard();
                    Console.Write($"{currentPlayer} wins!");
                    ContinuePlay = false;
                }
                else if (IsGameDraw())
                {
                    Console.Clear();
                    OutputBoard();
                    Console.Write("draw!");
                    ContinuePlay = false;
                }
                else  
                {
                    SwitchPlayer();
                }
            }
            break;
            case ConsoleKey.Escape:
            ContinuePlay = false;
            break;
            default:
            break;
        }
    }while (ContinuePlay);
}
    public static void InitializeBoard()
    {
         for (var index = 0; index < board.Length; index ++)
        {
            board[index] = ' ';
        }
    }
    private static void OutputBoard()
    {
        Console.SetCursorPosition(0,0);
        Console.Write($@"
        Tic Tac Toe

           {board[0]}| {board[1]} | {board[2]}  |  {board[3]}|  {board[4]}
         ---┌───┐----┌───┐---
           {board[5]}| {board[6]} | {board[7]}  | {board[8]} |  {board[9]}
         ---┌───┐----┌───┐---
           {board[10]}| {board[11]} | {board[12]}  | {board[13]} |   {board[14]}
         ---┌───┐----┌───┐---
           {board[15]}|  {board[16]}|  {board[17]} |  {board[18]}|   {board[19]}
         ---┌───┐----┌───┐---
           {board[20]}| {board[21]} |  {board[22]} |  {board[23]}|   {board[24]}    

        Controls:
        -left/up/down/right arrow keys: move cursor
        -enter:mark
        -escape: quit
        ");
        
    }
    private static void SwitchPlayer()
    {
        currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
    }
    private static bool HasColumnWin()
    {
        return (board[0] == currentPlayer && board[5] == currentPlayer && board[10] == currentPlayer  && board[15] == currentPlayer  && board[20] == currentPlayer)||
        (board[1] == currentPlayer && board[6] == currentPlayer && board[11] == currentPlayer  && board[16] == currentPlayer  && board[21] == currentPlayer) || 
        (board[2] == currentPlayer && board[7] == currentPlayer && board[12] == currentPlayer  && board[17] == currentPlayer  && board[22] == currentPlayer) || 
        (board[3] == currentPlayer && board[8] == currentPlayer && board[13] == currentPlayer  && board[18] == currentPlayer  && board[23] == currentPlayer) || 
        (board[4] == currentPlayer && board[9] == currentPlayer && board[14] == currentPlayer  && board[19] == currentPlayer  && board[24] == currentPlayer);
    }
    private static bool HasRowWin()
    {
        return (board[0] == currentPlayer && board[1] == currentPlayer && board[2] == currentPlayer && board[3] == currentPlayer && board[4] == currentPlayer) ||
        (board[5] == currentPlayer && board[6] == currentPlayer && board[7] == currentPlayer && board[8] == currentPlayer && board[9] == currentPlayer) || 
        (board[10] == currentPlayer && board[11] == currentPlayer && board[12] == currentPlayer && board[13] == currentPlayer && board[14] == currentPlayer) ||
        (board[15] == currentPlayer && board[16] == currentPlayer && board[17] == currentPlayer && board[18] == currentPlayer && board[19] == currentPlayer) ||
        (board[20] == currentPlayer && board[21] == currentPlayer && board[22] == currentPlayer && board[23] == currentPlayer && board[24] == currentPlayer);
    }
    private static bool HasDiagonalWin()
    {
        return (board[0] == currentPlayer && board[6] == currentPlayer && board[12] == currentPlayer && board[18] == currentPlayer && board[24] == currentPlayer) ||
        (board[4] == currentPlayer && board[8] == currentPlayer && board[12] == currentPlayer && board[16] == currentPlayer && board[20] == currentPlayer);
    }
    private static bool IsGameWon()
    {
        return HasColumnWin() || HasRowWin() || HasDiagonalWin();
    }
    private static bool IsGameDraw()
    {
        return board[0] != ' ' && board[3] != ' ' && board[6] != ' ' &&
        board[1] != ' ' && board[4] != ' ' && board[7] != ' ' &&
        board[2] != ' ' && board[5] != ' ' && board[8] != ' ' &&
        board[9] != ' ' && board[10] != ' ' && board[11] != ' ' &&
        board[12] != ' ' && board[13] != ' ' && board[14] != ' ' &&
        board[15] != ' ' && board[16] != ' ' && board[17] != ' ' &&
        board[18] != ' ' && board[19] != ' ' && board[20] != ' ' &&
        board[21] != ' ' && board[22] != ' ' && board[23] != ' ' && board[24] != ' ';
    }

}