using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Project1
{
    public partial class ViewKeywords : Form
    {
        private List<string> Keywords;
        public ViewKeywords(List<string> list
            )
        {
            InitializeComponent();
            Keywords = list;
            UpdateList();
        }

        void UpdateList()
        {
            listBox1.Items.Clear();

            foreach (string word in Keywords)
            {
                listBox1.Items.Add(word);

            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Select a keyword to delete.");
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this keyword?", "Delete keyword.", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string word = listBox1.SelectedItem.ToString();
                Keywords.Remove(word);
                UpdateList();
            }
        }
    }
}
