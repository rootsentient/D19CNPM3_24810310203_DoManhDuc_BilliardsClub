using BUS;
using System.Globalization;
namespace GUI;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("vi-VN");
        string path=Path.Combine(AppContext.BaseDirectory,"connection.txt");
        string local=Path.Combine(AppContext.BaseDirectory,"connection.local.txt");
        try {
            string? value=Environment.GetEnvironmentVariable("BILLIARDS_CONNECTION");
            if(string.IsNullOrWhiteSpace(value))value=File.ReadAllText(File.Exists(local)?local:path).Trim();
            CauHinhBUS.KetNoi(value);
            Application.Run(new frmMain());
        } catch(Exception ex){MessageBox.Show("Không thể khởi động ứng dụng. Kiểm tra SQL Server, chạy Database/ScriptDB.sql và sửa connection.txt.\n\n"+ex.Message,"BilliardsClub",MessageBoxButtons.OK,MessageBoxIcon.Error);}
    }
}
