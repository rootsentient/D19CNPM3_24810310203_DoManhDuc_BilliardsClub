using System.Windows.Forms;
using BUS;
using DTO;
namespace GUI;
public class frmThanhToan : Form
{
    private readonly HoaDonBUS bus=new();private readonly int id;private readonly Label summary=Ui.Label("",14,true);private readonly DataGridView grid=Ui.Grid();private readonly System.Windows.Forms.Timer timer=new(){Interval=1000};
    public frmThanhToan(int id)
    {
        this.id=id;Ui.FormStyle(this,"Xác nhận thanh toán",760,570);var root=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=4,Padding=new Padding(20)};root.RowStyles.Add(new RowStyle(SizeType.Absolute,45));root.RowStyles.Add(new RowStyle(SizeType.Absolute,160));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.Absolute,60));Controls.Add(root);root.Controls.Add(Ui.Label("XÁC NHẬN THANH TOÁN",19,true),0,0);root.Controls.Add(summary,0,1);root.Controls.Add(grid,0,2);var actions=Ui.Flow();actions.Controls.Add(Ui.Button("Thanh toán",Confirm));actions.Controls.Add(Ui.Button("Quay lại",Close,Ui.Navy));root.Controls.Add(actions,0,3);Shown+=(_,_)=>Ui.Safe(()=>{grid.DataSource=bus.GetDetails(id);Ui.Headers(grid,("TenDV","Dịch vụ"),("SoLuong","SL"),("DonGia","Đơn giá"),("ThanhTien","Thành tiền"));foreach(var k in new[]{"MaCT","MaDV"})if(grid.Columns.Contains(k))grid.Columns[k]!.Visible=false;RefreshAmount();});timer.Tick+=(_,_)=>{try{RefreshAmount();}catch{timer.Stop();}};timer.Start();FormClosed+=(_,_)=>timer.Dispose();
    }
    private void RefreshAmount(){HoaDonDTO h=bus.Estimate(id);summary.Text=$"{h.TenBan} | Hóa đơn #{h.MaHD}\nBắt đầu: {h.BatDau:dd/MM/yyyy HH:mm:ss}\nThời gian tính phí: {h.SoPhut} phút\nTiền giờ: {Ui.Money(h.TienGio)}   |   Dịch vụ: {Ui.Money(h.TienDichVu)}\nTỔNG: {Ui.Money(h.TongTien)}";}
    private void Confirm(){if(MessageBox.Show("Chốt hóa đơn theo thời gian tại thời điểm xác nhận?","Thanh toán",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;var h=bus.Pay(id);timer.Stop();MessageBox.Show($"Thanh toán thành công!\nHóa đơn #{h.MaHD}\nTổng tiền: {Ui.Money(h.TongTien)}","Hoàn tất");DialogResult=DialogResult.OK;Close();}
}
