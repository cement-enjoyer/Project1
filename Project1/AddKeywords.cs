using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Project1
{
    public partial class AddKeywords : Form
    {

        public string word { get; private set; }
        public AddKeywords()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          if(string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Enter a keyword.");
                return;
            }
            word = textBox1.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
