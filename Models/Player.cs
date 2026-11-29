namespace FlappyBirdGame.Models;

public class Player
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public int Width { get; }
    public int Height { get; }
    public float VelocityY { get; private set; }
    public float Gravity { get; set; }
    public float JumpStrength { get; set; }
    public float MaxFallSpeed { get; set; }

    public Rectangle Bounds => new((int)X, (int)Y, Width, Height);

    public Player(float startX, float startY, int width = 38, int height = 30)
    {
        Width = width;
        Height = height;
        Gravity = 0.52f;
        JumpStrength = -8.6f;
        MaxFallSpeed = 11.5f;
        Reset(startX, startY);
    }

    public void Jump()
    {
        VelocityY = JumpStrength;
    }

    public void ApplyPhysics()
    {
        VelocityY += Gravity;
        if (VelocityY > MaxFallSpeed)
        {
            VelocityY = MaxFallSpeed;
        }

        Y += VelocityY;
    }

    public void ClampToCeiling(float minY)
    {
        if (Y < minY)
        {
            Y = minY;
            if (VelocityY < 0)
            {
                VelocityY = 0;
            }
        }
    }

    public void Reset(float startX, float startY)
    {
        X = startX;
        Y = startY;
        VelocityY = 0;
    }
}
