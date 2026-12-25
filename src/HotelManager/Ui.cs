using HotelManager.Data;

namespace HotelManager;

/// <summary>Colors and helpers that all forms share.</summary>
internal static class Ui
{
    public static readonly Color Background = Color.FromArgb(245, 247, 250);
    public static readonly Color Accent = Color.FromArgb(30, 94, 140);
    public static readonly Color Free = Color.FromArgb(46, 125, 80);
    public static readonly Color Chosen = Color.FromArgb(214, 140, 20);
    public static readonly Color Taken = Color.FromArgb(178, 52, 52);

    public static void Style(this Form form, string title, int width, int height)
    {
        form.Text = title;
        form.Font = new Font("Segoe UI", 10F);
        form.AutoScaleDimensions = new SizeF(96F, 96F);
        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.ClientSize = new Size(width, height);
        form.BackColor = Background;
        form.StartPosition = FormStartPosition.CenterScreen;
    }

    public static Button Button(string text, Color color, EventHandler onClick)
    {
        var button = new Button
        {
            Text = text, BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Dock = DockStyle.Fill, Margin = new Padding(4), UseVisualStyleBackColor = false,
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += onClick;
        return button;
    }

    /// <summary>Adds a row with a label and an input to a table with two columns.</summary>
    public static void AddField(this TableLayoutPanel table, string text, Control input)
    {
        input.Dock = DockStyle.Fill;
        input.AccessibleName = text;
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        table.Controls.Add(new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft });
        table.Controls.Add(input);
    }

    public static TableLayoutPanel Fields(int labelWidth)
    {
        var table = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Dock = DockStyle.Top };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, labelWidth));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        return table;
    }

    /// <summary>Runs an action and shows the message when the user has to correct something.</summary>
    public static bool Try(IWin32Window owner, Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (HotelException problem)
        {
            MessageBox.Show(owner, problem.Message, "Hotel Manager", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }
}
