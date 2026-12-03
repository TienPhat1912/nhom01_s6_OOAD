namespace AnTam.Desktop;

public sealed partial class MainWindow
{
    static readonly Color Divider = Color.FromArgb(213, 227, 221);
    static readonly Color SelectedRow = Color.FromArgb(224, 241, 234);
    static readonly Color Muted = Color.FromArgb(69, 96, 90);

    void FitManagementWidth(Control surface)
    {
        void Fit(object? sender, EventArgs args)
        {
            surface.Width = Math.Max(420, page.ClientSize.Width - page.Padding.Horizontal - content.Padding.Horizontal - 4);
        }

        page.ClientSizeChanged += Fit;
        surface.Disposed += (_, _) => page.ClientSizeChanged -= Fit;
        Fit(null, EventArgs.Empty);
    }

    TableLayoutPanel ManagementWorkspace(Control main, Control detail, int height)
    {
        var workspace = new TableLayoutPanel { Height = height, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        workspace.Controls.Add(main, 0, 0);
        workspace.Controls.Add(detail, 1, 0);
        content.Controls.Add(workspace);
        FitManagementWidth(workspace);
        return workspace;
    }

    static TableLayoutPanel ManagementCard(int rows)
    {
        var card = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = rows, BackColor = Color.White,
            Padding = new Padding(15, 13, 15, 13), Margin = Padding.Empty
        };
        card.Paint += (_, args) =>
        {
            using var border = new Pen(Divider);
            args.Graphics.DrawRectangle(border, 0, 0, card.ClientSize.Width - 1, card.ClientSize.Height - 1);
        };
        return card;
    }

    static Label ManagementCaption(string text, bool bold = false)
    {
        var label = LabelOf(text, 9, bold);
        label.Margin = new Padding(3, 2, 3, 2);
        return label;
    }

