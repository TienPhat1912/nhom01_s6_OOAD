using System.Data.Common;
using ClinicBooking.Domain;

namespace ClinicBooking.WinForms;

internal class EntryForm : Form
{
    protected readonly TableLayoutPanel Fields=new() {Dock=DockStyle.Fill,AutoScroll=true,ColumnCount=2,Padding=new Padding(18),AutoSize=false};
    protected readonly Label Feedback=new() {Name="feedback",AutoSize=true,MaximumSize=new Size(540,0)};
    private readonly FlowLayoutPanel actions=new() {Dock=DockStyle.Bottom,AutoSize=true,Padding=new Padding(8)};
    protected EntryForm(string title)
    {
        Text=title; StartPosition=FormStartPosition.CenterParent;ClientSize=new Size(610,465);
        Fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        Controls.Add(Fields); Controls.Add(actions); Controls.Add(Feedback); Feedback.Dock=DockStyle.Bottom;
    }
    protected T Add<T>(string label,string id,T control) where T:Control
    {
        var row=Fields.RowCount++;
        Fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Fields.Controls.Add(new Label {Text=label,AutoSize=true,Margin=new Padding(4,7,12,4)},0,row);
        control.Name=id; control.Anchor=AnchorStyles.Left|AnchorStyles.Right;
        Fields.Controls.Add(control,1,row); return control;
    }
    protected TextBox Input(string label,string id,bool secret=false) => Add(label,id,new TextBox {UseSystemPasswordChar=secret});
    protected Button Command(string caption,string id,Func<Task> work)
    {
        var button=new Button {Name=id,Text=caption,AutoSize=true};
        actions.Controls.Add(button);button.Click+=async (_,_)=>await Execute(work);return button;
    }
    protected async Task Execute(Func<Task> work)
    {
        Enabled=false;
        try {await work();}
        catch(Exception ex) when (ex is InvalidOperationException or ArgumentException or UnauthorizedAccessException or DbException)
        {if (!IsDisposed) Feedback.Text=ex is DbException?"Không thể lưu hoặc đọc dữ liệu. Vui lòng tải lại.":ex.Message;}
        finally {if (!IsDisposed) Enabled=true;}
    }
    protected bool Confirm(string summary)
    {
        using var form=new ScheduleConfirmation(summary);
        form.Text="Xác nhận thay đổi";
        return form.ShowDialog(this)==DialogResult.OK;
    }
}

internal class PersonalEntry : EntryForm
{
    protected readonly TextBox FullName,Email,Phone;
    protected readonly DateTimePicker Birth;
    protected PersonalEntry(string title) : base(title)
    {
        FullName=Input("Họ tên","name");Email=Input("Email","email");Phone=Input("Điện thoại","phone");
        Birth=Add("Ngày sinh","birth",new DateTimePicker {Format=DateTimePickerFormat.Short,ShowCheckBox=true,Checked=false});
    }
    protected ThongTinLienHe Values() => new(FullName.Text.Trim(),Email.Text.Trim(),Phone.Text.Trim(),Birth.Checked?DateOnly.FromDateTime(Birth.Value):null);
}
