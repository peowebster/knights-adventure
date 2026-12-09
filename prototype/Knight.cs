public class Knight
{
    private int X;
    private int Y;

    public Knight(int x, int y)
    {
        X = x;
        Y = y;
    }

    public bool move(int[] square)
    {
        int xChange = Math.Abs(X-square[0]);
        int yChange = Math.Abs(Y-square[1]);

        if((xChange == 2 && yChange == 1) || (xChange == 1 && yChange == 2))
        {
            X = square[0];
            Y = square[1];
            return true;
        }
        else
        {
            return false;
        }
    }

    public int getX()
    {
        return X;
    }

    public int getY()
    {
        return Y;
    }

    public override string ToString()
    {
        return "Knight at (" + X + ", " + Y + ")";
    }
}