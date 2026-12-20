using Microsoft.Web.WebView2.Core;
using System.Security.Policy;
namespace Project1
{
    public partial class Form1 : Form
    {
        private List<string> Keywords = new List<string>();
        public Form1()
        {
            InitializeComponent();
            MainForm_Load();
        }
        private async void MainForm_Load()
        {
            BackButton.Enabled = false;
            ForwardButton.Enabled = false;

            await webView.EnsureCoreWebView2Async();
            webView.CoreWebView2.Navigate("https://duckduckgo.com/");

            webView.CoreWebView2.HistoryChanged += (s, e) =>
            {
                BackButton.Enabled = webView.CanGoBack;
                ForwardButton.Enabled = webView.CanGoForward;
            };
            webView.CoreWebView2.NavigationStarting += CoreWebView2_NavigationStarting;
        }

        private void Toolstrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            if (webView.CanGoBack)
            {
                webView.GoBack();
            }
        }
        private void ForwardButton_Click(object sender, EventArgs e)
        {
            if (webView.CanGoForward)
            {
                webView.GoForward();
            }
        }

        private void GoButton_Click(object sender, EventArgs e)
        {
            string url = adressBar.Text.Trim();
            if (string.IsNullOrEmpty(url))

            {
                MessageBox.Show("The URL cannot be empty. >:(");
                return;
            }

            //i'm confused
            //if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && !url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            //{
            //    url = "https://" + url;
            //}

            if (Uri.TryCreate(url, UriKind.Absolute, out Uri uri) &&
               (uri.Scheme == Uri.UriSchemeHttp ||
                uri.Scheme == Uri.UriSchemeHttps))
            {
                webView.CoreWebView2.Navigate(uri.AbsoluteUri);
            }
            else
            {
                MessageBox.Show("Add https:// or http:// first!!!");
            }    
            //adressBar.Text = url;
            //webView.CoreWebView2.Navigate(url);
        }

        private void HomeButton_Click(object sender, EventArgs e)
        {
            webView.CoreWebView2.Navigate("https://duckduckgo.com/");
        }

        private void adressBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                GoButton.PerformClick();
            }
        }

        private void viewKeywordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ViewKeywords f = new ViewKeywords(Keywords))
            {
                f.ShowDialog();
            }
        }

        private void addKeywordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (AddKeywords f = new AddKeywords())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    if (f.word.ToString().Length >= 64)
                    {
                        MessageBox.Show("Keyword is too long.");
                        return;
                    }
                    if (!Keywords.Contains(f.word.ToLower().Trim()))
                    {
                        Keywords.Add(f.word.ToLower().Trim());
                    }
                    else
                    {
                        MessageBox.Show("The word already exists");
                    }
                }
            }
        }

        private void deleteKeywordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ViewKeywords f = new ViewKeywords(Keywords))
            {
                f.ShowDialog();
            }
        }

        private void CoreWebView2_NavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
        {
            string url = e.Uri.ToLower();
            foreach (string keyword in Keywords)
            {
                if (url.Contains(keyword.ToLower()))
                {
                    MessageBox.Show($"Keyword:'{keyword}' detected >:(.");
                    e.Cancel = true;
                    return;
                }
            }
        }
    }
}
