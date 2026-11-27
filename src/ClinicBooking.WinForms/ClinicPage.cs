using System.Data;
using System.Data.Common;

namespace ClinicBooking.WinForms;

internal class ClinicPage : Form
{
    protected readonly FlowLayoutPanel Toolbar=new() { Dock=DockStyle.Top,AutoSize=true,WrapContents=true,Padding=new Padding(8) };
    protected readonly DataGridView Grid=new()
    {
        Name="results",Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,
        MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.DisplayedCells
    };
    protected readonly Label Status=new() { Name="status",Dock=DockStyle.Bottom,AutoSize=true,Padding=new Padding(8) };

    protected ClinicPage(string title)
    {
        Text=title;
        StartPosition=FormStartPosition.CenterParent;
        ClientSize=new Size(920,530);
        Controls.Add(Grid);
        Controls.Add(Toolbar);
        Controls.Add(Status);
    }

    protected T Field<T>(string caption,T control) where T : Control
    {
        Toolbar.Controls.Add(new Label { Text=caption,AutoSize=true,Margin=new Padding(5,8,2,2) });
        Toolbar.Controls.Add(control);
        return control;
    }

    protected Button Action(string name,string caption,Func<Task> action)
    {
        var button=new Button { Name=name,Text=caption,AutoSize=true };
        Toolbar.Controls.Add(button);
        button.Click+=async (_,_)=>await Run(action);
        return button;
    }

    protected async Task Run(Func<Task> action)
    {
        if (!Enabled) return;
        Enabled=false;
        try { await action(); }
        catch (Exception ex) when (ex is InvalidOperationException or UnauthorizedAccessException or ArgumentException or DbException)
        {
            if (!IsDisposed) Status.Text=ex is DbException ? "Không thể đọc hoặc ghi dữ liệu. Vui lòng tải lại và thử lại." : ex.Message;
        }
        finally { if (!IsDisposed) Enabled=true; }
    }

    protected void ShowRows(DataTable rows,string empty)
    {
        Grid.DataSource=rows;
        Grid.ClearSelection();
        Status.Text=rows.Rows.Count==0 ? empty : $"{rows.Rows.Count} kết quả";
    }

    protected DataRow Selected() => Grid.SelectedRows.Count==1 && Grid.SelectedRows[0].DataBoundItem is DataRowView row
        ? row.Row : throw new InvalidOperationException("Vui lòng chọn một dòng trong danh sách.");
}
