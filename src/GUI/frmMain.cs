using System.Windows.Forms;
using BUS;
using DTO;
using System.Drawing;
namespace GUI;
public class frmMain : Form
{
    private readonly BanBidaBUS tables = new();
    private readonly HoaDonBUS bills = new();
    private readonly MenuDichVuBUS menu = new();
    private readonly TableLayoutPanel cards = new() { Dock = DockStyle.Fill, ColumnCount = 3, AutoScroll = true };
    private readonly DataGridView grid = Ui.Grid();
    private readonly Label selected = Ui.Label("Chọn bàn", 18, true), status = Ui.Label(""), overview = Ui.Label("", 11, true);
    private readonly Label timeMoney = Ui.Label(""), serviceMoney = Ui.Label(""), total = Ui.Label("", 19, true), pending = Ui.Label("");
    private readonly ComboBox service = new() { DropDownStyle = ComboBoxStyle.DropDownList, DropDownWidth = 420, Dock = DockStyle.Fill, Margin = new Padding(4,5,4,3) };
    private readonly NumericUpDown qty = Ui.Number(1, 100000, 1);
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1000 };
    private readonly Dictionary<int, Button> cardButtons = new();
    private readonly Button openButton, addButton, removeButton, payButton;
    private List<BanBidaDTO> data = new();
    private BanBidaDTO? current;
    private decimal serviceTotal;

    // Fixed, DPI-scaled rows prevent nested AutoSize tables from expanding beyond the window.
    private static TableLayoutPanel Layout(int columns, int rows)
    {
        return new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = false,
            ColumnCount = columns, RowCount = rows, GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
            Margin = Padding.Empty, Padding = Padding.Empty };
    }
    private static void FixedRow(TableLayoutPanel panel, int height) => panel.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
    private static void FitLabel(Label label, Padding margin)
    {
        label.AutoSize = false; label.Dock = DockStyle.Fill; label.AutoEllipsis = true;
        label.MinimumSize = Size.Empty; label.Margin = margin; label.TextAlign = ContentAlignment.MiddleLeft;
    }
    private static Button FitButton(string text, Action action, Color? color = null)
    {
        var button = Ui.Button(text, action, color);
        button.AutoSize = false; button.MinimumSize = Size.Empty; button.Dock = DockStyle.Fill;
        button.Margin = new Padding(3, 3, 3, 3); button.Padding = new Padding(3);
        button.TextAlign = ContentAlignment.MiddleCenter; button.UseVisualStyleBackColor = false;
        return button;
    }
    private void ConfigureDetailGrid()
    {
        grid.AutoGenerateColumns = false; grid.Columns.Clear(); grid.Margin = new Padding(3, 4, 3, 4);
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Ui.Navy;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        AddColumn("TenDV", "Dịch vụ", 150, 90, false);
        AddColumn("SoLuong", "SL", 45, 40, true);
        AddColumn("DonGia", "Đơn giá", 85, 65, true);
        AddColumn("ThanhTien", "Thành tiền", 100, 78, true);
    }
    private void AddColumn(string property, string caption, float weight, int min, bool numeric)
    {
        var column = new DataGridViewTextBoxColumn { Name = property, DataPropertyName = property,
            HeaderText = caption, FillWeight = weight, MinimumWidth = min, ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill };
        if (numeric) { column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; column.DefaultCellStyle.Format = "N0"; }
        grid.Columns.Add(column);
    }
    public frmMain()
    {
        Ui.FormStyle(this, "Billiards Club | Quản lý câu lạc bộ bida", 1280, 820);
        AutoScaleDimensions = new SizeF(96F, 96F); AutoScaleMode = AutoScaleMode.Dpi;
        MinimumSize = new Size(940, 660); WindowState = FormWindowState.Maximized;
        SuspendLayout();
        var root = Layout(2, 2);
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        FixedRow(root, 64); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var bar = Layout(5, 1); bar.BackColor = Ui.Navy; bar.Padding = new Padding(12, 7, 12, 7);
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 245));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var brand = Ui.Label("BILLIARDS CLUB", 17, true); brand.ForeColor = Color.White;
        FitLabel(brand, new Padding(3)); bar.Controls.Add(brand, 0, 0);
        bar.Controls.Add(FitButton("Làm mới", RefreshAll), 1, 0);
        bar.Controls.Add(FitButton("Quản lý menu", () => { using var f = new frmQuanLyMenu(); f.ShowDialog(this); RefreshAll(); }), 2, 0);
        bar.Controls.Add(FitButton("Báo cáo / Thống kê", () => { using var f = new frmStatistics(); f.ShowDialog(this); }), 3, 0);
        root.Controls.Add(bar, 0, 0); root.SetColumnSpan(bar, 2);

        var left = Layout(1, 4); left.Padding = new Padding(12); left.Margin = new Padding(8);
        left.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        FixedRow(left, 44); FixedRow(left, 32); FixedRow(left, 28); left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var heading = Ui.Label("SƠ ĐỒ BÀN", 18, true); FitLabel(heading, new Padding(4));
        FitLabel(overview, new Padding(4));
        left.Controls.Add(heading, 0, 0); left.Controls.Add(overview, 0, 1);
        var legend = Layout(2, 1); legend.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); legend.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        legend.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var freeLegend = Ui.Label("● Trống", 10, true); freeLegend.ForeColor = Ui.Teal; FitLabel(freeLegend, new Padding(4, 0, 4, 0));
        var usedLegend = Ui.Label("● Đang chơi", 10, true); usedLegend.ForeColor = Ui.Gold; FitLabel(usedLegend, new Padding(4, 0, 4, 0));
        legend.Controls.Add(freeLegend, 0, 0); legend.Controls.Add(usedLegend, 1, 0); left.Controls.Add(legend, 0, 2);
        cards.AutoSize = false; cards.Margin = Padding.Empty;
        for (int i = 0; i < 3; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
        left.Controls.Add(cards, 0, 3); root.Controls.Add(left, 0, 1);

        var right = Layout(1, 9); right.Padding = new Padding(12); right.Margin = new Padding(0, 8, 8, 8); right.BackColor = Color.White;
        right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (int height in new[] { 43, 29, 43, 25, 36, 31, 46 }) FixedRow(right, height);
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); FixedRow(right, 154);
        FitLabel(selected, new Padding(3)); FitLabel(status, new Padding(3)); FitLabel(pending, new Padding(3));
        root.Controls.Add(right, 1, 1); right.Controls.Add(selected, 0, 0); right.Controls.Add(status, 0, 1);
        openButton = FitButton("Mở bàn / Bắt đầu chơi", OpenTable); right.Controls.Add(openButton, 0, 2);

        var captions = Layout(2, 1); captions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); captions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
        captions.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var serviceCaption = Ui.Label("GỌI DỊCH VỤ", 10, true); FitLabel(serviceCaption, new Padding(3, 0, 3, 0));
        var qtyCaption = Ui.Label("SỐ LƯỢNG", 10, true); FitLabel(qtyCaption, new Padding(3, 0, 3, 0));
        captions.Controls.Add(serviceCaption, 0, 0); captions.Controls.Add(qtyCaption, 1, 0); right.Controls.Add(captions, 0, 3);
        var input = Layout(2, 1); input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); input.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
        input.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        service.Margin = new Padding(3, 3, 3, 3); qty.Margin = new Padding(3, 3, 3, 3); qty.Dock = DockStyle.Fill;
        input.Controls.Add(service, 0, 0); input.Controls.Add(qty, 1, 0); right.Controls.Add(input, 0, 4);
        pending.ForeColor = Ui.Teal; right.Controls.Add(pending, 0, 5);
        var buttons = Layout(2, 1); buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        addButton = FitButton("+ Gọi dịch vụ", AddService); removeButton = FitButton("Hủy SL đã chọn", RemoveService, Ui.Gold);
        buttons.Controls.Add(addButton, 0, 0); buttons.Controls.Add(removeButton, 1, 0); right.Controls.Add(buttons, 0, 6);
        ConfigureDetailGrid(); right.Controls.Add(grid, 0, 7);

        var footer = Layout(2, 3); footer.BackColor = Ui.Pale; footer.Padding = new Padding(8); footer.Margin = new Padding(3, 5, 3, 0);
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        FixedRow(footer, 32); FixedRow(footer, 52); footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        FitLabel(timeMoney, new Padding(4)); FitLabel(serviceMoney, new Padding(4)); FitLabel(total, new Padding(4));
        total.Font = new Font("Segoe UI", 17, FontStyle.Bold);
        footer.Controls.Add(timeMoney, 0, 0); footer.Controls.Add(serviceMoney, 1, 0); footer.Controls.Add(total, 0, 1); footer.SetColumnSpan(total, 2);
        payButton = FitButton("Xác nhận thanh toán", Pay); footer.Controls.Add(payButton, 0, 2); footer.SetColumnSpan(payButton, 2);
        right.Controls.Add(footer, 0, 8);
        service.SelectedIndexChanged += (_, _) => UpdatePending(); qty.ValueChanged += (_, _) => UpdatePending();
        grid.SelectionChanged += (_, _) => UpdateActions();
        Shown += (_, _) => Ui.Safe(RefreshAll); timer.Tick += (_, _) => UpdateLabels(); timer.Start(); FormClosed += (_, _) => timer.Dispose();
        UpdateLabels(); ResumeLayout(true);
    }
    private void RefreshAll()
    {
        var oldId = current?.MaBan; data = tables.GetAll(); current = data.FirstOrDefault(x => x.MaBan == oldId);
        cards.SuspendLayout(); foreach (var b in cardButtons.Values) b.Dispose(); cards.Controls.Clear(); cardButtons.Clear(); cards.RowStyles.Clear();
        cards.RowCount = Math.Max(1, (data.Count + 2) / 3);
        for (int i = 0; i < cards.RowCount; i++) cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / cards.RowCount));
        for (int i = 0; i < data.Count; i++)
        {
            var b = data[i];
            var button = new Button { Dock = DockStyle.Fill, Margin = new Padding(6), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), Tag = b.MaBan, Cursor = Cursors.Hand };
            button.Click += (_, _) => Ui.Safe(() => { current = data.First(x => x.MaBan == b.MaBan); qty.Value = 1; RefreshDetail(); UpdateLabels(); });
            cards.Controls.Add(button, i % 3, i / 3); cardButtons[b.MaBan] = button;
        }
        cards.ResumeLayout(); overview.Text = $"{data.Count} bàn   |   Trống: {data.Count(x => !x.DangChoi)}   |   Đang chơi: {data.Count(x => x.DangChoi)}";
        RefreshDetail(); UpdateLabels();
    }
    private void RefreshDetail()
    {
        var itemId = (service.SelectedItem as MenuDichVuDTO)?.MaDV;
        var items = menu.GetAll(true); service.DataSource = items;
        if (itemId.HasValue) { var ix = items.FindIndex(x => x.MaDV == itemId.Value); if (ix >= 0) service.SelectedIndex = ix; }
        var lines = current?.MaHD is int id ? bills.GetDetails(id) : new List<ChiTietHoaDonDTO>();
        grid.DataSource = lines; serviceTotal = lines.Sum(x => x.ThanhTien);
        UpdatePending(); UpdateActions();
    }
    private static TimeSpan Elapsed(BanBidaDTO b) => TimeSpan.FromSeconds(Math.Max(0, Math.Floor((DateTime.Now - (b.BatDau ?? DateTime.Now)).TotalSeconds)));
    private void UpdateLabels()
    {
        foreach (var b in data)
        {
            if (!cardButtons.TryGetValue(b.MaBan, out var btn)) continue;
            bool active = current?.MaBan == b.MaBan;
            btn.BackColor = b.DangChoi ? Ui.Gold : Color.FromArgb(222, 242, 236);
            btn.ForeColor = b.DangChoi ? Color.White : Ui.Teal;
            btn.FlatAppearance.BorderColor = active ? Ui.Navy : Color.FromArgb(188, 220, 210);
            btn.FlatAppearance.BorderSize = active ? 3 : 1;
            btn.Text = $"{b.TenBan}\n{(b.DangChoi ? "ĐANG CHƠI\n" + Ui.Duration(Elapsed(b)) : "TRỐNG\nSẵn sàng")}\n{Ui.Money(b.GiaGio)}/giờ";
        }
        selected.Text = current?.TenBan ?? "Chọn bàn để phục vụ";
        decimal room = 0;
        if (current is { DangChoi: true } b2)
        {
            var elapsed = Elapsed(b2); var price = b2.GiaGioHoaDon ?? b2.GiaGio;
            room = Math.Round((decimal)elapsed.TotalSeconds * price / 3600m, 0, MidpointRounding.AwayFromZero);
            status.Text = $"Đang chơi  |  {Ui.Duration(elapsed)}  |  {Ui.Money(price)}/giờ";
        }
        else status.Text = current == null ? "Chọn một bàn ở sơ đồ bên trái." : $"Bàn trống  |  {Ui.Money(current.GiaGio)}/giờ";
        timeMoney.Text = $"Tiền giờ: {Ui.Money(room)}"; serviceMoney.Text = $"Tiền dịch vụ: {Ui.Money(serviceTotal)}";
        total.Text = $"Tổng tạm tính: {Ui.Money(room + serviceTotal)}"; UpdateActions();
    }
    private void UpdatePending()
    {
        pending.Text = current?.DangChoi != true ? "Mở bàn để gọi dịch vụ." : service.SelectedItem is MenuDichVuDTO item ? $"Đang chọn: {qty.Value:N0} × {Ui.Money(item.DonGia)} = {Ui.Money(qty.Value * item.DonGia)} (chưa gọi)" : "Chưa chọn dịch vụ";
        UpdateActions();
    }
    private void UpdateActions()
    {
        bool playing = current?.DangChoi == true;
        openButton.Enabled = current != null && !playing;
        openButton.Text = playing ? "Bàn đang hoạt động" : "Mở bàn / Bắt đầu chơi";
        openButton.BackColor = openButton.Enabled ? Ui.Teal : Color.FromArgb(224, 231, 234);
        addButton.Enabled = playing && service.SelectedItem != null;
        removeButton.Enabled = playing && grid.CurrentRow?.DataBoundItem is ChiTietHoaDonDTO;
        payButton.Enabled = playing; service.Enabled = playing; qty.Enabled = playing;
    }
    private int ActiveId() => current?.MaHD ?? throw new InvalidOperationException("Chọn bàn đang chơi trước.");
    private void OpenTable() { if (current == null) throw new InvalidOperationException("Chọn bàn trước."); tables.MoBan(current.MaBan); RefreshAll(); }
    private void AddService() { var id = ActiveId(); if (service.SelectedItem is not MenuDichVuDTO item) throw new InvalidOperationException("Chọn dịch vụ."); bills.AddService(id, item.MaDV, (int)qty.Value); qty.Value = 1; RefreshDetail(); UpdateLabels(); }
    private void RemoveService() { var id = ActiveId(); if (grid.CurrentRow?.DataBoundItem is not ChiTietHoaDonDTO line) throw new InvalidOperationException("Chọn dòng dịch vụ cần hủy."); if (MessageBox.Show($"Hủy {(int)qty.Value} × {line.TenDV} và hoàn kho?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return; bills.RemoveService(id, line.MaCT, (int)qty.Value); qty.Value = 1; RefreshDetail(); UpdateLabels(); }
    private void Pay() { var id = ActiveId(); using var f = new frmThanhToan(id); f.ShowDialog(this); RefreshAll(); }
}
