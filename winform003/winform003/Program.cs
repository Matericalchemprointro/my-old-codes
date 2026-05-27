using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; // 如果想在下面使用application不報錯，必須提前在這加入這一行
namespace winform003
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();//啟用視覺樣式
            Application.SetCompatibleTextRenderingDefault(false);//設置兼容文本渲染默認值
            Application.Run(new FrmLogin()); // 啟動應用程序，並顯示FrmLogin窗體
        }
    }
}
