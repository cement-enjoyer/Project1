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
            toolStripSeparator6 = new ToolStripSeparator();
            BackButton = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            ForwardButton = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            HomeButton = new ToolStripButton();
            toolStripSeparator4 = new ToolStripSeparator();
            GoButton = new ToolStripButton();
            toolStripSeparator5 = new ToolStripSeparator();
            adressBar = new ToolStripTextBox();
            KeyWords = new ToolStripDropDownButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripDropDownButton1 = new ToolStripDropDownButton();
            viewKeywordsToolStripMenuItem = new ToolStripMenuItem();
            addKeywordsToolStripMenuItem = new ToolStripMenuItem();
            deleteKeywordsToolStripMenuItem = new ToolStripMenuItem();
            Delbutton = new ToolStripMenuItem();
            AddwordButton = new ToolStripMenuItem();
            ViewwordButton = new ToolStripMenuItem();
            efweToolStripMenuItem = new ToolStripMenuItem();
            DelKeyword = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
            Toolstrip.SuspendLayout();
            SuspendLayout();
            // 
            // webView
            // 
            webView.AllowExternalDrop = true;
            webView.CreationProperties = null;
            webView.DefaultBackgroundColor = Color.White;
            webView.Dock = DockStyle.Fill;
            webView.Location = new Point(0, 0);
            webView.Name = "webView";
            webView.Size = new Size(976, 556);
            webView.TabIndex = 0;
            webView.ZoomFactor = 1D;
            // 
            // Toolstrip
            // 
            Toolstrip.Items.AddRange(new ToolStripItem[] { toolStripSeparator6, BackButton, toolStripSeparator2, ForwardButton, toolStripSeparator3, HomeButton, toolStripSeparator4, GoButton, toolStripSeparator5, adressBar, KeyWords, toolStripSeparator1, toolStripDropDownButton1 });
            Toolstrip.Location = new Point(0, 0);
            Toolstrip.Name = "Toolstrip";
            Toolstrip.Size = new Size(976, 25);
            Toolstrip.TabIndex = 1;
            Toolstrip.Text = "toolStrip2";
            Toolstrip.ItemClicked += Toolstrip_ItemClicked;
            // 
            // toolStripSeparator6
            // 
            toolStripSeparator6.Name = "toolStripSeparator6";
            toolStripSeparator6.Size = new Size(6, 25);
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
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 25);
            // 
            // ForwardButton
            // 
            ForwardButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ForwardButton.Image = (Image)resources.GetObject("ForwardButton.Image");
            ForwardButton.ImageTransparentColor = Color.Magenta;
            ForwardButton.Name = "ForwardButton";
            ForwardButton.Size = new Size(23, 22);
            ForwardButton.Text = "toolStripButton2";
            ForwardButton.Click += ForwardButton_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 25);
            // 
            // HomeButton
            // 
            HomeButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            HomeButton.Image = (Image)resources.GetObject("HomeButton.Image");
            HomeButton.ImageTransparentColor = Color.Magenta;
            HomeButton.Name = "HomeButton";
            HomeButton.Size = new Size(23, 22);
            HomeButton.Text = "toolStripButton3";
            HomeButton.Click += HomeButton_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(6, 25);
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
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(6, 25);
            // 
            // adressBar
            // 
            adressBar.Name = "adressBar";
            adressBar.Size = new Size(300, 25);
            adressBar.KeyDown += adressBar_KeyDown;
            // 
            // KeyWords
            // 
            KeyWords.Name = "KeyWords";
            KeyWords.Size = new Size(13, 22);
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 25);
            // 
            // toolStripDropDownButton1
            // 
            toolStripDropDownButton1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton1.DropDownItems.AddRange(new ToolStripItem[] { viewKeywordsToolStripMenuItem, addKeywordsToolStripMenuItem, deleteKeywordsToolStripMenuItem });
            toolStripDropDownButton1.Image = (Image)resources.GetObject("toolStripDropDownButton1.Image");
            toolStripDropDownButton1.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            toolStripDropDownButton1.Size = new Size(71, 22);
            toolStripDropDownButton1.Text = "Keywords";
            // 
            // viewKeywordsToolStripMenuItem
            // 
            viewKeywordsToolStripMenuItem.Name = "viewKeywordsToolStripMenuItem";
            viewKeywordsToolStripMenuItem.Size = new Size(180, 22);
            viewKeywordsToolStripMenuItem.Text = "View Keywords";
            viewKeywordsToolStripMenuItem.Click += viewKeywordsToolStripMenuItem_Click;
            // 
            // addKeywordsToolStripMenuItem
            // 
            addKeywordsToolStripMenuItem.Name = "addKeywordsToolStripMenuItem";
            addKeywordsToolStripMenuItem.Size = new Size(180, 22);
            addKeywordsToolStripMenuItem.Text = "Add Keywords";
            addKeywordsToolStripMenuItem.Click += addKeywordsToolStripMenuItem_Click;
            // 
            // deleteKeywordsToolStripMenuItem
            // 
            deleteKeywordsToolStripMenuItem.Name = "deleteKeywordsToolStripMenuItem";
            deleteKeywordsToolStripMenuItem.Size = new Size(180, 22);
            deleteKeywordsToolStripMenuItem.Text = "Delete Keywords";
            deleteKeywordsToolStripMenuItem.Click += deleteKeywordsToolStripMenuItem_Click;
            // 
            // Delbutton
            // 
            Delbutton.Name = "Delbutton";
            Delbutton.Size = new Size(180, 22);
            Delbutton.Text = "Delete keywords";
            // 
            // AddwordButton
            // 
            AddwordButton.Name = "AddwordButton";
            AddwordButton.Size = new Size(32, 19);
            // 
            // ViewwordButton
            // 
            ViewwordButton.Name = "ViewwordButton";
            ViewwordButton.Size = new Size(32, 19);
            // 
            // efweToolStripMenuItem
            // 
            efweToolStripMenuItem.Name = "efweToolStripMenuItem";
            efweToolStripMenuItem.Size = new Size(32, 19);
            // 
            // DelKeyword
            // 
            DelKeyword.Name = "DelKeyword";
            DelKeyword.Size = new Size(32, 19);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(976, 556);
            Controls.Add(Toolstrip);
            Controls.Add(webView);
            Name = "Form1";
            Text = "SuperCoolBrowser!!!";
            ((System.ComponentModel.ISupportInitialize)webView).EndInit();
            Toolstrip.ResumeLayout(false);
            Toolstrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private ToolStrip toolStrip1;
       
        private ToolStrip Toolstrip;
        private ToolStripButton BackButton;
        private ToolStripButton ForwardButton;
        private ToolStripButton HomeButton;
        private ToolStripButton GoButton;
        private ToolStripTextBox adressBar;
        private ToolStripMenuItem efweToolStripMenuItem;
        private ToolStripDropDownButton KeyWords;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem AddwordButton;
        private ToolStripMenuItem ViewwordButton;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripSeparator toolStripSeparator6;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripMenuItem viewKyewordToolStripMenuItem;
        private ToolStripMenuItem addKeywordToolStripMenuItem;
        private ToolStripMenuItem DelKeyword;
        private ToolStripDropDownButton toolStripDropDownButton1;
        private ToolStripMenuItem ebregToolStripMenuItem;
        private ToolStripMenuItem rwfToolStripMenuItem;
        private ToolStripMenuItem Delbutton;
        private ToolStripMenuItem viewKeywordsToolStripMenuItem;
        private ToolStripMenuItem addKeywordsToolStripMenuItem;
        private ToolStripMenuItem deleteKeywordsToolStripMenuItem;
    }
}
