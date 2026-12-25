using HotelManager.Data;

namespace HotelManager;

/// <summary>Lists the stays, and searches, changes and deletes them.</summary>
internal sealed class GuestsForm : Form
{
    private readonly HotelDatabase database;
    internal readonly GuestFields Fields = new() { Dock = DockStyle.Top };
    internal readonly NumericUpDown Room = new() { Minimum = 1, Maximum = HotelDatabase.RoomCount };
    internal readonly TextBox Search = new() { PlaceholderText = "Search by name", Dock = DockStyle.Top };
    internal readonly ListView List = new()
    {
        View = View.Details, FullRowSelect = true, MultiSelect = false, HideSelection = false, Dock = DockStyle.Fill,
    };
    internal readonly Button Save;
    internal readonly Button Delete;

    public GuestsForm(HotelDatabase database)
    {
        this.database = database;
        this.Style("Guests", 1080, 520);
        Padding = new Padding(16);

        foreach (var (text, width) in new[]
                 {
                     ("Guest", 170), ("Room", 60), ("Check-in", 100), ("Check-out", 100), ("Price", 90), ("ID number", 120),
                 })
            List.Columns.Add(text, width);

        Fields.AddField("Room", Room);
        Save = Ui.Button("Save", Ui.Accent, OnSave);
        Delete = Ui.Button("Delete", Ui.Taken, OnDelete);
        var buttons = new TableLayoutPanel { ColumnCount = 2, Dock = DockStyle.Bottom, Height = 52 };
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        buttons.Controls.Add(Save);
        buttons.Controls.Add(Delete);
        var left = new Panel { Dock = DockStyle.Left, Width = 360, Padding = new Padding(0, 0, 16, 0) };
        left.Controls.AddRange([Fields, buttons]);

        var space = new Panel { Dock = DockStyle.Top, Height = 8 };
        // Docked controls are placed from the last to the first.
        Controls.AddRange([List, space, Search, left]);

        Search.TextChanged += (_, _) => Reload();
        List.SelectedIndexChanged += (_, _) => ShowSelected();
        Activated += (_, _) => Reload();
        Reload();
    }

    private Stay? Selected => List.SelectedItems.Count == 0 ? null : (Stay)List.SelectedItems[0].Tag!;

    private void Reload()
    {
        var selected = Selected?.Id;
        List.BeginUpdate();
        List.Items.Clear();
        foreach (var stay in database.Stays(Search.Text))
        {
            string[] cells =
            [
                stay.Guest.FullName, stay.Room.ToString(), stay.CheckIn.ToShortDateString(),
                stay.CheckOut.ToShortDateString(), stay.Price.ToString("N2"), stay.Guest.IdNumber,
            ];
            List.Items.Add(new ListViewItem(cells) { Tag = stay, Selected = stay.Id == selected });
        }
        List.EndUpdate();
        ShowSelected();
    }

    private void ShowSelected()
    {
        Fields.Enabled = Save.Enabled = Delete.Enabled = Selected != null;
        if (Selected is not { } stay)
        {
            Fields.Clear();
            return;
        }
        Fields.Show(stay.Guest, stay.Price, stay.CheckIn, stay.CheckOut);
        Room.Value = stay.Room;
    }

    private void OnSave(object? sender, EventArgs e)
    {
        if (Selected is not { } stay) return;
        var changed = new Stay(stay.Id, Fields.Guest, (int)Room.Value, Fields.Price.Value, Fields.From, Fields.To);
        if (Ui.Try(this, () => database.Update(changed))) Reload();
    }

    private void OnDelete(object? sender, EventArgs e)
    {
        if (Selected is not { } stay) return;
        var answer = MessageBox.Show(this, $"Delete the stay of {stay.Guest.FullName} in room {stay.Room}?",
            "Hotel Manager", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;
        database.Delete(stay.Id);
        Reload();
    }
}
