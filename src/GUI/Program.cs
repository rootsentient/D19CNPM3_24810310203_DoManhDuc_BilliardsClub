using System.Windows.Forms;
using System.Globalization;
namespace GUI;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture=new CultureInfo("vi-VN");
        ApplicationConfiguration.Initialize();
        Application.Run(new frmMain());
    }
}
