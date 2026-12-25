using HotelManager.Data;

namespace HotelManager;

/// <summary>The inputs for a guest and a stay. The booking and the guest window use them.</summary>
internal sealed class GuestFields : TableLayoutPanel
{
    internal readonly TextBox FirstName = new();
    internal readonly TextBox LastName = new();
    internal readonly ComboBox Gender = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    internal readonly TextBox IdNumber = new();
    internal readonly NumericUpDown Price = new() { Maximum = 1_000_000, DecimalPlaces = 2, ThousandsSeparator = true };
    internal readonly DateTimePicker CheckIn = new() { Format = DateTimePickerFormat.Short };
    internal readonly DateTimePicker CheckOut = new() { Format = DateTimePickerFormat.Short };

    public GuestFields()
    {
        ColumnCount = 2;
        AutoSize = true;
        ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Gender.Items.AddRange(["", "Female", "Male", "Other"]);
        this.AddField("First name", FirstName);
        this.AddField("Last name", LastName);
        this.AddField("Gender", Gender);
        this.AddField("ID number", IdNumber);
        this.AddField("Price", Price);
        this.AddField("Check-in", CheckIn);
        this.AddField("Check-out", CheckOut);
        Clear();
    }

    public Guest Guest => new(FirstName.Text, LastName.Text, Gender.Text, IdNumber.Text);
    public DateOnly From => DateOnly.FromDateTime(CheckIn.Value);
    public DateOnly To => DateOnly.FromDateTime(CheckOut.Value);

    public void Clear() =>
        Show(new Guest("", "", "", ""), 0, DateOnly.FromDateTime(DateTime.Today), DateOnly.FromDateTime(DateTime.Today.AddDays(1)));

    public void Show(Guest guest, decimal price, DateOnly checkIn, DateOnly checkOut)
    {
        FirstName.Text = guest.FirstName;
        LastName.Text = guest.LastName;
        Gender.SelectedItem = guest.Gender;
        IdNumber.Text = guest.IdNumber;
        Price.Value = price;
        CheckIn.Value = checkIn.ToDateTime(TimeOnly.MinValue);
        CheckOut.Value = checkOut.ToDateTime(TimeOnly.MinValue);
    }
}
