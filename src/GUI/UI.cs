using System.Data;
namespace GUI;
internal static class UI
{
    public static readonly Color Navy=Color.FromArgb(24,47,73), Blue=Color.FromArgb(37,99,170), Green=Color.FromArgb(40,167,69), Red=Color.FromArgb(220,53,69), Gray=Color.FromArgb(108,117,125), Bg=Color.FromArgb(240,244,249);
    public static Font Font(float size=10,FontStyle style=FontStyle.Regular)=>new("Segoe UI",size,style);
    public static Label Label(string text,int size=10,bool bold=false)=>new(){Text=text,AutoSize=true,Font=Font(size,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=Navy,Margin=new Padding(5,7,5,5)};
    public static Button Button(string text,Action act,Color? color=null,int width=125){var b=new Button{Text=text,Width=width,Height=36,BackColor=color??Blue,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Font=Font(10,FontStyle.Bold),Margin=new Padding(4)};b.FlatAppearance.BorderSize=0;b.Click+=(_,_)=>Safe(act);return b;}
    public static void Safe(Action act){try{act();}catch(Exception e){MessageBox.Show(e.Message,"Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Warning);}}
    public static void Form(Form f,string title,int w,int h){f.Text=title;f.ClientSize=new Size(w,h);f.StartPosition=FormStartPosition.CenterScreen;f.Font=Font();f.BackColor=Bg;f.AutoScaleMode=AutoScaleMode.Dpi;}
    public static FlowLayoutPanel Flow(bool wrap=true)=>new(){Dock=DockStyle.Fill,AutoScroll=true,WrapContents=wrap,Padding=new Padding(5)};
    public static TableLayoutPanel Table(int cols,int rows){return new(){Dock=DockStyle.Fill,ColumnCount=cols,RowCount=rows,Padding=new Padding(8)};}
    public static DataGridView Grid(params (string key,string label,bool money)[] columns){var g=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AutoGenerateColumns=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,RowHeadersVisible=false,BackgroundColor=Color.White,BorderStyle=BorderStyle.None,EnableHeadersVisualStyles=false,AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells,ColumnHeadersHeight=45,DefaultCellStyle=new DataGridViewCellStyle{Font=Font(10),WrapMode=DataGridViewTriState.True},ColumnHeadersDefaultCellStyle=new DataGridViewCellStyle{BackColor=Navy,ForeColor=Color.White,Font=Font(10,FontStyle.Bold),WrapMode=DataGridViewTriState.True}};g.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(232,240,248);foreach(var c in columns){var col=new DataGridViewTextBoxColumn{Name=c.key,DataPropertyName=c.key,HeaderText=c.label,MinimumWidth=55};if(c.money)col.DefaultCellStyle.Format="N2";g.Columns.Add(col);}return g;}
    public static NumericUpDown Number(decimal max=1000000000,int decimals=0)=>new(){Minimum=0,Maximum=max,DecimalPlaces=decimals,ThousandsSeparator=true,Width=125,Height=30,Font=Font()};
    public static string Money(decimal v)=>$"{v:N2} đ";
    public static decimal Total(DataTable t,string key)=>t.AsEnumerable().Sum(r=>Convert.ToDecimal(r[key]));
    public static bool Ask(string text)=>MessageBox.Show(text,"Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes;
}
