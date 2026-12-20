namespace Project1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            Toolstrip = new ToolStrip();
            BackButton = new ToolStripButton();
            ForwardButton = new ToolStripButton();
            HomeButton = new ToolStripButton();
            GoButton = new ToolStripButton();
            adressBar = new ToolStripTextBox();
            ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
            Toolstrip.SuspendLayout();
            SuspendLayout();
            // 
            // webView
            // 
            webView.AllowExternalDrop = true;
            webView.CreationProperties = null;
            webView.DefaultBackgroundColor = Color.White;
            webView.Location = new Point(0, 28);
            webView.Name = "webView";
            webView.Size = new Size(976, 529);
            webView.TabIndex = 0;
            webView.ZoomFactor = 1D;
            // 
            // Toolstrip
            // 
            Toolstrip.Items.AddRange(new ToolStripItem[] { BackButton, ForwardButton, HomeButton, GoButton, adressBar });
            Toolstrip.Location = new Point(0, 0);
            Toolstrip.Name = "Toolstrip";
            Toolstrip.Size = new Size(976, 25);
            Toolstrip.TabIndex = 1;
            Toolstrip.Text = "toolStrip2";
            Toolstrip.ItemClicked += Toolstrip_ItemClicked;
            // 
            // BackButton
            // 
            BackButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            BackButton.Image = (Image)resources.GetObject("BackButton.Image");
            BackButton.ImageTransparentColor = Color.Magenta;
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(23, 22);
            BackButton.Text = "toolStripButton1";
            BackButton.Click += BackButton_Click;
            // 
            // ForwardButton
            // 
            ForwardButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ForwardButton.Image = (Image)resources.GetObject("ForwardButton.Image");
            ForwardButton.ImageTransparentColor = Color.Magenta;
            ForwardButton.Name = "ForwardButton";
            ForwardButton.Size = new Size(23, 22);
            ForwardButton.Text = "toolStripButton2";
            // 
            // HomeButton
            // 
            HomeButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            HomeButton.Image = (Image)resources.GetObject("HomeButton.Image");
            HomeButton.ImageTransparentColor = Color.Magenta;
            HomeButton.Name = "HomeButton";
            HomeButton.Size = new Size(23, 22);
            HomeButton.Text = "toolStripButton3";
            // 
            // GoButton
            // 
            GoButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            GoButton.Image = (Image)resources.GetObject("GoButton.Image");
            GoButton.ImageTransparentColor = Color.Magenta;
            GoButton.Name = "GoButton";
            GoButton.Size = new Size(23, 22);
            GoButton.Text = "toolStripButton4";
            GoButton.Click += GoButton_Click;
            // 
            // adressBar
            // 
            adressBar.Name = "adressBar";
            adressBar.Size = new Size(300, 25);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(976, 556);
            Controls.Add(Toolstrip);
            Controls.Add(webView);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)webView).EndInit();
            Toolstrip.ResumeLayout(false);
            Toolstrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private ToolStrip toolStrip1;
       
        private ToolStripButton toolbtnFORDWARD;
        private ToolStripButton toolbtnHOME;
        private ToolStripButton toolbtnGO;
        private ToolStrip Toolstrip;
        private ToolStripButton BackButton;
        private ToolStripButton ForwardButton;
        private ToolStripButton HomeButton;
        private ToolStripButton GoButton;
        private ToolStripTextBox adressBar;
    }
}
