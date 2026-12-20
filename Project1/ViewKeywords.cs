using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace Project1
{
    public partial class ViewKeywords : Form
    {
        private List<string> Keywords;
        private List<string> cuvinteCheie;

        private readonly KeywordRepository repository =
            KeywordRepository.Instance;

        public ViewKeywords(List<string> list)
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

        private async Task DeleteButton_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Select a keyword to delete.");
                return;
            }
            string word = listBox1.SelectedItem.ToString();
            DialogResult result = MessageBox.Show("Are you sure you want to delete this keyword?", "Delete keyword.", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Keywords.Remove(word);
                //UpdateList();

                try
                {
                    bool results = await repository.DeleteAsync(word);
                    if (results)
                    {
                        Keywords.Remove(word);
                        UpdateList();
                        MessageBox.Show("Keyword deleted successfully :D");
                    }
                    else
                    {
                        MessageBox.Show("The keyword doesn't exist");
                    }
                }
                catch (SqliteException ex)
                {

                    MessageBox.Show("Failed to delete keyword:(");
                }
            }
        }
    }
}
