using Microsoft.Web.WebView2.Core;
namespace Project1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            MainForm_Load();
        }
        private async void MainForm_Load()
        {
            await webView.EnsureCoreWebView2Async();
            webView.CoreWebView2.Navigate("https://duckduckgo.com/");
        }

        private void Toolstrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void BackButton_Click(object sender, EventArgs e)
        {

        }

        private void GoButton_Click(object sender, EventArgs e)
        {
            string url = adressBar.Text.Trim();
            if (string.IsNullOrEmpty(url))

            {
                MessageBox.Show("The URL cannot be empty. >:(");
                return;
            }
            if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && !url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
            }

            adressBar.Text = url;
            webView.CoreWebView2.Navigate(url);
        }

  
    }
}
