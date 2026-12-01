namespace DarkEditor;

/// <summary>A single custom-drawn tab header with a title and an X button.</summary>
internal sealed class TabHeader : Control
{
    private static readonly Font TitleFont = new("Segoe UI", 9f);

    private bool _hover;
    private bool _closeHover;
    private bool _isSelected;

    public event EventHandler? SelectRequested;
    public event EventHandler? CloseRequested;

    public TabHeader()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
    }

    public bool IsSelected
    {
        get => _isSelected;
        set { if (_isSelected != value) { _isSelected = value; Invalidate(); } }
    }

    private Rectangle CloseRect => new(Width - 26, (Height - 18) / 2, 18, 18);

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Color back = _isSelected ? Theme.TabSelected : _hover ? Theme.TabHover : Theme.TabIdle;
        g.Clear(back);

        if (_isSelected)
        {
            using var accent = new SolidBrush(Theme.Accent);
            g.FillRectangle(accent, 0, 0, Width, 2);
        }

        using (var border = new Pen(Theme.Border))
            g.DrawLine(border, Width - 1, 0, Width - 1, Height);

        var textRect = new Rectangle(12, 0, Math.Max(0, Width - 12 - 32), Height);
        TextRenderer.DrawText(g, Text, TitleFont, textRect,
            _isSelected ? Theme.Text : Theme.TextDim,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        var cr = CloseRect;
        if (_closeHover)
        {
            using var hb = new SolidBrush(Theme.CloseHover);
            g.FillRectangle(hb, cr);
        }

        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var xPen = new Pen(_closeHover ? Theme.Text : Theme.TextDim, 1.4f);
        int cx = cr.X + cr.Width / 2, cy = cr.Y + cr.Height / 2, d = 4;
        g.DrawLine(xPen, cx - d, cy - d, cx + d, cy + d);
        g.DrawLine(xPen, cx - d, cy + d, cx + d, cy - d);
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false; _closeHover = false; Invalidate(); base.OnMouseLeave(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        bool over = CloseRect.Contains(e.Location);
        if (over != _closeHover) { _closeHover = over; Invalidate(); }
        base.OnMouseMove(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            if (CloseRect.Contains(e.Location)) CloseRequested?.Invoke(this, EventArgs.Empty);
            else SelectRequested?.Invoke(this, EventArgs.Empty);
        }
        base.OnMouseDown(e);
    }
}
