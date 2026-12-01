using System.Runtime.InteropServices;
using SodaAPI;

namespace DarkEditor;

public partial class MainForm : Form
{
    private static readonly string SavePath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
    "DarkEditor", "tabs.json");

    public MainForm()
    {
        InitializeComponent();
        LoadTabs();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        SaveTabs();
        base.OnFormClosing(e);
    }

    private void SaveTabs()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);
            var texts = editorTabs.CodeBoxes.Select(b => b.Text).ToList();
            File.WriteAllText(SavePath, System.Text.Json.JsonSerializer.Serialize(texts));
        }
        catch { /* ignore save errors */ }
    }

    private void LoadTabs()
    {
        try
        {
            if (File.Exists(SavePath))
            {
                var texts = System.Text.Json.JsonSerializer
                    .Deserialize<List<string>>(File.ReadAllText(SavePath));

                if (texts != null)
                {
                    foreach (var text in texts)
                    {
                        editorTabs.AddTab();
                        editorTabs.SelectedCodeBox!.Text = text;
                    }
                }
            }
        }
        catch { /* ignore corrupt/missing save */ }

        // Always make sure there is at least one tab
        if (!editorTabs.CodeBoxes.Any())
            editorTabs.AddTab();
    }

    // The three bottom buttons (Button1, Button2, Button3) are intentionally empty:
    // select one in the Designer and use Properties > Events to add your own Click handler.

    private void BottomPanel_Paint(object? sender, PaintEventArgs e)
    {
        using var p = new Pen(Theme.Border);
        e.Graphics.DrawLine(p, 0, 0, bottomPanel.Width, 0);
    }

    // Dark title bar on Windows 10 (1809+) / 11.
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        try
        {
            int on = 1;
            DwmSetWindowAttribute(Handle, 20, ref on, sizeof(int));
        }
        catch { /* purely cosmetic */ }
    }

    private void editorTabs_Click(object sender, EventArgs e)
    {

    }

    private void Button1_Click(object sender, EventArgs e)
    {
        SodaAPI.API.Inject();
    }

    private void button4_Click(object sender, EventArgs e)
    {
        SodaAPI.API.KillRoblox();
    }

    private void Button2_Click(object sender, EventArgs e)
    {
        string text = editorTabs.SelectedCodeBox?.Text ?? "";
        SodaAPI.API.Execute(text);
    }
}
