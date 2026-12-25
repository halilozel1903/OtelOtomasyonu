using HotelManager.Data;

namespace HotelManager;

/// <summary>Books one or more rooms for a guest. The colors show which rooms are free on the chosen days.</summary>
internal sealed class BookingForm : Form
{
    private readonly HotelDatabase database;
    private readonly HashSet<int> chosen = [];
    private IReadOnlySet<int> taken = new HashSet<int>();
    internal readonly GuestFields Fields = new();
    internal readonly Dictionary<int, Button> Rooms = [];
    internal readonly Button Book;

    public BookingForm(HotelDatabase database)
    {
        this.database = database;
        this.Style("New booking", 860, 500);
        Padding = new Padding(16);

        var rooms = new TableLayoutPanel { ColumnCount = 3, RowCount = 4, Dock = DockStyle.Fill };
        for (var i = 0; i < 3; i++) rooms.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 3));
        for (var i = 0; i < 4; i++) rooms.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        for (var room = 1; room <= HotelDatabase.RoomCount; room++)
        {
            var number = room;
            var button = Ui.Button($"Room {number}", Ui.Free, (_, _) => Toggle(number));
            Rooms[number] = button;
            rooms.Controls.Add(button);
        }

        var legend = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, Padding = new Padding(4, 10, 0, 0) };
        foreach (var (text, color) in new[] { ("Free", Ui.Free), ("Chosen", Ui.Chosen), ("Taken", Ui.Taken) })
            legend.Controls.Add(new Label { Text = "■ " + text, ForeColor = color, AutoSize = true, Margin = new Padding(0, 0, 16, 0) });

        Book = Ui.Button("Book", Ui.Accent, OnBook);
        Book.Dock = DockStyle.Bottom;
        Book.Height = 44;
        var left = new Panel { Dock = DockStyle.Left, Width = 360, Padding = new Padding(0, 0, 16, 0) };
        left.Controls.AddRange([Fields, Book]);
        Fields.Dock = DockStyle.Top;

        // Docked controls are placed from the last to the first.
        Controls.AddRange([rooms, legend, left]);

        Fields.CheckIn.ValueChanged += (_, _) => RefreshRooms();
        Fields.CheckOut.ValueChanged += (_, _) => RefreshRooms();
        Activated += (_, _) => RefreshRooms();
        RefreshRooms();
    }

    private void Toggle(int room)
    {
        if (taken.Contains(room)) return;
        if (!chosen.Remove(room)) chosen.Add(room);
        RefreshRooms();
    }

    private void RefreshRooms()
    {
        taken = database.TakenRooms(Fields.From, Fields.To);
        chosen.ExceptWith(taken);
        foreach (var (room, button) in Rooms)
            button.BackColor = taken.Contains(room) ? Ui.Taken : chosen.Contains(room) ? Ui.Chosen : Ui.Free;
    }

    private void OnBook(object? sender, EventArgs e)
    {
        if (!Ui.Try(this, () => database.Book(Fields.Guest, chosen, Fields.Price.Value, Fields.From, Fields.To))) return;
        chosen.Clear();
        Fields.Clear();
        RefreshRooms();
    }
}
