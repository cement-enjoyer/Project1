namespace Project1
{
    partial class ViewKeywords
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBox1 = new ListBox();
            DeleteButton = new Button();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.Dock = DockStyle.Fill;
            listBox1.Font = new Font("Segoe UI", 15F);
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(0, 0);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(517, 530);
            listBox1.TabIndex = 0;
            // 
            // DeleteButton
            // 
            DeleteButton.Dock = DockStyle.Bottom;
            DeleteButton.Font = new Font("Segoe UI", 15F);
            DeleteButton.Location = new Point(0, 491);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(517, 39);
            DeleteButton.TabIndex = 1;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = true;
            //DeleteButton.Click += DeleteButton_Click;
            // 
            // ViewKeywords
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(517, 530);
            Controls.Add(DeleteButton);
            Controls.Add(listBox1);
            Name = "ViewKeywords";
            Text = "ViewKeywords";
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBox1;
        private Button DeleteButton;
    }
}