    (DataGridView Grid, TextBox Search, ComboBox Filter, Label Count) ManagementDirectory(
        string section, string navigation, string title, string addText, string addId, Func<Task> add, Control detail,
        string gridName, params string[] headers)
    {
        View(section, navigation);
        var card = ManagementCard(4);
        card.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        card.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        card.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));

        var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Margin = Padding.Empty };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.Controls.Add(LabelOf(title, 13, true), 0, 0);
        var create = Action(header, addText, addId, add, true);
        create.Anchor = AnchorStyles.Right;
        create.Margin = new Padding(4, 0, 0, 4);
        card.Controls.Add(header, 0, 0);

        var filters = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Margin = Padding.Empty };
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        filters.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
        filters.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        filters.Controls.Add(ManagementCaption("Tìm kiếm", true), 0, 0);
        filters.Controls.Add(ManagementCaption("Trạng thái", true), 1, 0);
        var search = Input("txtTim", "Nhập từ khóa");
        search.AccessibleName = "Tìm kiếm";
        search.Dock = DockStyle.Top;
        search.Margin = new Padding(0, 2, 10, 0);
        var filter = ListBoxOf("cboTrangThai");
        filter.AccessibleName = "Lọc theo trạng thái";
        filter.Dock = DockStyle.Top;
        filter.Margin = new Padding(0, 2, 0, 0);
        filter.Items.AddRange(["Tất cả", "Đang hoạt động", "Đã ngừng"]);
        filter.SelectedIndex = 0;
        filters.Controls.Add(search, 0, 1);
        filters.Controls.Add(filter, 1, 1);
        card.Controls.Add(filters, 0, 1);

        var grid = DataTable(gridName, title, headers);
        card.Controls.Add(grid, 0, 2);
        var count = ManagementCaption("");
        count.ForeColor = Muted;
        card.Controls.Add(count, 0, 3);

        ManagementWorkspace(card, detail, 375);
        return (grid, search, filter, count);
    }

    static DataGridView DataTable(string gridName, string title, params string[] headers)
    {
        var grid = new DataGridView
        {
            Name = gridName, AccessibleName = title, Dock = DockStyle.Fill, ReadOnly = true,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
            MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false,
            AutoGenerateColumns = false, EnableHeadersVisualStyles = false, BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, GridColor = Divider,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, ColumnHeadersHeight = 34,
            BackgroundColor = Color.White, Margin = Padding.Empty
        };
        grid.RowTemplate.Height = 39;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Mist;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Mist;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Ink;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = Ink;
        grid.DefaultCellStyle.SelectionBackColor = SelectedRow;
        grid.DefaultCellStyle.SelectionForeColor = Ink;
        grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        grid.DefaultCellStyle.NullValue = "";
        foreach (string column in headers)
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = column,
                FillWeight = column switch
                {
                    "Mã" => 62,
                    "Đăng nhập" => 86,
                    "Vai trò" => 96,
                    "Quy mô" => 68,
                    "Trạng thái" => 121,
                    "Chuyên khoa" => 112,
                    _ => 130
                },
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        return grid;
    }

    static TableLayoutPanel ManagementDetail(out Label title, out Label metadata, out FlowLayoutPanel actions)
    {
        var card = ManagementCard(4);
        card.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        card.Height = 288;
        card.Margin = new Padding(14, 0, 0, 0);
        card.RowStyles.Add(new RowStyle(SizeType.Absolute, 4));
        card.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        card.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        card.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Green, Margin = Padding.Empty }, 0, 0);
        title = LabelOf("Chi tiết", 13, true);
        metadata = LabelOf("");
        metadata.ForeColor = Muted;
        foreach (var label in new[] { title, metadata })
        {
            card.ClientSizeChanged += (_, _) => label.MaximumSize = new Size(Math.Max(1, card.ClientSize.Width - 36), 0);
            label.MaximumSize = new Size(220, 0);
        }
        actions = Row();
        actions.Dock = DockStyle.Fill;
        card.Controls.Add(title, 0, 1);
        card.Controls.Add(metadata, 0, 2);
        card.Controls.Add(actions, 0, 3);
        return card;
    }

    static string Activity(bool active) => active ? "Đang hoạt động" : "Đã ngừng";

    static bool MatchesActivity(ComboBox filter, bool active) =>
        filter.SelectedIndex == 0 || (filter.SelectedIndex == 1) == active;

    static bool MatchesTerm(string query, params string?[] values) =>
        values.Any(value => value?.Contains(query, StringComparison.CurrentCultureIgnoreCase) == true);

    static TableLayoutPanel ManagementEditor(out TableLayoutPanel form)
    {
        var editor = ManagementCard(3);
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        editor.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        form = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Margin = Padding.Empty };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        editor.Controls.Add(form, 0, 1);
        return editor;
    }

    static void BindDirectory<T>(
        (DataGridView Grid, TextBox Search, ComboBox Filter, Label Count) view,
        IEnumerable<T> entries, Func<T, bool> matches, Func<T, object[]> columns, Action<T?> showDetail)
        where T : class
    {
        var (grid, search, filter, count) = view;
        void Refresh()
        {
            var current = grid.CurrentRow?.Tag;
            grid.Rows.Clear();
            foreach (var entry in entries.Where(matches))
            {
                var row = grid.Rows[grid.Rows.Add(columns(entry))];
                row.Tag = entry;
                if (Equals(entry, current)) grid.CurrentCell = row.Cells[0];
            }
            if (grid.CurrentRow == null && grid.RowCount > 0) grid.CurrentCell = grid.Rows[0].Cells[0];
            count.Text = grid.RowCount == 0 ? "Không có kết quả phù hợp." : $"{grid.RowCount} kết quả";
            showDetail(grid.CurrentRow?.Tag as T);
        }

        grid.SelectionChanged += (_, _) => showDetail(grid.CurrentRow?.Tag as T);
        search.TextChanged += (_, _) => Refresh();
        filter.SelectedIndexChanged += (_, _) => Refresh();
        Refresh();
    }

    static void ManagementField(TableLayoutPanel form, int row, int column, string caption, Control input, int span = 1)
    {
        var field = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
            Margin = new Padding(0, 0, column == 0 && span == 1 ? 12 : 0, 8)
        };
        field.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        field.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        field.Controls.Add(ManagementCaption(caption, true), 0, 0);
        input.Dock = input is TextBox { Multiline: true } ? DockStyle.Fill : DockStyle.Top;
        input.Margin = new Padding(3, 2, 3, 0);
        input.AccessibleName = caption;
        field.Controls.Add(input, 0, 1);
        form.Controls.Add(field, column, row);
        form.SetColumnSpan(field, span);
    }
}
