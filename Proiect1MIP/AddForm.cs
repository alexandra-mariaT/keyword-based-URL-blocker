using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Proiect1MIP
{
    public partial class AddForm : Form
    {
        List<string> keywordsList;

        public AddForm(List<string> keywords)
        {
            InitializeComponent();
            keywordsList = keywords;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string k = txtBoxNewKeyword.Text.Trim();

            if (string.IsNullOrEmpty(k))
                MessageBox.Show("Error: Text box is empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else 
                if (k.Length > 20)
                    MessageBox.Show("Error: Text box is empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
            else 
                if (keywordsList.Exists(word => word.Equals(k, StringComparison.OrdinalIgnoreCase)))
                    MessageBox.Show("Error: The keyword is already in the list!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                SQLiteHandler.AddKeyword(k);
                keywordsList.Add(k);
                MessageBox.Show($"'{k}' was successfully added to the database and list.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtBoxNewKeyword.Clear();
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}