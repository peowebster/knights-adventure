using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Transactions;

public class Program
{
    public static void Main(string[] args)
    {
        Chessboard chessboard = new Chessboard(8,8);
        Knight knight = new Knight(3,5);
        chessboard.board[knight.getX(), knight.getY()] = 1;

        bool quit = false;

        printChessboard(chessboard);
        while (!quit)
        {
            bool valid = true;
            int yMove;
            Console.Write("Enter Move, or press Q to quit: ");
            string move = Console.ReadLine();
            move = move.ToLower();

            try
            {
                yMove = Int32.Parse(move.Substring(1));
            }
            catch
            {
                yMove = 0;
                valid = false;
            }

            if (move == "q")
            {
                break;
            }
            else if (Convert.ToInt32(move[0]) - 97 >= chessboard.getWidth() || !valid || yMove > chessboard.getHeight())
            {
                Console.WriteLine("Invalid move - " + move + " is not a legal square");
            }
            else
            {
                int[] newSquare = parseMove(move);
                chessboard = moveKnight(chessboard, newSquare, knight);
                printChessboard(chessboard);
            }
        }
    }

    public static int[] parseMove(string move)
    {
        int row = Convert.ToInt32(move[0]) - 97;
        int col = Int32.Parse(move.Substring(1)) - 1;
        return [row,col];
    }

    public static Chessboard moveKnight(Chessboard chessboard, int[] square, Knight knight)
    {
        // doing it this way so i can black out already-visited squares later
        Chessboard output = chessboard;
        if (chessboard.board[square[0], square[1]] == -1)
        {
            Console.WriteLine("Square already visited!");
            return output;
        }

        for(int i = 0; i < chessboard.getWidth(); i++)
        {
            for(int j = 0; j < chessboard.getHeight(); j++)
            {
                if(output.board[i,j] == 1)
                {
                    output.board[i,j] = -1;
                }
            }
        }
        
        bool valid = knight.move(square);
        if (!valid)
        {
            Console.WriteLine("Invalid for this knight, no move made");
        }
        
        output.board[knight.getX(), knight.getY()] = 1;
        return output;
    }

    public static void printChessboard(Chessboard chessboard)
    {
        Console.WriteLine("  1 2 3 4 5 6 7 8");
        Console.WriteLine(chessboard);
    }
}
