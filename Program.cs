namespace FlappyBirdGame;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += Application_ThreadException;

        try
        {
            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Oyun başlatılırken beklenmeyen bir hata oluştu:\n{ex.Message}",
                "Kritik Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
    {
        MessageBox.Show(
            $"Oyun çalışırken bir hata oluştu:\n{e.Exception.Message}",
            "Uygulama Hatası",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
