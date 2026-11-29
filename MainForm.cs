using FlappyBirdGame.Models;
using FlappyBirdGame.Services;

namespace FlappyBirdGame;

public partial class MainForm : Form
{
    private readonly GameEngine _engine;
    private readonly GameRenderer _renderer;
    private bool _spacePressed;

    public MainForm()
    {
        InitializeComponent();

        _engine = new GameEngine(gameCanvas.ClientSize.Width, gameCanvas.ClientSize.Height);
        _renderer = new GameRenderer();

        BindEvents();
        UpdateHud();
    }

    private void BindEvents()
    {
        gameCanvas.Paint += GameCanvas_Paint;
        gameCanvas.Resize += GameCanvas_Resize;
        gameTimer.Tick += GameTimer_Tick;
        btnRestart.Click += BtnRestart_Click;

        this.KeyDown += MainForm_KeyDown;
        this.KeyUp += MainForm_KeyUp;
    }

    private void GameCanvas_Resize(object? sender, EventArgs e)
    {
        if (gameCanvas.ClientSize.Width > 0 && gameCanvas.ClientSize.Height > 0)
        {
            _engine.ResizeArena(gameCanvas.ClientSize.Width, gameCanvas.ClientSize.Height);
            gameCanvas.Invalidate();
        }
    }

    private void GameCanvas_Paint(object? sender, PaintEventArgs e)
    {
        _renderer.Render(e.Graphics, _engine);
    }

    private void GameTimer_Tick(object? sender, EventArgs e)
    {
        _engine.Update();
        UpdateHud();
        gameCanvas.Invalidate();

        if (_engine.State.Status == GameStatus.GameOver)
        {
            gameTimer.Stop();
        }
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space && !_spacePressed)
        {
            _spacePressed = true;
            e.SuppressKeyPress = true;

            if (_engine.State.Status == GameStatus.GameOver)
            {
                return;
            }

            if (!gameTimer.Enabled)
            {
                gameTimer.Start();
            }

            _engine.StartAndJump();
            UpdateHud();
            gameCanvas.Invalidate();
        }
        else if (e.KeyCode == Keys.R && _engine.State.Status == GameStatus.GameOver)
        {
            RestartGame();
        }
    }

    private void MainForm_KeyUp(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space)
        {
            _spacePressed = false;
        }
    }

    private void BtnRestart_Click(object? sender, EventArgs e)
    {
        RestartGame();
    }

    private void RestartGame()
    {
        gameTimer.Stop();
        _spacePressed = false;
        _engine.ResetGame();
        UpdateHud();
        gameCanvas.Invalidate();
        this.ActiveControl = null;
    }

    private void UpdateHud()
    {
        lblScore.Text = $"Skor: {_engine.State.Score}";
        lblHighScore.Text = $"En Yüksek: {_engine.State.HighScore}";
        lblLevel.Text = $"Seviye: {_engine.State.Level}";

        if (_engine.State.Status == GameStatus.Ready)
        {
            lblStatus.Text = "Durum: Hazır (Space ile başla)";
            lblStatus.ForeColor = Color.FromArgb(250, 204, 21);
        }
        else if (_engine.State.Status == GameStatus.Running)
        {
            lblStatus.Text = "Durum: Oynanıyor";
            lblStatus.ForeColor = Color.FromArgb(74, 222, 128);
        }
        else
        {
            lblStatus.Text = "Durum: Game Over";
            lblStatus.ForeColor = Color.FromArgb(248, 113, 113);
        }
    }
}
