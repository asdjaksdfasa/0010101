namespace DarkEditor;

/// <summary>
/// Custom tab control: a tab strip (with scroll arrows when tabs overflow), a "+" button that
/// is always docked at the right of the bar, and a content area holding one CodeBox per tab.
/// </summary>
public sealed class EditorTabControl : Control
{
    private const int BarHeight = 36;
    private const int MaxTabWidth = 170;
    private const int MinTabWidth = 110;
    private const int ScrollStep = 120;

    private sealed record TabItem(TabHeader Header, Panel Page, RichTextBox CodeBox);

    private readonly Panel _bar = new();
    private readonly Panel _strip = new();
    private readonly Panel _content = new();
    private readonly Button _addButton;
    private readonly Button _scrollLeft;
    private readonly Button _scrollRight;
    private readonly Font _editorFont = new("Consolas", 11f);
    private readonly List<TabItem> _tabs = new();

    private TabItem? _selected;
    private int _offset;
    private int _tabWidth = MaxTabWidth;
    private int _counter;

    public EditorTabControl()
    {
        BackColor = Theme.Editor;

        _content.Dock = DockStyle.Fill;
        _content.BackColor = Theme.Editor;

        _bar.Dock = DockStyle.Top;
        _bar.Height = BarHeight;
        _bar.BackColor = Theme.TabBar;
        _bar.Paint += (_, e) =>
        {
            using var p = new Pen(Theme.Border);
            e.Graphics.DrawLine(p, 0, _bar.Height - 1, _bar.Width, _bar.Height - 1);
        };

        _strip.Dock = DockStyle.Fill;
        _strip.BackColor = Theme.TabBar;
        _strip.Resize += (_, _) => LayoutHeaders();

        _scrollLeft = CreateBarButton("‹", 28);
        _scrollRight = CreateBarButton("›", 28);
        _addButton = CreateBarButton("+", 40);
        _scrollLeft.Visible = _scrollRight.Visible = false;

        _scrollLeft.Click += (_, _) => { _offset -= ScrollStep; LayoutHeaders(); };
        _scrollRight.Click += (_, _) => { _offset += ScrollStep; LayoutHeaders(); };
        _addButton.Click += (_, _) => AddTab();

        // Fill controls first, docked edge controls after (the last one added is docked first,
        // so "+" always claims the far right and can never be covered by tabs).
        Controls.Add(_content);
        Controls.Add(_bar);
        _bar.Controls.Add(_strip);
        _bar.Controls.Add(_scrollLeft);
        _bar.Controls.Add(_scrollRight);
        _bar.Controls.Add(_addButton);
    }

    private static Button CreateBarButton(string text, int width) => new()
    {
        Text = text,
        Dock = DockStyle.Right,
        Width = width,
        FlatStyle = FlatStyle.Flat,
        BackColor = Theme.TabBar,
        ForeColor = Theme.Text,
        Font = new Font("Segoe UI", 12f),
        UseVisualStyleBackColor = false,
        TabStop = false,
        Cursor = Cursors.Hand,
        FlatAppearance =
        {
            BorderSize = 0,
            MouseOverBackColor = Theme.TabHover,
            MouseDownBackColor = Theme.ButtonDown,
        },
    };

    public RichTextBox? SelectedCodeBox => _selected?.CodeBox;
    public IEnumerable<RichTextBox> CodeBoxes => _tabs.Select(t => t.CodeBox);
    public void AddTab()
    {
        _counter++;

        var header = new TabHeader { Text = $"Untitled {_counter}" };

        var codeBox = new RichTextBox
        {
            Name = "CodeBox",
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            BackColor = Theme.Editor,
            ForeColor = Theme.Text,
            Font = _editorFont,
            AcceptsTab = true,
            WordWrap = false,
            DetectUrls = false,
        };

        var page = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Editor,
            Padding = new Padding(10, 8, 0, 0),
            Visible = false,
        };
        page.Controls.Add(codeBox);
        _content.Controls.Add(page);

        var tab = new TabItem(header, page, codeBox);
        header.SelectRequested += (_, _) => SelectTab(tab);
        header.CloseRequested += (_, _) => CloseTab(tab);

        _tabs.Add(tab);
        _strip.Controls.Add(header);

        SelectTab(tab);
    }

    private void CloseTab(TabItem tab)
    {
        int index = _tabs.IndexOf(tab);
        if (index < 0) return;

        _tabs.RemoveAt(index);
        _strip.Controls.Remove(tab.Header);
        _content.Controls.Remove(tab.Page);
        tab.Header.Dispose();
        tab.Page.Dispose(); // also disposes this tab's CodeBox

        if (_selected == tab)
        {
            _selected = null;
            SelectTab(_tabs.Count > 0 ? _tabs[Math.Min(index, _tabs.Count - 1)] : null);
        }
        else
        {
            LayoutHeaders();
        }
    }

    private void SelectTab(TabItem? tab)
    {
        _selected = tab;
        foreach (var t in _tabs)
        {
            t.Header.IsSelected = t == tab;
            t.Page.Visible = t == tab;
        }

        EnsureSelectedVisible();
        tab?.CodeBox.Focus();
    }

    private void EnsureSelectedVisible()
    {
        LayoutHeaders();
        if (_selected is null) return;

        int index = _tabs.IndexOf(_selected);
        int left = index * _tabWidth;
        int right = left + _tabWidth;
        int avail = _strip.ClientSize.Width;

        if (left < _offset) _offset = left;
        else if (right > _offset + avail) _offset = right - avail;

        LayoutHeaders();
    }

    private void LayoutHeaders()
    {
        int count = _tabs.Count;
        int avail = _strip.ClientSize.Width;
        int height = _strip.ClientSize.Height;

        if (count == 0)
        {
            _offset = 0;
            _scrollLeft.Visible = _scrollRight.Visible = false;
            return;
        }

        _tabWidth = Math.Clamp(avail / count, MinTabWidth, MaxTabWidth);
        int maxOffset = Math.Max(0, _tabWidth * count - avail);
        _offset = Math.Clamp(_offset, 0, maxOffset);

        for (int i = 0; i < count; i++)
            _tabs[i].Header.SetBounds(i * _tabWidth - _offset, 0, _tabWidth, height);

        _scrollLeft.Enabled = _offset > 0;
        _scrollRight.Enabled = _offset < maxOffset;
        bool overflow = maxOffset > 0;
        _scrollLeft.Visible = overflow;
        _scrollRight.Visible = overflow;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _editorFont.Dispose();
        base.Dispose(disposing);
    }
}
