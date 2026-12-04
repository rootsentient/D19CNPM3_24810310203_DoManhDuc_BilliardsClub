using BUS;
using DTO;
using System.Data;
using System.Diagnostics;
namespace GUI;
public class frmMain:Form
{
    private readonly BanBidaBUS tables=new(); private readonly HoaDonBUS bills=new(); private readonly MenuDichVuBUS menu=new();
    private readonly FlowLayoutPanel board=UI.Flow(); private readonly Label current=UI.Label("Chưa chọn bàn",15,true), elapsed=UI.Label("",11), total=UI.Label("Tiền dịch vụ: 0 đ",13,true);
    private readonly ComboBox services=new(){DropDownStyle=ComboBoxStyle.DropDownList,Width=285};
    private readonly NumericUpDown qty=UI.Number(100000); private readonly DataGridView grid=UI.Grid(("MaDV","Mã",false),("TenDV","Dịch vụ",false),("SoLuong","SL",false),("DonGia","Đơn giá",true),("ThanhTien","Thành tiền",true));
    private readonly Dictionary<int,Button> buttons=new(); private List<BanBidaDTO> data=new(); private int? selected;
    private Button open=null!, transfer=null!, maintenance=null!, pay=null!, add=null!, subtract=null!, remove=null!;
    private readonly System.Windows.Forms.Timer timer=new(){Interval=1000}; private readonly Stopwatch clock=Stopwatch.StartNew(); private DateTime serverTime=DateTime.Now;
    private BanBidaDTO? Selected=>data.FirstOrDefault(x=>x.MaBan==selected);
    public frmMain()
    {
        UI.Form(this,"BilliardsClub | Quản lý bàn bida & dịch vụ",1250,740);MinimumSize=new Size(1000,650);WindowState=FormWindowState.Maximized;
        var layout=UI.Table(1,2);layout.RowStyles.Add(new RowStyle(SizeType.Absolute,62));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));Controls.Add(layout);
        var top=UI.Flow();top.BackColor=UI.Navy;var title=UI.Label("BILLIARDS CLUB  |  QUẢN LÝ BÀN",18,true);title.ForeColor=Color.White;top.Controls.Add(title);top.Controls.Add(UI.Button("Làm mới",RefreshData));top.Controls.Add(UI.Button("Quản lý menu",()=>{using var f=new frmQuanLyMenu();f.ShowDialog(this);RefreshData();},width:150));top.Controls.Add(UI.Button("Báo cáo thống kê",()=>{using var f=new frmStatistics();f.ShowDialog(this);},width:175));layout.Controls.Add(top,0,0);
        var body=UI.Table(2,1);body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,43));body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,57));layout.Controls.Add(body,0,1);
        var left=UI.Table(1,3);left.RowStyles.Add(new RowStyle(SizeType.Absolute,45));left.RowStyles.Add(new RowStyle(SizeType.Percent,100));left.RowStyles.Add(new RowStyle(SizeType.Absolute,55));left.Controls.Add(UI.Label("SƠ ĐỒ BÀN CHƠI",15,true),0,0);board.BackColor=Color.White;left.Controls.Add(board,0,1);
        var legend=UI.Flow();foreach(var item in new[]{("● Trống",UI.Green),("● Đang chơi",UI.Red),("● Bảo trì",UI.Gray)}){var l=UI.Label(item.Item1,11,true);l.ForeColor=item.Item2;legend.Controls.Add(l);}left.Controls.Add(legend,0,2);body.Controls.Add(left,0,0);
        var right=UI.Table(1,7);right.RowStyles.Add(new RowStyle(SizeType.Absolute,45));right.RowStyles.Add(new RowStyle(SizeType.Absolute,38));right.RowStyles.Add(new RowStyle(SizeType.Absolute,55));right.RowStyles.Add(new RowStyle(SizeType.Absolute,100));right.RowStyles.Add(new RowStyle(SizeType.Percent,100));right.RowStyles.Add(new RowStyle(SizeType.Absolute,42));right.RowStyles.Add(new RowStyle(SizeType.Absolute,55));body.Controls.Add(right,1,0);
        right.Controls.Add(current,0,0);right.Controls.Add(elapsed,0,1);
        var ops=UI.Flow();open=UI.Button("Mở bàn",()=>{if(Selected is { } s){tables.MoBan(s.MaBan);RefreshData();}},UI.Green);transfer=UI.Button("Chuyển bàn",Transfer);maintenance=UI.Button("Bảo trì / mở lại",()=>{if(Selected is {} s && UI.Ask("Đổi trạng thái bảo trì?")){tables.BaoTri(s.MaBan,s.TrangThai=="Trống");RefreshData();}},UI.Gray,150);ops.Controls.AddRange(new Control[]{open,transfer,maintenance});right.Controls.Add(ops,0,2);
        var order=UI.Flow();qty.Minimum=1;qty.Value=1;qty.Width=72;order.Controls.Add(UI.Label("Dịch vụ"));order.Controls.Add(services);order.Controls.Add(UI.Label("SL"));order.Controls.Add(qty);add=UI.Button("+ Thêm món",()=>{if(Selected?.MaHD is int h && services.SelectedItem is MenuDichVuDTO m){bills.ThemMon(h,m.MaDV,(int)qty.Value);LoadDetails();}});subtract=UI.Button("− Giảm SL",()=>{if(Selected?.MaHD is int h && SelectedService() is int dv){bills.GiamMon(h,dv,(int)qty.Value);LoadDetails();}});remove=UI.Button("Xóa món",()=>{if(Selected?.MaHD is int h && SelectedService() is int dv && UI.Ask("Xóa món khỏi hóa đơn?")){bills.XoaMon(h,dv);LoadDetails();}},UI.Red);order.Controls.AddRange(new Control[]{add,subtract,remove});right.Controls.Add(order,0,3);
        grid.Columns["MaDV"].Visible=false;grid.Columns["TenDV"].FillWeight=180;grid.Columns["SoLuong"].FillWeight=55;right.Controls.Add(grid,0,4);right.Controls.Add(total,0,5);
        var bottom=UI.Flow();pay=UI.Button("THANH TOÁN",Pay,UI.Green,190);bottom.Controls.Add(pay);right.Controls.Add(bottom,0,6);
        Shown+=(_,_)=>UI.Safe(RefreshData);timer.Tick+=(_,_)=>UpdateClock();timer.Start();FormClosed+=(_,_)=>timer.Dispose();
    }
    private void RefreshData()
    {
        data=tables.DanhSach();serverTime=tables.GioMayChu();clock.Restart();
        int? old=services.SelectedItem is MenuDichVuDTO m?m.MaDV:null;services.DataSource=menu.DanhSach();services.DisplayMember="HienThi";services.ValueMember="MaDV";if(old.HasValue)services.SelectedValue=old.Value;
        board.SuspendLayout();while(board.Controls.Count>0)board.Controls[0].Dispose();buttons.Clear();
        foreach(var t in data){var b=new Button{Size=new Size(175,122),Margin=new Padding(8),ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Font=UI.Font(11,FontStyle.Bold),BackColor=t.TrangThai=="Trống"?UI.Green:t.TrangThai=="Đang chơi"?UI.Red:UI.Gray,UseVisualStyleBackColor=false};b.Click+=(_,_)=>UI.Safe(()=>{selected=t.MaBan;LoadDetails();});buttons[t.MaBan]=b;board.Controls.Add(b);}board.ResumeLayout();
        if(Selected==null)selected=data.FirstOrDefault()?.MaBan;LoadDetails();
    }
    private int? SelectedService(){if(grid.CurrentRow?.DataBoundItem is DataRowView r)return Convert.ToInt32(r["MaDV"]);MessageBox.Show("Hãy chọn một món trong hóa đơn.");return null;}
    private void LoadDetails(){var s=Selected;current.Text=s==null?"Chưa chọn bàn":$"{s.TenBan} • {s.TrangThai} • {s.GiaTheoGio:N0} đ/giờ";bool playing=s?.MaHD!=null;open.Enabled=s?.TrangThai=="Trống";transfer.Enabled=pay.Enabled=add.Enabled=subtract.Enabled=remove.Enabled=playing;maintenance.Enabled=s!=null&&!playing;services.Enabled=qty.Enabled=playing;var dt=playing?bills.ChiTiet(s!.MaHD!.Value):null;grid.DataSource=dt;total.Text="Tiền dịch vụ: "+UI.Money(dt==null?0:UI.Total(dt,"ThanhTien"));foreach(var b in buttons){b.Value.FlatAppearance.BorderSize=b.Key==selected?3:0;b.Value.FlatAppearance.BorderColor=UI.Navy;}UpdateClock();}
    private string TimeText(DateTime start){var span=serverTime+clock.Elapsed-start;if(span<TimeSpan.Zero)span=TimeSpan.Zero;return $"{(int)span.TotalHours:00}:{span.Minutes:00}:{span.Seconds:00}";}
    private void UpdateClock(){foreach(var t in data)if(buttons.TryGetValue(t.MaBan,out var b))b.Text=$"{t.TenBan}\n{t.LoaiBan}\n{t.GiaTheoGio:N0} đ/giờ\n{(t.GioBatDau is DateTime d?$"Đang chơi {TimeText(d)}":t.TrangThai)}";elapsed.Text=Selected?.GioBatDau is DateTime start?$"Hóa đơn #{Selected.MaHD}  |  Bắt đầu {start:dd/MM HH:mm:ss}  |  Đã chơi {TimeText(start)}":"Chọn bàn trống để mở hóa đơn.";}
    private void Transfer(){if(Selected?.MaHD is not int h)return;var available=tables.DanhSach().Where(b=>b.TrangThai=="Trống").ToList();if(available.Count==0)throw new InvalidOperationException("Không có bàn trống.");using var f=new Form();UI.Form(f,"Chuyển bàn",450,200);var l=UI.Table(1,3);l.RowStyles.Add(new RowStyle(SizeType.Absolute,48));l.RowStyles.Add(new RowStyle(SizeType.Absolute,52));l.RowStyles.Add(new RowStyle(SizeType.Percent,100));f.Controls.Add(l);l.Controls.Add(UI.Label("Chọn bàn đích (áp dụng giá bàn đích cho cả phiên)"),0,0);var cb=new ComboBox{Dock=DockStyle.Top,DropDownStyle=ComboBoxStyle.DropDownList,DataSource=available,DisplayMember="TenBan"};l.Controls.Add(cb,0,1);l.Controls.Add(UI.Button("Xác nhận",()=>{if(cb.SelectedItem is BanBidaDTO b){tables.ChuyenBan(h,b.MaBan);selected=b.MaBan;f.DialogResult=DialogResult.OK;}}),0,2);if(f.ShowDialog(this)==DialogResult.OK)RefreshData();}
    private void Pay(){if(Selected?.MaHD is not int h)return;using var f=new frmThanhToan(h);if(f.ShowDialog(this)==DialogResult.OK)RefreshData();else LoadDetails();}
}
