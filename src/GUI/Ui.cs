using System.Windows.Forms;
using System.Drawing;
namespace GUI;
internal static class Ui
{
    internal static readonly Color Navy=Color.FromArgb(22,41,53), Teal=Color.FromArgb(0,115,109), Pale=Color.FromArgb(239,245,246), Gold=Color.FromArgb(174,104,21);
    internal static void FormStyle(Form f,string title,int width,int height)
    {
        f.Text=title;f.StartPosition=FormStartPosition.CenterScreen;f.Size=new Size(width,height);f.MinimumSize=new Size(Math.Min(width,800),Math.Min(height,500));f.Font=new Font("Segoe UI",10);f.BackColor=Pale;
    }
    internal static Button Button(string text,Action click,Color? color=null)
    {
        var b=new Button { Text=text,AutoSize=true,MinimumSize=new Size(95,37),Padding=new Padding(10,4,10,4),FlatStyle=FlatStyle.Flat,BackColor=color??Teal,ForeColor=Color.White,Margin=new Padding(4) };b.FlatAppearance.BorderSize=0;b.Click+=(_,_)=>Safe(click);return b;
    }
    internal static Label Label(string text,int size=10,bool bold=false)=>new(){Text=text,AutoSize=true,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=Navy,Margin=new Padding(6)};
    internal static FlowLayoutPanel Flow(bool wrap=true)=>new(){Dock=DockStyle.Fill,AutoScroll=true,WrapContents=wrap,Padding=new Padding(8)};
    internal static DataGridView Grid()=>new(){Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,BackgroundColor=Color.White,BorderStyle=BorderStyle.None,RowHeadersVisible=false,AutoGenerateColumns=true};
    internal static void Headers(DataGridView g,params (string Key,string Caption)[] headers)
    {
        foreach(var (key,caption) in headers) if(g.Columns.Contains(key)) g.Columns[key]!.HeaderText=caption;
        foreach(DataGridViewColumn c in g.Columns) if(c.ValueType==typeof(decimal)) c.DefaultCellStyle.Format="N0";
    }
    internal static void Safe(Action action) { try{action();}catch(Exception ex){MessageBox.Show(ex.Message,"Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Warning);} }
    internal static string Money(decimal x)=>$"{x:N0} đ";
    internal static NumericUpDown Number(decimal min=0,decimal max=100000,decimal value=0)=>new(){Minimum=min,Maximum=max,Value=value,Width=110,ThousandsSeparator=true,Margin=new Padding(5)};
}
