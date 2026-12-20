namespace Project1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private async void MainForm_Load(object? sender, EventArgs e)
        {
            await webView.EnsureCoreWebView2Async();
            webView.CoreWebView2.Navigate(HomeUrl);
        }

        private void Toolstrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
