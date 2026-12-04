using System.Windows.Forms;
using System.Drawing;
using BUS;
using DTO;
namespace GUI;
public class frmThanhToan : Form
{
    private readonly HoaDonBUS bus = new(); private readonly int id;
    private readonly Label summary = Ui.Label("", 12), total = Ui.Label("", 21, true);
    private readonly DataGridView grid = Ui.Grid();
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1000 };
    public frmThanhToan(int id)
    {
        this.id = id; Ui.FormStyle(this, "Xác nhận thanh toán", 820, 640);
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(20) };
        foreach (int h in new[] { 45, 155 }) root.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        Controls.Add(root); root.Controls.Add(Ui.Label("XÁC NHẬN THANH TOÁN", 20, true), 0, 0); root.Controls.Add(summary, 0, 1); root.Controls.Add(grid, 0, 2);
        total.ForeColor = Ui.Teal; root.Controls.Add(total, 0, 3);
        var actions = Ui.Flow(); actions.Controls.Add(Ui.Button("Thanh toán & đóng bàn", Confirm)); actions.Controls.Add(Ui.Button("Quay lại", Close, Ui.Navy)); root.Controls.Add(actions, 0, 4);
        Shown += (_, _) => Ui.Safe(() => { grid.DataSource = bus.GetDetails(id); Ui.DetailHeaders(grid); RefreshAmount(); });
        timer.Tick += (_, _) => { try { RefreshAmount(); } catch { timer.Stop(); } }; timer.Start(); FormClosed += (_, _) => timer.Dispose();
    }
    private void RefreshAmount()
    {
        HoaDonDTO h = bus.Estimate(id);
        var elapsed = TimeSpan.FromSeconds(Math.Max(0, Math.Floor(((h.KetThuc ?? DateTime.Now) - h.BatDau).TotalSeconds)));
        summary.Text = $"{h.TenBan}  |  Hóa đơn #{h.MaHD}\nBắt đầu: {h.BatDau:dd/MM/yyyy HH:mm:ss}\nThời gian chơi: {Ui.Duration(elapsed)}  |  {Ui.Money(h.GiaGio)}/giờ\nTiền giờ: {Ui.Money(h.TienGio)}   |   Tiền dịch vụ: {Ui.Money(h.TienDichVu)}\nTính theo giây thực tế, làm tròn đến đồng.";
        total.Text = $"TỔNG THANH TOÁN: {Ui.Money(h.TongTien)}";
    }
    private void Confirm()
    {
        if (MessageBox.Show("Chốt hóa đơn theo thời gian tại thời điểm xác nhận?", "Thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        var h = bus.Pay(id); timer.Stop(); MessageBox.Show($"Thanh toán thành công!\nHóa đơn #{h.MaHD}\nTổng tiền: {Ui.Money(h.TongTien)}", "Hoàn tất"); DialogResult = DialogResult.OK; Close();
    }
}
