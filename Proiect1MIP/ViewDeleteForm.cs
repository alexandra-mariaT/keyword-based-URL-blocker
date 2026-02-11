using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Proiect1MIP
{
    public partial class ViewDeleteForm : Form
    {
        private List<string> keywordsList;

        public ViewDeleteForm(List<string> keywords)
        {
            InitializeComponent();
            keywordsList = keywords;
            addItems();
        }

        private void addItems()
        {
            comboBoxKeywords.Items.Clear();
            foreach (string k in keywordsList)
                comboBoxKeywords.Items.Add(k);

            if (comboBoxKeywords.Items.Count > 0)
                comboBoxKeywords.SelectedIndex = 0;
        }

        private void btnDeleteKeyword_Click(object sender, EventArgs e)
        {
            if (comboBoxKeywords.SelectedItem == null)
            {
                MessageBox.Show("Please select a keyword to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string k = comboBoxKeywords.SelectedItem.ToString();

            var result = MessageBox.Show($"Are you sure you want to delete '{k}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SQLiteHandler.DeleteKeyword(k);
                keywordsList.Remove(k);
                MessageBox.Show($"'{k}' was successfully deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                comboBoxKeywords.Items.Remove(k);
            }
        }
    }
}