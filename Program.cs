using System;
using System.Windows.Forms;

namespace BT_QuanLyThongTinSinhVien
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmQuanLyThongTinSinhVien());
        }
    }
}
