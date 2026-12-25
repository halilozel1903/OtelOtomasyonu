using HotelManager.Data;

namespace HotelManager;

/// <summary>The menu. Each button opens a window.</summary>
internal sealed class MainForm : Form
{
    public MainForm(HotelDatabase database)
    {
        this.Style("Hotel Manager", 560, 380);
        Padding = new Padding(16);

        var grid = new TableLayoutPanel { ColumnCount = 2, RowCount = 2, Dock = DockStyle.Fill };
        for (var i = 0; i < 2; i++)
        {
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        }
        grid.Controls.Add(MenuButton("New booking", () => new BookingForm(database)));
        grid.Controls.Add(MenuButton("Guests", () => new GuestsForm(database)));
        grid.Controls.Add(MenuButton("News", () => new NewsForm()));
        grid.Controls.Add(MenuButton("Music", () => new MusicForm()));
        Controls.Add(grid);
    }

    private Button MenuButton(string text, Func<Form> form)
    {
        var button = Ui.Button(text, Ui.Accent, (_, _) => form().Show(this));
        button.Font = new Font(Font.FontFamily, 15F, FontStyle.Bold);
        button.Margin = new Padding(8);
        return button;
    }
}
