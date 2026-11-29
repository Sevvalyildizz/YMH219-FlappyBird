using FlappyBirdGame.Controls;

namespace FlappyBirdGame;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlHeader;
    private Label lblScore;
    private Label lblHighScore;
    private Label lblLevel;
    private Label lblStatus;
    private Button btnRestart;
    private GameCanvas gameCanvas;
    private System.Windows.Forms.Timer gameTimer;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.pnlHeader = new Panel();
        this.lblScore = new Label();
        this.lblHighScore = new Label();
        this.lblLevel = new Label();
        this.lblStatus = new Label();
        this.btnRestart = new Button();
        this.gameCanvas = new GameCanvas();
        this.gameTimer = new System.Windows.Forms.Timer(this.components);

        this.pnlHeader.SuspendLayout();
        this.SuspendLayout();

        this.pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
        this.pnlHeader.Controls.Add(this.lblScore);
        this.pnlHeader.Controls.Add(this.lblHighScore);
        this.pnlHeader.Controls.Add(this.lblLevel);
        this.pnlHeader.Controls.Add(this.lblStatus);
        this.pnlHeader.Controls.Add(this.btnRestart);
        this.pnlHeader.Dock = DockStyle.Top;
        this.pnlHeader.Location = new Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new Size(820, 56);

        this.lblScore.AutoSize = true;
        this.lblScore.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        this.lblScore.ForeColor = Color.White;
        this.lblScore.Location = new Point(16, 17);
        this.lblScore.Name = "lblScore";
        this.lblScore.Text = "Skor: 0";

        this.lblHighScore.AutoSize = true;
        this.lblHighScore.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        this.lblHighScore.ForeColor = Color.Gold;
        this.lblHighScore.Location = new Point(135, 18);
        this.lblHighScore.Name = "lblHighScore";
        this.lblHighScore.Text = "En Yüksek: 0";

        this.lblLevel.AutoSize = true;
        this.lblLevel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        this.lblLevel.ForeColor = Color.LightSkyBlue;
        this.lblLevel.Location = new Point(290, 18);
        this.lblLevel.Name = "lblLevel";
        this.lblLevel.Text = "Seviye: 1";

        this.lblStatus.AutoSize = true;
        this.lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.lblStatus.ForeColor = Color.FromArgb(250, 204, 21);
        this.lblStatus.Location = new Point(405, 19);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Text = "Durum: Hazır";

        this.btnRestart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnRestart.BackColor = Color.FromArgb(22, 163, 74);
        this.btnRestart.FlatStyle = FlatStyle.Flat;
        this.btnRestart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.btnRestart.ForeColor = Color.White;
        this.btnRestart.Location = new Point(626, 10);
        this.btnRestart.Name = "btnRestart";
        this.btnRestart.Size = new Size(178, 36);
        this.btnRestart.TabStop = false;
        this.btnRestart.Text = "Yeni Oyun / Yeniden Başlat";
        this.btnRestart.UseVisualStyleBackColor = false;

        this.gameCanvas.Dock = DockStyle.Fill;
        this.gameCanvas.Location = new Point(0, 56);
        this.gameCanvas.Name = "gameCanvas";
        this.gameCanvas.Size = new Size(820, 524);

        this.gameTimer.Interval = 16;

        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(820, 580);
        this.Controls.Add(this.gameCanvas);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.KeyPreview = true;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Flappy Bird - YMH219";

        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        this.ResumeLayout(false);
    }
}
