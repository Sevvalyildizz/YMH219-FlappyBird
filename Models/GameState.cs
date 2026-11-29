namespace FlappyBirdGame.Models;

public enum GameStatus
{
    Ready,
    Running,
    GameOver
}

public class GameState
{
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int Level { get; private set; }
    public float BaseSpeed { get; }
    public float CurrentSpeed { get; private set; }
    public GameStatus Status { get; private set; }

    public GameState(float baseSpeed = 4.0f)
    {
        BaseSpeed = baseSpeed;
        HighScore = 0;
        Reset();
    }

    public void Reset()
    {
        Score = 0;
        Level = 1;
        CurrentSpeed = BaseSpeed;
        Status = GameStatus.Ready;
    }

    public void Start()
    {
        Status = GameStatus.Running;
    }

    public void EndGame()
    {
        Status = GameStatus.GameOver;
        if (Score > HighScore)
        {
            HighScore = Score;
        }
    }

    public void IncrementScore()
    {
        Score++;
        if (Score > HighScore)
        {
            HighScore = Score;
        }
    }

    public void SetHighScore(int highScore)
    {
        if (highScore > HighScore)
        {
            HighScore = highScore;
        }
    }

    public void UpdateDifficulty(int level, float speed)
    {
        Level = Math.Max(1, level);
        CurrentSpeed = Math.Max(BaseSpeed, speed);
    }
}
