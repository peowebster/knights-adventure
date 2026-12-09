using System.Data;

public class Chessboard
{
    public int[,] board;
    private int width;
    private int height;

    public Chessboard(int width, int height)
    {
        this.width = width;
        this.height = height;
        board = new int[width,height];
        for(int i = 0; i < width; i++)
        {
            for(int j = 0; j < height; j++)
            {
                board[i,j] = 0;
            }
        }
    }

    public int getWidth()
    {
        return width;
    }
    public int getHeight()
    {
        return height;
    }

    public override string ToString()
    {
        bool squareParity = true;
        string output = "";

        for(int i = 0; i < width; i++)
        {
            output += Convert.ToChar(i + 97) + " ";
            for(int j = 0; j < height; j++)
            {
                if(board[i,j] == 0)
                {
                    if (squareParity)
                    {
                        output += "□ "; 
                        squareParity = false;
                    }
                    else
                    {
                        output += "■ "; 
                        squareParity = true;
                    }
                }
                if(board[i,j] == 1)
                {
                    output += "♞ ";
                    squareParity = !squareParity;
                }
                if(board[i,j] == -1)
                {
                    output += "  ";
                    squareParity = !squareParity;
                }
            }
            squareParity = !squareParity;
            output += "\n";
        }
        return output;
    }
}