using VehicleRentalSystem.Forms;

namespace VehicleRentalSystem;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Beklenmeyen hata olursa uygulama kapanmasın; kullanıcıya mesaj gösterilsin.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (s, e) => ShowError(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowError(e.ExceptionObject as Exception);

        Application.Run(new MainForm());
    }

    private static void ShowError(Exception ex)
    {
        try
        {
            File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "errors.log"),
                $"{DateTime.Now:s} {ex}{Environment.NewLine}");
        }
        catch { /* günlük yazılamazsa sessizce devam et */ }

        MessageBox.Show("Beklenmeyen bir sorun oluştu. İşleminiz tamamlanamadı, lütfen tekrar deneyin.",
            "Alers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
