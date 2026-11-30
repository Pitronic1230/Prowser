using Microsoft.Web.WebView2.Wpf;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;

namespace Prowser
{
    internal static partial class WinApi
    {
        [DllImport("kernel32.dll")]
        public static extern bool AllocConsole();

        [DllImport("kernel32.dll")]
        public static extern bool FreeConsole();
    }


    public partial class MainWindow : Window
    {
        [Conditional("DEBUG")]
        internal static void Print() => Console.WriteLine();

        [Conditional("DEBUG")]
        internal static void Print(string text) => Console.WriteLine(text);

        internal static void FileDoesntExistMessage(string file)
        {
            MessageBox.Show($"Файл {file} отсутствует. \n" +
                $"Попробуй переустановить Prowser. Если не поможет - пиши мне в дс pitronic");
        }



        public MainWindow()
        {
            InitializeComponent();
#pragma warning disable CS4014 // Так как этот вызов не ожидается, выполнение существующего метода продолжается до тех пор, пока вызов не будет завершен
            CreateTab();
#pragma warning restore CS4014 // Так как этот вызов не ожидается, выполнение существующего метода продолжается до тех пор, пока вызов не будет завершен

#if DEBUG
            WinApi.AllocConsole();
#endif      
        }



        private WebView2? CurrentBrowser => (Tabs.SelectedItem as TabItem)?.Content as WebView2;
    }
}