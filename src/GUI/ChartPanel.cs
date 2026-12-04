using System.Drawing.Drawing2D;
namespace GUI;
// Control biểu đồ cột/tròn vẽ trực tiếp bằng GDI+ của WinForms, không cần thư viện ngoài.
internal sealed class ChartPanel:Panel
{
    private readonly string title;private string[] labels=Array.Empty<string>();private decimal[] a=Array.Empty<decimal>(),b=Array.Empty<decimal>();private bool pie;private string seriesA="",seriesB="";
    private readonly Color[] palette={UI.Blue,Color.FromArgb(245,141,47),UI.Green,UI.Red,Color.FromArgb(122,85,185)};
    public ChartPanel(string title){this.title=title;Dock=DockStyle.Fill;BackColor=Color.White;DoubleBuffered=true;ResizeRedraw=true;Margin=new Padding(5);}
    public void Bars(string[] names,decimal[] values,string first,decimal[]? other=null,string second=""){labels=names;a=values;b=other??Array.Empty<decimal>();seriesA=first;seriesB=second;pie=false;Invalidate();}
    public void Pie(string[] names,decimal[] values){labels=names;a=values;b=Array.Empty<decimal>();pie=true;Invalidate();}
    protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;using var titleFont=UI.Font(11,FontStyle.Bold);using var font=UI.Font(9);using var textBrush=new SolidBrush(UI.Navy);g.DrawString(title,titleFont,textBrush,12,8);if(Width<170||Height<100)return;if(a.Length==0||a.Sum()+b.Sum()==0){g.DrawString("Không có dữ liệu trong khoảng đã chọn.",font,textBrush,12,45);return;}if(pie){decimal sum=a.Sum();float size=Math.Max(10,Math.Min(Height-50,Width*0.43f));var rect=new RectangleF(10,36,size,size);float start=-90;int i=0;foreach(decimal value in a){float sweep=(float)(value/sum*360m);using var brush=new SolidBrush(palette[i%palette.Length]);if(sweep>0)g.FillPie(brush,rect.X,rect.Y,rect.Width,rect.Height,start,sweep);start+=sweep;float x=rect.Right+12,y=45+i*32;g.FillRectangle(brush,x,y,12,12);g.DrawString($"{labels[i]}: {value/sum:P1}",font,textBrush,new RectangleF(x+17,y-2,Math.Max(10,Width-x-22),32));i++;}return;}
        using var axis=new Pen(Color.FromArgb(215,225,235));float left=80,top=58,bottom=Height-42,right=Width-12;float height=Math.Max(1,bottom-top);decimal max=0;for(int i=0;i<a.Length;i++)max=Math.Max(max,a[i]+(i<b.Length?b[i]:0));if(max<=0)return;
        for(int tick=0;tick<=4;tick++){float y=bottom-height*tick/4;g.DrawLine(axis,left,y,right,y);g.DrawString((max*tick/4m).ToString("N0"),font,textBrush,new RectangleF(3,y-8,left-5,20));}
        float slot=(right-left)/a.Length;using var ba=new SolidBrush(palette[0]);using var bb=new SolidBrush(palette[1]);g.FillRectangle(ba,left,31,11,11);g.DrawString(seriesA,font,textBrush,left+15,28);if(b.Length>0){float x=left+g.MeasureString(seriesA,font).Width+25;g.FillRectangle(bb,x,31,11,11);g.DrawString(seriesB,font,textBrush,x+15,28);}
        int stride=Math.Max(1,(int)Math.Ceiling(75f/Math.Max(1,slot)));using var format=new StringFormat{Alignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter};for(int i=0;i<a.Length;i++){float x=left+slot*i+slot*.15f,w=Math.Max(1,slot*.7f),ha=(float)(a[i]/max)*height,hb=i<b.Length?(float)(b[i]/max)*height:0;g.FillRectangle(ba,x,bottom-ha,w,ha);if(hb>0)g.FillRectangle(bb,x,bottom-ha-hb,w,hb);if(i%stride==0)g.DrawString(labels[i],font,textBrush,new RectangleF(left+slot*i,bottom+4,Math.Max(slot*stride,20),35),format);}
    }
}
