using System.Windows.Forms;
using BUS;
using DTO;
using System.Drawing;
namespace GUI;
public class frmMain : Form
{
    private readonly BanBidaBUS tables=new();private readonly HoaDonBUS bills=new();private readonly MenuDichVuBUS menu=new();
    private readonly FlowLayoutPanel cards=Ui.Flow();private readonly DataGridView grid=Ui.Grid();
    private readonly Label selected=Ui.Label("Chọn bàn",15,true), status=Ui.Label(""), total=Ui.Label("",14,true), overview=Ui.Label("");
    private readonly ComboBox service=new(){DropDownStyle=ComboBoxStyle.DropDownList,Width=240};private readonly NumericUpDown qty=Ui.Number(1,100000,1);
    private readonly System.Windows.Forms.Timer timer=new(){Interval=1000};private readonly Dictionary<int,Button> cardButtons=new();
    private List<BanBidaDTO> data=new();private BanBidaDTO? current;private decimal serviceTotal;
    public frmMain()
    {
        Ui.FormStyle(this,"Billiards Club | Quản lý câu lạc bộ bida",1250,780);
        var root=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=2};root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,52));root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,48));root.RowStyles.Add(new RowStyle(SizeType.Absolute,68));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));Controls.Add(root);
        var bar=Ui.Flow(false);bar.BackColor=Ui.Navy;var brand=Ui.Label("BILLIARDS CLUB",17,true);brand.ForeColor=Color.White;bar.Controls.Add(brand);bar.Controls.Add(Ui.Button("Làm mới",RefreshAll));bar.Controls.Add(Ui.Button("Quản lý menu",()=>{using var f=new frmQuanLyMenu();f.ShowDialog(this);RefreshAll();}));bar.Controls.Add(Ui.Button("Báo cáo / Thống kê",()=>{using var f=new frmStatistics();f.ShowDialog(this);}));root.Controls.Add(bar,0,0);root.SetColumnSpan(bar,2);
        var left=new TableLayoutPanel{Dock=DockStyle.Fill,RowCount=3,ColumnCount=1,Padding=new Padding(12)};left.RowStyles.Add(new RowStyle(SizeType.Absolute,40));left.RowStyles.Add(new RowStyle(SizeType.Absolute,30));left.RowStyles.Add(new RowStyle(SizeType.Percent,100));left.Controls.Add(Ui.Label("SƠ ĐỒ BÀN",16,true),0,0);left.Controls.Add(overview,0,1);left.Controls.Add(cards,0,2);root.Controls.Add(left,0,1);
        var right=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=6,Padding=new Padding(12),BackColor=Color.White};right.RowStyles.Add(new RowStyle(SizeType.Absolute,42));right.RowStyles.Add(new RowStyle(SizeType.Absolute,38));right.RowStyles.Add(new RowStyle(SizeType.Absolute,108));right.RowStyles.Add(new RowStyle(SizeType.Percent,100));right.RowStyles.Add(new RowStyle(SizeType.Absolute,42));right.RowStyles.Add(new RowStyle(SizeType.Absolute,65));root.Controls.Add(right,1,1);
        right.Controls.Add(selected,0,0);right.Controls.Add(status,0,1);
        var order=Ui.Flow();order.Controls.Add(Ui.Button("Mở bàn",OpenTable));order.Controls.Add(service);order.Controls.Add(qty);order.Controls.Add(Ui.Button("Gọi dịch vụ",AddService));order.Controls.Add(Ui.Button("Hủy SL đã chọn",RemoveService,Ui.Gold));right.Controls.Add(order,0,2);
        right.Controls.Add(grid,0,3);right.Controls.Add(total,0,4);var pay=Ui.Flow();pay.Controls.Add(Ui.Button("Xác nhận thanh toán",Pay));right.Controls.Add(pay,0,5);
        Shown+=(_,_)=>Ui.Safe(RefreshAll);timer.Tick+=(_,_)=>Tick();timer.Start();FormClosed+=(_,_)=>timer.Dispose();
    }
    private void RefreshAll()
    {
        var oldId=current?.MaBan;data=tables.GetAll();current=data.FirstOrDefault(x=>x.MaBan==oldId);cards.SuspendLayout();cards.Controls.Clear();cardButtons.Clear();
        foreach(var b in data)
        {
            var button=new Button{Size=new Size(175,115),Margin=new Padding(8),FlatStyle=FlatStyle.Flat,ForeColor=Color.White,Font=new Font("Segoe UI",11,FontStyle.Bold),Tag=b.MaBan};button.FlatAppearance.BorderSize=0;
            button.Click+=(_,_)=>Ui.Safe(()=>{current=data.First(x=>x.MaBan==b.MaBan);RefreshDetail();UpdateLabels();});cards.Controls.Add(button);cardButtons[b.MaBan]=button;
        }
        cards.ResumeLayout();overview.Text=$"{data.Count} bàn  •  Trống: {data.Count(x=>!x.DangChoi)}  •  Đang chơi: {data.Count(x=>x.DangChoi)}";RefreshDetail();UpdateLabels();
    }
    private void RefreshDetail()
    {
        var itemId=(service.SelectedItem as MenuDichVuDTO)?.MaDV;service.DataSource=menu.GetAll(true);if(itemId.HasValue){var list=(List<MenuDichVuDTO>)service.DataSource;var ix=list.FindIndex(x=>x.MaDV==itemId.Value);if(ix>=0)service.SelectedIndex=ix;}
        if(current?.MaHD is int id){var lines=bills.GetDetails(id);grid.DataSource=lines;serviceTotal=lines.Sum(x=>x.ThanhTien);Ui.Headers(grid,("TenDV","Dịch vụ"),("SoLuong","SL"),("DonGia","Đơn giá"),("ThanhTien","Thành tiền"));foreach(var k in new[]{"MaCT","MaDV"})if(grid.Columns.Contains(k))grid.Columns[k]!.Visible=false;}
        else{grid.DataSource=null;serviceTotal=0;}
    }
    private static TimeSpan Elapsed(BanBidaDTO b)=>TimeSpan.FromSeconds(Math.Max(0,(DateTime.Now-(b.BatDau??DateTime.Now)).TotalSeconds));
    private static string ElapsedText(TimeSpan e)=>$"{(int)e.TotalHours:00}:{e.Minutes:00}:{e.Seconds:00}";
    private void UpdateLabels()
    {
        foreach(var b in data){var btn=cardButtons[b.MaBan];btn.BackColor=b.DangChoi?Ui.Gold:Ui.Teal;btn.Text=$"{b.TenBan}\n{(b.DangChoi?"ĐANG CHƠI • "+ElapsedText(Elapsed(b)):"TRỐNG")}\n{Ui.Money(b.GiaGio)}/giờ";}
        selected.Text=current?.TenBan??"Chọn bàn để phục vụ";
        if(current is {DangChoi:true} b2){var e=Elapsed(b2);var minutes=Math.Max(1,Math.Ceiling(e.TotalMinutes));var price=b2.GiaGioHoaDon??b2.GiaGio;var hours=Math.Round((decimal)minutes*price/60,0,MidpointRounding.AwayFromZero);status.Text=$"Đang chơi | Bắt đầu: {b2.BatDau:HH:mm:ss} | {ElapsedText(e)}";total.Text=$"Tạm tính: {Ui.Money(hours+serviceTotal)}";}else{status.Text=current==null?"Chọn một bàn bên trái.":"Bàn trống — nhấn Mở bàn";total.Text="Tạm tính: 0 đ";}
    }
    private void Tick(){UpdateLabels();}
    private int ActiveId()=>current?.MaHD??throw new InvalidOperationException("Chọn bàn đang chơi trước.");
    private void OpenTable(){if(current==null)throw new InvalidOperationException("Chọn bàn trước.");tables.MoBan(current.MaBan);RefreshAll();}
    private void AddService(){var id=ActiveId();if(service.SelectedItem is not MenuDichVuDTO item)throw new InvalidOperationException("Chọn dịch vụ.");bills.AddService(id,item.MaDV,(int)qty.Value);RefreshDetail();UpdateLabels();}
    private void RemoveService(){var id=ActiveId();if(grid.CurrentRow?.DataBoundItem is not ChiTietHoaDonDTO line)throw new InvalidOperationException("Chọn dòng dịch vụ cần hủy.");if(MessageBox.Show($"Hủy {(int)qty.Value} × {line.TenDV} và hoàn kho?","Xác nhận",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;bills.RemoveService(id,line.MaCT,(int)qty.Value);RefreshDetail();UpdateLabels();}
    private void Pay(){var id=ActiveId();using var f=new frmThanhToan(id);f.ShowDialog(this);RefreshAll();}
}
