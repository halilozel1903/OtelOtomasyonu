using HotelManager.Data;

namespace HotelManager;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HotelManager");
        Directory.CreateDirectory(folder);
        var database = new HotelDatabase(Path.Combine(folder, "hotel.db"));

        using var signIn = new SignInForm(database);
        if (signIn.ShowDialog() == DialogResult.OK) Application.Run(new MainForm(database));
    }
}
