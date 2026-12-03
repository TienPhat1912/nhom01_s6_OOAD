namespace AnTam.Desktop;

public sealed partial class MainWindow
{
    static FlowLayoutPanel ScreenCard(string? title = null, bool accent = false)
    {
        var card = Stack();
        card.BackColor = Color.White;
        card.Padding = new Padding(15, accent ? 17 : 12, 15, 13);
        card.Margin = new Padding(0, 0, 0, 12);
        card.Paint += (_, args) =>
        {
            using var border = new Pen(Divider);
            args.Graphics.DrawRectangle(border, 0, 0, card.Width - 1, card.Height - 1);
            if (accent)
            {
                using var line = new Pen(Green, 3);
                args.Graphics.DrawLine(line, 0, 1, card.Width, 1);
            }
        };
        if (title != null) card.Controls.Add(LabelOf(title, 14, true));
        card.ClientSizeChanged += (_, _) => FitCardChildren(card);
        card.ControlAdded += (_, _) => FitCardChildren(card);
        return card;
    }

    static void FitCardChildren(FlowLayoutPanel card)
    {
        int width = card.ClientSize.Width - card.Padding.Horizontal;
        if (width <= 0) return;
        foreach (Control control in card.Controls) FitWithin(control, width);
    }

    static void FitWithin(Control control, int width)
    {
        int max = Math.Max(1, width - control.Margin.Horizontal);
        if (control is Label) control.MaximumSize = new Size(max, 0);
        if (control is DataGridView grid)
        {
            grid.Dock = DockStyle.None;
            grid.Width = max;
        }
        if (control is FlowLayoutPanel flow)
        {
            flow.MaximumSize = new Size(max, 0);
            foreach (Control child in flow.Controls) FitWithin(child, max - flow.Padding.Horizontal);
        }
    }

    static void SetCardWidth(FlowLayoutPanel card, int width)
    {
        card.MinimumSize = new Size(width, 0);
        card.MaximumSize = new Size(width, 0);
        card.Width = width;
    }

    void WorkspaceCards(FlowLayoutPanel main, FlowLayoutPanel? detail = null)
    {
        var host = new TableLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = Padding.Empty,
            ColumnCount = 2, RowCount = 2
        };
        host.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute));
        host.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute));
        host.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        host.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        host.Controls.Add(main, 0, 0);
        if (detail != null) host.Controls.Add(detail, 1, 0);
        content.Controls.Add(host);
        void Fit(object? sender, EventArgs args)
        {
            int width = Math.Max(360, page.ClientSize.Width - page.Padding.Horizontal - content.Padding.Horizontal - 18);
            host.MaximumSize = new Size(width, 0);
            bool split = detail != null && width >= 660;
            int right = split ? Math.Max(238, width * 29 / 100) : width;
            host.SuspendLayout();
            int left = width - (split ? right : 0);
            host.ColumnStyles[0].Width = left;
            host.ColumnStyles[1].Width = split ? right : 0;
            SetCardWidth(main, left - (split ? 14 : 0));
            if (detail != null)
            {
                host.SetCellPosition(detail, split ? new TableLayoutPanelCellPosition(1, 0) : new TableLayoutPanelCellPosition(0, 1));
                SetCardWidth(detail, right);
            }
            host.ResumeLayout(true);
        }
        page.ClientSizeChanged += Fit;
        host.Disposed += (_, _) => page.ClientSizeChanged -= Fit;
        Fit(null, EventArgs.Empty);
    }

    static FlowLayoutPanel FormActions(Control parent)
    {
        var buttons = Row();
        buttons.Margin = new Padding(0, 10, 0, 0);
        parent.Controls.Add(buttons);
        return buttons;
    }

    static void FitShortFields(Control host, int width)
    {
        foreach (var field in host.Controls.OfType<FlowLayoutPanel>())
            foreach (var input in field.Controls.OfType<TextBox>().Where(input => !input.Multiline))
                input.Width = width;
    }

    static FlowLayoutPanel DateStrip(DateTimePicker picker)
    {
        var strip = Row();
        DateOnly first = GioKham.HomNay;
        void Rebuild()
        {
            var selected = DateOf(picker);
            if (selected < first || selected > first.AddDays(4))
                first = selected;
            foreach (Control old in strip.Controls.Cast<Control>().ToArray()) old.Dispose();
            for (int offset = 0; offset < 5; offset++)
            {
                var day = first.AddDays(offset);
                var button = StyleButton(day.ToString("dd/MM"), "ngay" + day.DayNumber, day == selected);
                button.AccessibleName = day.ToString("dddd dd/MM/yyyy", Vietnamese);
                button.MinimumSize = new Size(75, 38);
                button.AutoSize = false;
                button.Size = new Size(81, 38);
                button.Padding = Padding.Empty;
                button.Margin = new Padding(3, 2, 4, 3);
                button.Click += (_, _) => picker.Value = day.ToDateTime(TimeOnly.MinValue);
                strip.Controls.Add(button);
            }
        }
        picker.ValueChanged += (_, _) => Rebuild();
        Rebuild();
        return strip;
    }

    static readonly System.Globalization.CultureInfo Vietnamese = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");

    static void SelectionStyle(Button button, bool selected)
    {
        button.BackColor = selected ? SelectedRow : Color.White;
        button.ForeColor = selected ? Green : Ink;
        button.FlatAppearance.BorderColor = selected ? Green : Divider;
    }
}
