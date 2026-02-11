using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proiect1MIP
{
    public partial class MainForm : Form
    {
        private List<string> keywords = new List<string>();

        public MainForm()
        {
            InitializeComponent();

            webBrowser.ScriptErrorsSuppressed = true;

            SQLiteHandler.ConnectToDb("database.db");
            SQLiteHandler.SeedDatabase();
            
            _ = GetAllKeywordsAsync();
        }

        public async Task GetAllKeywordsAsync()
        {
            keywords = await SQLiteHandler.GetAllKeywords();
        }

        private void tSbtnGo_Click(object sender, EventArgs e)
        {
            string link = tStxtBox.Text.Trim();

            if (string.IsNullOrEmpty(link))
            {
                MessageBox.Show("Error: Text box is empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (!link.StartsWith("https://") && !link.StartsWith("http://"))
                {
                    link = "https://" + link;
                    tStxtBox.Text = link;
                }

                if (Uri.TryCreate(link, UriKind.Absolute, out Uri result))
                {
                    webBrowser.Navigate(result);
                }
                else
                {
                    MessageBox.Show("Error: Invalid URL!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void webBrowser_Navigating(object sender, WebBrowserNavigatingEventArgs e)
        {
            string currentUrl = e.Url.ToString().ToLower();

            foreach (string k in keywords)
            {
                if (!string.IsNullOrEmpty(k) && currentUrl.Contains(k.ToLower()))
                {
                    e.Cancel = true;
                    MessageBox.Show($"Access denied! URL contains restricted keyword: {k}",
                                    "Security Filter", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return; 
                }
            }
        }

        private void tSbtnBack_Click(object sender, EventArgs e) => webBrowser.GoBack();
        private void tSbtnForward_Click(object sender, EventArgs e) => webBrowser.GoForward();
        private void tSbtnHome_Click(object sender, EventArgs e) => webBrowser.GoHome();

        private void viewDeleteKeywordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ViewDeleteForm form = new ViewDeleteForm(keywords))
            {
                form.ShowDialog();
                _ = GetAllKeywordsAsync();
            }
        }

        private void addKeywordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (AddForm form = new AddForm(keywords))
            {
                form.ShowDialog();
                _ = GetAllKeywordsAsync();
            }
        }
    }
}