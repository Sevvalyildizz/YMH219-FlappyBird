using FlappyBirdGame.Models;

namespace FlappyBirdGame.Services;

public class GameEngine
{
    private const int ObstacleCount = 3;
    private const int PipeWidth = 68;
    private const int PipeSpacing = 290;
    private const int DefaultGapHeight = 148;
    private const int MinTopMargin = 55;
    private const int MinBottomMargin = 55;

    private readonly Random _random = new();
    private readonly List<Obstacle> _obstacles = new();

    public int ArenaWidth { get; private set; }
    public int ArenaHeight { get; private set; }
    public int GroundHeight { get; } = 70;
    public int PlayableHeight => Math.Max(220, ArenaHeight - GroundHeight);

    public Player Player { get; }
    public GameState State { get; }
    public IReadOnlyList<Obstacle> Obstacles => _obstacles.AsReadOnly();

    public GameEngine(int arenaWidth, int arenaHeight)
    {
        ArenaWidth = Math.Max(400, arenaWidth);
        ArenaHeight = Math.Max(360, arenaHeight);

        Player = new Player(140, PlayableHeight / 2f - 15);
        State = new GameState(4.0f);

        ResetGame();
    }

    public void ResizeArena(int newWidth, int newHeight)
    {
        ArenaWidth = Math.Max(400, newWidth);
        ArenaHeight = Math.Max(360, newHeight);

        if (State.Status == GameStatus.Ready)
        {
            ResetGame();
        }
    }

    public void ResetGame()
    {
        State.Reset();
        Player.Reset(140, PlayableHeight / 2f - Player.Height / 2f);
        InitializeObstacles();
    }

    public void StartAndJump()
    {
        if (State.Status == GameStatus.GameOver)
        {
            return;
        }

        if (State.Status == GameStatus.Ready)
        {
            State.Start();
        }

        Player.Jump();
    }

    public void Update()
    {
        if (State.Status != GameStatus.Running)
        {
            return;
        }

        Player.ApplyPhysics();
        Player.ClampToCeiling(0);

        UpdateObstacles();
        CheckScore();
        CheckCollisions();
    }

    private void InitializeObstacles()
    {
        _obstacles.Clear();
        float firstPipeX = Math.Max(ArenaWidth + 60, 520);

        for (int i = 0; i < ObstacleCount; i++)
        {
            float startX = firstPipeX + (i * PipeSpacing);
            int gapY = GenerateRandomGapY(DefaultGapHeight);
            _obstacles.Add(new Obstacle(startX, PipeWidth, gapY, DefaultGapHeight, PlayableHeight));
        }
    }

    private void UpdateObstacles()
    {
        foreach (Obstacle obstacle in _obstacles)
        {
            obstacle.MoveLeft(State.CurrentSpeed);
        }

        float rightmostX = _obstacles.Max(item => item.X);
        foreach (Obstacle obstacle in _obstacles)
        {
            if (obstacle.IsOffScreen())
            {
                float nextX = Math.Max(ArenaWidth + 40, rightmostX + PipeSpacing);
                int nextGapY = GenerateRandomGapY(DefaultGapHeight);
                obstacle.Reset(nextX, nextGapY, DefaultGapHeight, PlayableHeight);
                rightmostX = nextX;
            }
        }
    }

    private void CheckScore()
    {
        foreach (Obstacle obstacle in _obstacles)
        {
            if (!obstacle.IsScored && obstacle.X + obstacle.Width < Player.X)
            {
                obstacle.IsScored = true;
                State.IncrementScore();
                UpdateLevelAndSpeed();
            }
        }
    }

    private void UpdateLevelAndSpeed()
    {
        int newLevel = 1 + (State.Score / 5);
        float newSpeed = Math.Min(9.5f, State.BaseSpeed + ((newLevel - 1) * 0.65f));
        State.UpdateDifficulty(newLevel, newSpeed);
    }

    private void CheckCollisions()
    {
        Rectangle playerBounds = Player.Bounds;
        playerBounds.Inflate(-3, -3);

        if (playerBounds.Bottom >= PlayableHeight)
        {
            State.EndGame();
            return;
        }

        foreach (Obstacle obstacle in _obstacles)
        {
            if (playerBounds.IntersectsWith(obstacle.TopPipeRect) ||
                playerBounds.IntersectsWith(obstacle.BottomPipeRect))
            {
                State.EndGame();
                return;
            }
        }
    }

    private int GenerateRandomGapY(int gapHeight)
    {
        int maxGapY = Math.Max(MinTopMargin + 20, PlayableHeight - gapHeight - MinBottomMargin);
        return _random.Next(MinTopMargin, maxGapY);
    }
}
