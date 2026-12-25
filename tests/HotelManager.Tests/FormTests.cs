using System.Drawing.Imaging;
using System.Runtime.ExceptionServices;
using HotelManager.Data;

namespace HotelManager.Tests;

/// <summary>
/// Opens the real forms with a database of their own. The pictures for the README are taken here too:
/// set SCREENSHOTS to a folder to get them.
/// </summary>
public sealed class FormTests : IDisposable
{
    private readonly string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
    private readonly HotelDatabase database;
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);

    public FormTests() => database = new HotelDatabase(path);

    public void Dispose() => File.Delete(path);

    [Fact]
    public void TheFirstStartCreatesTheAccount() => OnUiThread(() =>
    {
        using (var form = Open(new SignInForm(database)))
        {
            form.UserName.Text = "halil";
            form.Password.Text = "short";
            form.Submit.PerformClick();
            Assert.Contains("8 characters", form.Problem.Text);

            form.Password.Text = "long-enough";
            form.Submit.PerformClick();
            Assert.Equal(DialogResult.OK, form.DialogResult);
        }

        using var second = Open(new SignInForm(database));
        second.UserName.Text = "halil";
        second.Password.Text = "wrong-password";
        second.Submit.PerformClick();
        Assert.Contains("wrong", second.Problem.Text);
        Screenshot(second, "sign-in");
    });

    [Fact]
    public void TheMenuOpens() => OnUiThread(() =>
    {
        using var form = Open(new MainForm(database));
        Screenshot(form, "menu");
        Open(new NewsForm()).Dispose();
        Open(new MusicForm()).Dispose();
    });

    [Fact]
    public void BooksTheChosenRooms() => OnUiThread(() =>
    {
        database.Book(new Guest("Grace", "Hopper", "Female", ""), [2, 7], 90, Today, Today.AddDays(2));
        using var form = Open(new BookingForm(database));
        Assert.Equal(Ui.Taken, form.Rooms[2].BackColor);

        form.Rooms[2].PerformClick();
        form.Rooms[4].PerformClick();
        form.Rooms[5].PerformClick();
        form.Fields.Show(new Guest("Ada", "Lovelace", "Female", "1815"), 120, Today, Today.AddDays(1));
        Assert.Equal(Ui.Taken, form.Rooms[2].BackColor);
        Assert.Equal(Ui.Chosen, form.Rooms[4].BackColor);
        Screenshot(form, "booking");

        form.Book.PerformClick();
        Assert.Equal([2, 4, 5, 7], database.TakenRooms(Today, Today.AddDays(1)).Order());
        Assert.Equal(Ui.Taken, form.Rooms[4].BackColor);
        Assert.Equal("", form.Fields.FirstName.Text);
    });

    [Fact]
    public void ChangesTheStayThatIsSelected() => OnUiThread(() =>
    {
        database.Book(new Guest("Ada", "Lovelace", "Female", "1815"), [4], 120, Today, Today.AddDays(1));
        database.Book(new Guest("Alan", "Turing", "Male", "1912"), [1], 80, Today, Today.AddDays(4));
        database.Book(new Guest("Grace", "Hopper", "Female", "1906"), [2], 95.5m, Today, Today.AddDays(2));
        using var form = Open(new GuestsForm(database));
        Assert.False(form.Save.Enabled);

        form.Search.Text = "turing";
        form.List.Items.Cast<ListViewItem>().Single().Selected = true;
        Assert.Equal("Alan", form.Fields.FirstName.Text);

        form.Room.Value = 9;
        form.Save.PerformClick();
        Assert.Equal(9, database.Stays("Turing").Single().Room);

        form.Search.Text = "";
        Assert.Equal(3, form.List.Items.Count);
        Screenshot(form, "guests");
    });

    private static T Open<T>(T form) where T : Form
    {
        form.Show();
        Application.DoEvents();
        return form;
    }

    private static void Screenshot(Form form, string name)
    {
        if (Environment.GetEnvironmentVariable("SCREENSHOTS") is not { Length: > 0 } folder) return;
        Directory.CreateDirectory(folder);
        Application.DoEvents();
        using var picture = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(picture, new Rectangle(Point.Empty, form.Size));
        picture.Save(Path.Combine(folder, name + ".png"), ImageFormat.Png);
    }

    /// <summary>Windows Forms needs a single-threaded apartment, which test threads are not.</summary>
    private static void OnUiThread(Action action)
    {
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                Application.EnableVisualStyles();
                action();
            }
            catch (Exception exception)
            {
                failure = ExceptionDispatchInfo.Capture(exception);
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        failure?.Throw();
    }
}
