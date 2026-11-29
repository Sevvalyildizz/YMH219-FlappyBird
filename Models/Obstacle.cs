namespace FlappyBirdGame.Models;

public class Obstacle
{
    public float X { get; private set; }
    public int Width { get; }
    public int GapY { get; private set; }
    public int GapHeight { get; private set; }
    public int PlayableHeight { get; private set; }
    public bool IsScored { get; set; }

    public Rectangle TopPipeRect => new((int)X, 0, Width, Math.Max(0, GapY));

    public Rectangle BottomPipeRect
    {
        get
        {
            int bottomStart = GapY + GapHeight;
            int bottomHeight = Math.Max(0, PlayableHeight - bottomStart);
            return new Rectangle((int)X, bottomStart, Width, bottomHeight);
        }
    }

    public Obstacle(float startX, int width, int gapY, int gapHeight, int playableHeight)
    {
        Width = width;
        Reset(startX, gapY, gapHeight, playableHeight);
    }

    public void MoveLeft(float speed)
    {
        X -= speed;
    }

    public bool IsOffScreen()
    {
        return X + Width < 0;
    }

    public void Reset(float newX, int newGapY, int newGapHeight, int playableHeight)
    {
        X = newX;
        GapY = newGapY;
        GapHeight = newGapHeight;
        PlayableHeight = playableHeight;
        IsScored = false;
    }
}
