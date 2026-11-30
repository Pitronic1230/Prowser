using System;
using Microsoft.Web.WebView2.Wpf;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;


namespace Prowser
{
    public partial class MainWindow
	{
        readonly string settingsPath = Path.GetFullPath("./Settings/settings.html");

        //Events
        void SendToJS(string type, object data)
        {
            if (CurrentBrowser != null)
            {
                var message = new { type, data };
                string json = JsonSerializer.Serialize(message);
                CurrentBrowser.CoreWebView2.PostWebMessageAsJson(json);
            }
        }



        public async Task CreateTab(string address = "about:blank")
        {
            var browser = new WebView2();

            var title = new TextBlock
            {
                Text = "Новая вкладка",
                VerticalAlignment = VerticalAlignment.Center
            };

            var closeButton = new Button
            {
                Content = "X",
                Padding = new Thickness(5, 0, 5, 0),
                Margin = new Thickness(8, 0, 0, 0)
            };

            var header = new StackPanel
            {
                Orientation = Orientation.Horizontal
            };

            header.Children.Add(title);
            header.Children.Add(closeButton);

            var tab = new TabItem
            {
                Header = header,
                Content = browser
            };

            closeButton.Click += async (sender, e) =>
            {
                Tabs.Items.Remove(tab);

                if (Tabs.Items.Count == 0)
                    await CreateTab();
            };

            browser.NavigationCompleted += (sender, e) =>
            {
                string pageTitle = browser.CoreWebView2?.DocumentTitle ?? "";

                if (string.IsNullOrWhiteSpace(pageTitle))
                    title.Text = "Новая вкладка";
                else if (pageTitle.Length > 15)
                    title.Text = pageTitle[..15] +"...";

                if (Tabs.SelectedItem == tab)
                    UpdateAddressBar();
            };

            Tabs.Items.Add(tab);
            Tabs.SelectedItem = tab;

            await browser.EnsureCoreWebView2Async();


            browser.Source = new Uri(address);
        }

        private async void NewTab_Click(object sender, RoutedEventArgs e) => await CreateTab();

        private async void Settings_Click(object sender, RoutedEventArgs e)
        {
            await CreateTab(settingsPath);

            if (CurrentBrowser != null)
            {
                const string settingsJsonPath = "Settings/settings.json";
                if (!File.Exists(settingsJsonPath)) File.WriteAllText(settingsJsonPath, "default-light.css");

                string json = File.ReadAllText(settingsJsonPath);


                Print("Json: " + json);

                CurrentBrowser.CoreWebView2.WebMessageReceived += MainWindow_WebMessageReceived;

                void OnLoaded(object? sender, CoreWebView2NavigationCompletedEventArgs e)
                {
                    CurrentBrowser?.CoreWebView2.NavigationCompleted -= OnLoaded;
                    if (e.IsSuccess)
                        SendToJS("settingsJson", json); // HACK: Почему-то message == undefinded в 
                }

                CurrentBrowser.CoreWebView2.NavigationCompleted += OnLoaded;
            }

        }

        private async void MainWindow_WebMessageReceived(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs e)
        {
            //string message = e.TryGetWebMessageAsString();


            //if (message == "JS ready")
            //{
            //    if (CurrentBrowser != null)
            //    {
            //        string[] stylesFiles = Directory.GetFiles(Path.GetFullPath("./Settings/themes"));
            //        List<string> stylesPaths = [];

            //        if (File.Exists(settingsPath)) // Settings site
            //        {
            //            foreach (var styleFile in stylesFiles)
            //            { 
            //                stylesPaths?.Add(styleFile);
            //                CurrentBrowser.CoreWebView2.PostWebMessageAsString(styleFile);
            //            }
            //        } else FileDoesntExistMessage("settings.html (главный файл страницы настроек)");

            //    } else Print("CurrentBrowser is null");
            //}

            //Print("message: " + message);
            //string settingsJsonPath = "Settings/settings.json";
            //string json = JsonSerializer.Serialize(message);
            //File.WriteAllText(settingsJsonPath, json);
            //Print("settings JSON: " + File.ReadAllText(settingsJsonPath));






            // test of JSON

            using JsonDocument json = JsonDocument.Parse(e.WebMessageAsJson);
            string type = json.RootElement.GetProperty("type").GetString() ?? "";

            switch (type)
            {
                case "JS ready":
                    if (CurrentBrowser != null)
                    {
                        string[] stylesFiles = Directory.GetFiles(Path.GetFullPath("./Settings/themes"));

                        if (File.Exists(settingsPath)) // Settings site
                        {
                            foreach (var styleFile in stylesFiles)
                                CurrentBrowser.CoreWebView2.PostWebMessageAsString(styleFile);
                        } else FileDoesntExistMessage("settings.html (главный файл страницы настроек)");
                    } else Print("CurrentBrowser is null");

                    break;
                case "selectedTheme":
                    var data = json.RootElement.GetProperty("data");
                    File.WriteAllText("Settings/settings.json", JsonSerializer.Serialize(data));
                    Print($"data: {data}");
                    break;
            }
        }

        private void Go_Click(object sender, RoutedEventArgs e)
        {
            var browser = CurrentBrowser;

            if (browser == null)
                return;

            string address = AddressBar.Text.Trim();

            if (string.IsNullOrWhiteSpace(address))
                return;

            if (Uri.TryCreate(address, UriKind.Absolute, out var uri) &&
                (uri.Scheme == "http" || uri.Scheme == "https"))
            {
                browser.Source = uri;
                return;
            }

            if (!address.Contains(' ') &&
                address.Contains('.') &&
                Uri.TryCreate("https://" + address, UriKind.Absolute, out uri))
            {
                browser.Source = uri;
                return;
            }

            browser.Source = new Uri("https://www.google.com/search?q=" + Uri.EscapeDataString(address));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentBrowser?.CanGoBack == true)
                CurrentBrowser.GoBack();
        }

        private void Forward_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentBrowser?.CanGoForward == true)
                CurrentBrowser.GoForward();
        }

        private void Reload_Click(object sender, RoutedEventArgs e) => CurrentBrowser?.Reload();

        private void UpdateAddressBar() => AddressBar.Text = CurrentBrowser?.Source?.ToString() ?? "";

        private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source != Tabs)
                return;

            UpdateAddressBar();
        }

        private void Address_Click(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) Go_Click(sender, e); } // Enter for address
    }
}