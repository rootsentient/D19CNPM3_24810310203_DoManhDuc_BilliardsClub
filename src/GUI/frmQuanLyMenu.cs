using System.Windows.Forms;
using BUS;
using DTO;
namespace GUI;
public class frmQuanLyMenu:Form
{
    private readonly MenuDichVuBUS bus=new();private readonly DataGridView grid=Ui.Grid();private readonly TextBox name=new(){Width=210};private readonly NumericUpDown price=Ui.Number(1,100000000,10000),stock=Ui.Number(0,100000000,0),threshold=Ui.Number(0,100000000,5),delta=Ui.Number(-100000000,100000000,10);private readonly CheckBox active=new(){Text="Đang bán",Checked=true,AutoSize=true};private int id;
    public frmQuanLyMenu()
    {
        Ui.FormStyle(this,"Quản lý menu dịch vụ và tồn kho",1000,640);var root=new TableLayoutPanel{Dock=DockStyle.Fill,RowCount=3,ColumnCount=1,Padding=new Padding(15)};root.RowStyles.Add(new RowStyle(SizeType.Absolute,45));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.Absolute,170));Controls.Add(root);root.Controls.Add(Ui.Label("QUẢN LÝ DỊCH VỤ",18,true),0,0);root.Controls.Add(grid,0,1);var fields=Ui.Flow();fields.Controls.AddRange(new Control[]{Ui.Label("Tên món"),name,Ui.Label("Đơn giá"),price,Ui.Label("Kho ban đầu"),stock,Ui.Label("Ngưỡng"),threshold,active,Ui.Button("Thêm mới",Clear),Ui.Button("Lưu",Save),Ui.Label("Điều chỉnh kho (+/-)"),delta,Ui.Button("Cập nhật kho",Adjust)});root.Controls.Add(fields,0,2);grid.CellClick+=(_,e)=>{if(e.RowIndex>=0&&grid.Rows[e.RowIndex].DataBoundItem is MenuDichVuDTO x){id=x.MaDV;name.Text=x.TenDV;price.Value=Math.Min(price.Maximum,x.DonGia);stock.Value=Math.Min(stock.Maximum,x.TonKho);threshold.Value=Math.Min(threshold.Maximum,x.NguongCanhBao);active.Checked=x.DangBan;stock.Enabled=false;}};Shown+=(_,_)=>Ui.Safe(LoadData);
    }
    private void LoadData(){grid.DataSource=bus.GetAll();Ui.Headers(grid,("MaDV","Mã"),("TenDV","Tên dịch vụ"),("DonGia","Đơn giá"),("TonKho","Tồn kho"),("NguongCanhBao","Ngưỡng"),("DangBan","Đang bán"));Clear();}
    private void Clear(){id=0;name.Clear();price.Value=10000;stock.Value=0;threshold.Value=5;active.Checked=true;stock.Enabled=true;grid.ClearSelection();}
    private void Save(){bus.Save(new MenuDichVuDTO(id,name.Text,price.Value,(int)stock.Value,(int)threshold.Value,active.Checked));LoadData();}
    private void Adjust(){bus.AdjustStock(id,(int)delta.Value);LoadData();}
}
