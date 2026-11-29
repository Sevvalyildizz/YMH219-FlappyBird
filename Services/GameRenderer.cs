using System.Drawing.Drawing2D;
using FlappyBirdGame.Models;

namespace FlappyBirdGame.Services;

public class GameRenderer
{
    public void Render(Graphics graphics, GameEngine engine)
    {
        if (graphics == null || engine == null)
        {
            return;
        }

        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        DrawSky(graphics, engine.ArenaWidth, engine.PlayableHeight);
        DrawClouds(graphics, engine.ArenaWidth);
        DrawObstacles(graphics, engine.Obstacles);
        DrawGround(graphics, engine.ArenaWidth, engine.PlayableHeight, engine.GroundHeight);
        DrawPlayer(graphics, engine.Player);
        DrawOverlay(graphics, engine);
    }

    private static void DrawSky(Graphics g, int width, int playableHeight)
    {
        Rectangle skyRect = new(0, 0, Math.Max(1, width), Math.Max(1, playableHeight));
        using LinearGradientBrush skyBrush = new(
            skyRect,
            Color.FromArgb(113, 197, 238),
            Color.FromArgb(207, 239, 252),
            LinearGradientMode.Vertical);
        g.FillRectangle(skyBrush, skyRect);
    }

    private static void DrawClouds(Graphics g, int width)
    {
        using SolidBrush cloudBrush = new(Color.FromArgb(215, 255, 255, 255));
        int[] cloudPositions = { 70, 280, 510, 720 };
        foreach (int baseX in cloudPositions)
        {
            if (baseX > width)
            {
                continue;
            }

            int y = (baseX % 2 == 0) ? 55 : 90;
            g.FillEllipse(cloudBrush, baseX, y, 56, 30);
            g.FillEllipse(cloudBrush, baseX + 20, y - 12, 48, 34);
            g.FillEllipse(cloudBrush, baseX + 44, y + 2, 44, 26);
        }
    }

    private static void DrawObstacles(Graphics g, IReadOnlyList<Obstacle> obstacles)
    {
        using SolidBrush pipeBodyBrush = new(Color.FromArgb(76, 175, 80));
        using SolidBrush pipeHighlightBrush = new(Color.FromArgb(129, 199, 132));
        using SolidBrush pipeCapBrush = new(Color.FromArgb(56, 142, 60));
        using Pen borderPen = new(Color.FromArgb(27, 94, 32), 2f);

        foreach (Obstacle obstacle in obstacles)
        {
            DrawPipeSegment(g, obstacle.TopPipeRect, true, pipeBodyBrush, pipeHighlightBrush, pipeCapBrush, borderPen);
            DrawPipeSegment(g, obstacle.BottomPipeRect, false, pipeBodyBrush, pipeHighlightBrush, pipeCapBrush, borderPen);
        }
    }

    private static void DrawPipeSegment(
        Graphics g,
        Rectangle pipeRect,
        bool isTop,
        Brush bodyBrush,
        Brush highlightBrush,
        Brush capBrush,
        Pen borderPen)
    {
        if (pipeRect.Height <= 0 || pipeRect.Width <= 0)
        {
            return;
        }

        g.FillRectangle(bodyBrush, pipeRect);
        g.FillRectangle(highlightBrush, pipeRect.X + 8, pipeRect.Y, 10, pipeRect.Height);
        g.DrawRectangle(borderPen, pipeRect);

        int capHeight = Math.Min(22, pipeRect.Height);
        int capY = isTop ? pipeRect.Bottom - capHeight : pipeRect.Top;
        Rectangle capRect = new(pipeRect.X - 5, capY, pipeRect.Width + 10, capHeight);
        g.FillRectangle(capBrush, capRect);
        g.DrawRectangle(borderPen, capRect);
    }

    private static void DrawGround(Graphics g, int width, int playableHeight, int groundHeight)
    {
        using SolidBrush grassBrush = new(Color.FromArgb(104, 159, 56));
        using SolidBrush dirtBrush = new(Color.FromArgb(215, 191, 134));
        using Pen topBorderPen = new(Color.FromArgb(51, 105, 30), 3f);

        g.FillRectangle(grassBrush, 0, playableHeight, width, 16);
        g.FillRectangle(dirtBrush, 0, playableHeight + 16, width, Math.Max(0, groundHeight - 16));
        g.DrawLine(topBorderPen, 0, playableHeight, width, playableHeight);
    }

    private static void DrawPlayer(Graphics g, Player player)
    {
        Rectangle bounds = player.Bounds;
        using SolidBrush bodyBrush = new(Color.FromArgb(255, 202, 40));
        using SolidBrush wingBrush = new(Color.FromArgb(245, 127, 23));
        using SolidBrush beakBrush = new(Color.FromArgb(230, 81, 0));
        using Pen outlinePen = new(Color.FromArgb(121, 85, 72), 2f);

        g.FillEllipse(bodyBrush, bounds);
        g.DrawEllipse(outlinePen, bounds);

        Rectangle wingRect = new(bounds.X + 6, bounds.Y + 13, 16, 10);
        g.FillEllipse(wingBrush, wingRect);
        g.DrawEllipse(outlinePen, wingRect);

        Rectangle eyeRect = new(bounds.X + 22, bounds.Y + 6, 9, 9);
        g.FillEllipse(Brushes.White, eyeRect);
        g.DrawEllipse(Pens.Black, eyeRect);
        g.FillEllipse(Brushes.Black, bounds.X + 26, bounds.Y + 9, 4, 4);

        Point[] beakPoints =
        {
            new(bounds.Right - 2, bounds.Y + 13),
            new(bounds.Right + 10, bounds.Y + 17),
            new(bounds.Right - 2, bounds.Y + 22)
        };
        g.FillPolygon(beakBrush, beakPoints);
        g.DrawPolygon(outlinePen, beakPoints);
    }

    private static void DrawOverlay(Graphics g, GameEngine engine)
    {
        if (engine.State.Status == GameStatus.Running)
        {
            return;
        }

        string title = engine.State.Status == GameStatus.Ready
            ? "HAZIR"
            : "GAME OVER";

        string subtitle = engine.State.Status == GameStatus.Ready
            ? "Başlamak ve zıplamak için SPACE tuşuna basın"
            : $"Skor: {engine.State.Score}  |  En Yüksek Skor: {engine.State.HighScore}\nYeniden başlamak için 'Yeni Oyun' butonuna tıklayın veya R tuşuna basın";

        Rectangle boxRect = new(
            (engine.ArenaWidth - 460) / 2,
            (engine.PlayableHeight - 135) / 2,
            460,
            135);

        using SolidBrush panelBrush = new(Color.FromArgb(215, 25, 35, 48));
        using Pen panelBorder = new(Color.White, 2f);
        using Font titleFont = new("Segoe UI", 22F, FontStyle.Bold);
        using Font subFont = new("Segoe UI", 10.5F, FontStyle.Regular);
        using StringFormat centerFormat = new()
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        g.FillRectangle(panelBrush, boxRect);
        g.DrawRectangle(panelBorder, boxRect);

        Rectangle titleRect = new(boxRect.X, boxRect.Y + 12, boxRect.Width, 44);
        Rectangle subRect = new(boxRect.X + 12, boxRect.Y + 58, boxRect.Width - 24, 65);

        Brush titleBrush = engine.State.Status == GameStatus.GameOver ? Brushes.OrangeRed : Brushes.Gold;
        g.DrawString(title, titleFont, titleBrush, titleRect, centerFormat);
        g.DrawString(subtitle, subFont, Brushes.White, subRect, centerFormat);
    }
}
