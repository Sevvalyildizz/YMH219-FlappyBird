namespace FlappyBirdGame.Services;

public class HighScoreService
{
    private readonly string _filePath;

    public HighScoreService(string? filePath = null)
    {
        _filePath = string.IsNullOrWhiteSpace(filePath)
            ? Path.Combine(AppContext.BaseDirectory, "highscore.txt")
            : filePath;
    }

    public int LoadHighScore()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return 0;
            }

            string content = File.ReadAllText(_filePath).Trim();
            if (int.TryParse(content, out int value) && value >= 0)
            {
                return value;
            }

            return 0;
        }
        catch
        {
            return 0;
        }
    }

    public void SaveHighScore(int highScore)
    {
        if (highScore < 0)
        {
            return;
        }

        try
        {
            File.WriteAllText(_filePath, highScore.ToString());
        }
        catch
        {
        }
    }
}
