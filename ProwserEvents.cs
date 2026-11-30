using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;


namespace Prowser
{
    public partial class MainWindow
    {
        // Path to settings tab
        readonly string settingsPath = Path.GetFullPath("./Settings/settings.html");

        //Func for fast message to JS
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
                    title.Text = pageTitle[..15] + "...";

                if (Tabs.SelectedItem == tab)
                    UpdateAddressBar();
            };

            Tabs.Items.Add(tab);
            Tabs.SelectedItem = tab;

            await browser.EnsureCoreWebView2Async();

            browser.Source = new Uri(address);
        }

        private async void NewTab_Click(object sender, RoutedEventArgs e) => await CreateTab();

        // Button to open settings
        private async void Settings_Click(object sender, RoutedEventArgs e)
        {
            await CreateTab(settingsPath);

            if (CurrentBrowser != null)
            {
                const string settingsJsonPath = "Settings/settings.json"; // Path for saving settings
                if (!File.Exists(settingsJsonPath)) File.WriteAllText(settingsJsonPath, "default-light.css"); // Checl setting json

                // Text for serializing
                string json = File.ReadAllText(settingsJsonPath);

                Print("Json: " + json); // All Print funs is temporary. Just for testings. Full debug console im do on final or when project begin hard

                CurrentBrowser.CoreWebView2.WebMessageReceived += MainWindow_WebMessageReceived; // Attach event for receive messages from JS

                void OnLoaded(object? sender, CoreWebView2NavigationCompletedEventArgs e) // When settings tab is loaded. It important. Im novice and async is so hard to my understand so im ask chatGPT for help. Sorry
                {
                    CurrentBrowser?.CoreWebView2.NavigationCompleted -= OnLoaded; // Save from duplicate attaches 
                    if (e.IsSuccess)
                        SendToJS("settingsJson", json);
                }

                CurrentBrowser.CoreWebView2.NavigationCompleted += OnLoaded; // Attach event only when page is loaded
            }

            UpdateAddressBar(); // Update for change page title
        }

        private async void MainWindow_WebMessageReceived(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs e)
        {
            // Get message from JS and parse to separate type and data
            using JsonDocument json = JsonDocument.Parse(e.WebMessageAsJson);
            string type = json.RootElement.GetProperty("type").GetString() ?? "";

            switch (type)
            {
                case "JS ready": // If JS tell "JS ready" C# tell JS theme files to load themeSelector options
                    if (CurrentBrowser != null)
                    {
                        string[] stylesFiles = Directory.GetFiles(Path.GetFullPath("./Settings/themes"));

                        if (File.Exists(settingsPath)) // Settings site
                        {
                            foreach (var styleFile in stylesFiles)
                                CurrentBrowser.CoreWebView2.PostWebMessageAsString(styleFile);
                        } else FileDoesntExistMessage("settings.html (main file for settings tab)");
                    } else Print("CurrentBrowser is null");

                    break;
                case "selectedTheme": // Gain selected theme for save in setting.json and use this theme in future settings open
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
        } // "Go" button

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

        private void UpdateAddressBar() => AddressBar.Text = CurrentBrowser?.Source?.ToString() ?? ""; // Just for fast rename page

        private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source != Tabs)
                return;

            UpdateAddressBar();
        } // On select other page

        private void Address_Click(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) Go_Click(sender, e); } // Enter for address
    }
}