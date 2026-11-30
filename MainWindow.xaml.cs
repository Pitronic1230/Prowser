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

        // <summary>
        // Print work only for "DEBUG" configuration.
        // Print text in console.
        // Console open also only in DEBUG config
        // </summary
        [Conditional("DEBUG")]
        internal static void Print() => Console.WriteLine();

        [Conditional("DEBUG")]
        internal static void Print(string text) => Console.WriteLine(text);

        // Func for fast display of error. Because im lazy to write this, sorry
        internal static void FileDoesntExistMessage(string file)
        {
            MessageBox.Show(
                $"File {file} doesnt exist.\n" +
                "Try to download Prowser again.\n" +
                "If this dont help - tell me in discord: pitronic");
        }


        // Main func. Im try to dont touch it. Want to do this clean
        public MainWindow()
        {
            InitializeComponent();

#pragma warning disable CS4014 // Так как этот вызов не ожидается, выполнение существующего метода продолжается до тех пор, пока вызов не будет завершен
            CreateTab();
#pragma warning restore CS4014 // Так как этот вызов не ожидается, выполнение существующего метода продолжается до тех пор, пока вызов не будет завершен

#if DEBUG
            // This is console for Print func
            WinApi.AllocConsole();
#endif      
        }


        // Create Browser
        private WebView2? CurrentBrowser => (Tabs.SelectedItem as TabItem)?.Content as WebView2;
    }
}