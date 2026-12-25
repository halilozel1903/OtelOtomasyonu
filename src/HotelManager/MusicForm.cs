using System.Windows.Media;

namespace HotelManager;

/// <summary>Plays audio files from the computer.</summary>
internal sealed class MusicForm : Form
{
    private readonly MediaPlayer player = new();
    internal readonly ListBox Songs = new() { DisplayMember = nameof(FileInfo.Name), Dock = DockStyle.Fill, IntegralHeight = false };

    public MusicForm()
    {
        this.Style("Music", 560, 380);
        Padding = new Padding(16);

        var volume = new TrackBar { Maximum = 100, Value = 50, TickFrequency = 10, Dock = DockStyle.Bottom, AccessibleName = "Volume" };
        volume.ValueChanged += (_, _) => player.Volume = volume.Value / 100.0;

        var buttons = new TableLayoutPanel { ColumnCount = 5, Dock = DockStyle.Top, Height = 48 };
        (string Text, Action Action)[] actions =
        [
            ("Add", Add), ("Play", player.Play), ("Pause", player.Pause), ("Stop", player.Stop), ("Clear", Clear),
        ];
        foreach (var (text, action) in actions)
        {
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            buttons.Controls.Add(Ui.Button(text, Ui.Accent, (_, _) => action()));
        }
        Controls.AddRange([Songs, buttons, volume]);

        Songs.SelectedIndexChanged += (_, _) => PlaySelected();
        player.MediaEnded += (_, _) =>
        {
            if (Songs.SelectedIndex + 1 < Songs.Items.Count) Songs.SelectedIndex++;
        };
        player.MediaFailed += (_, e) =>
            MessageBox.Show(this, e.ErrorException.Message, "Music", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        FormClosed += (_, _) => player.Close();
    }

    private void Add()
    {
        using var dialog = new OpenFileDialog { Multiselect = true, Filter = "Audio|*.mp3;*.m4a;*.wav;*.wma;*.flac" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        foreach (var file in dialog.FileNames) Songs.Items.Add(new FileInfo(file));
    }

    private void Clear()
    {
        player.Close();
        Songs.Items.Clear();
    }

    private void PlaySelected()
    {
        if (Songs.SelectedItem is not FileInfo song) return;
        player.Open(new Uri(song.FullName));
        player.Play();
    }
}
