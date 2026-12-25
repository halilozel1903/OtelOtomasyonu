using System.Diagnostics;

namespace HotelManager;

/// <summary>Links to the pages of Beşiktaş JK. They open in the browser.</summary>
internal sealed class NewsForm : Form
{
    private static readonly (string Name, string Address)[] Pages =
    [
        ("Beşiktaş JK", "https://bjk.com.tr/tr"),
        ("Kartal Yuvası", "https://www.kartalyuvasi.com.tr/"),
    ];

    public NewsForm()
    {
        this.Style("News", 360, 160);
        var list = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(20),
        };
        foreach (var (name, address) in Pages)
        {
            var link = new LinkLabel { Text = name, AutoSize = true, LinkColor = Ui.Accent, Margin = new Padding(0, 0, 0, 14) };
            link.LinkClicked += (_, _) => Process.Start(new ProcessStartInfo(address) { UseShellExecute = true });
            list.Controls.Add(link);
        }
        Controls.Add(list);
    }
}
