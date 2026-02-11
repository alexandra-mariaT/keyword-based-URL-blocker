namespace Proiect1MIP
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.webBrowser = new System.Windows.Forms.WebBrowser();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tStxtBox = new System.Windows.Forms.ToolStripTextBox();
            this.tSbtnGo = new System.Windows.Forms.ToolStripButton();
            this.tSbtnBack = new System.Windows.Forms.ToolStripButton();
            this.tSbtnForward = new System.Windows.Forms.ToolStripButton();
            this.tSbtnHome = new System.Windows.Forms.ToolStripButton();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.keywordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewDeleteKeywordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addKeywordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // webBrowser
            // 
            this.webBrowser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBrowser.Location = new System.Drawing.Point(0, 0);
            this.webBrowser.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser.Name = "webBrowser";
            this.webBrowser.Size = new System.Drawing.Size(710, 517);
            this.webBrowser.TabIndex = 0;
            this.webBrowser.Navigating += new System.Windows.Forms.WebBrowserNavigatingEventHandler(this.webBrowser_Navigating);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tSbtnHome,
            this.tSbtnBack,
            this.tSbtnForward,
            this.tStxtBox,
            this.tSbtnGo});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(710, 25);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tStxtBox
            // 
            this.tStxtBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tStxtBox.Name = "tStxtBox";
            this.tStxtBox.Size = new System.Drawing.Size(400, 25);
            // 
            // tSbtnGo
            // 
            this.tSbtnGo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tSbtnGo.Image = ((System.Drawing.Image)(resources.GetObject("tSbtnGo.Image")));
            this.tSbtnGo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSbtnGo.Name = "tSbtnGo";
            this.tSbtnGo.Size = new System.Drawing.Size(23, 22);
            this.tSbtnGo.Text = "toolStripButton1";
            this.tSbtnGo.Click += new System.EventHandler(this.tSbtnGo_Click);
            // 
            // tSbtnBack
            // 
            this.tSbtnBack.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tSbtnBack.Image = ((System.Drawing.Image)(resources.GetObject("tSbtnBack.Image")));
            this.tSbtnBack.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSbtnBack.Name = "tSbtnBack";
            this.tSbtnBack.Size = new System.Drawing.Size(23, 22);
            this.tSbtnBack.Text = "toolStripButton2";
            this.tSbtnBack.Click += new System.EventHandler(this.tSbtnBack_Click);
            // 
            // tSbtnForward
            // 
            this.tSbtnForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tSbtnForward.Image = ((System.Drawing.Image)(resources.GetObject("tSbtnForward.Image")));
            this.tSbtnForward.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSbtnForward.Name = "tSbtnForward";
            this.tSbtnForward.Size = new System.Drawing.Size(23, 22);
            this.tSbtnForward.Text = "toolStripButton3";
            this.tSbtnForward.Click += new System.EventHandler(this.tSbtnForward_Click);
            // 
            // tSbtnHome
            // 
            this.tSbtnHome.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tSbtnHome.Image = ((System.Drawing.Image)(resources.GetObject("tSbtnHome.Image")));
            this.tSbtnHome.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSbtnHome.Name = "tSbtnHome";
            this.tSbtnHome.Size = new System.Drawing.Size(23, 22);
            this.tSbtnHome.Text = "toolStripButton4";
            this.tSbtnHome.Click += new System.EventHandler(this.tSbtnHome_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.keywordsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(710, 24);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // keywordsToolStripMenuItem
            // 
            this.keywordsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewDeleteKeywordToolStripMenuItem,
            this.addKeywordToolStripMenuItem});
            this.keywordsToolStripMenuItem.Name = "keywordsToolStripMenuItem";
            this.keywordsToolStripMenuItem.Size = new System.Drawing.Size(70, 20);
            this.keywordsToolStripMenuItem.Text = "Keywords";
            // 
            // viewDeleteKeywordToolStripMenuItem
            // 
            this.viewDeleteKeywordToolStripMenuItem.Name = "viewDeleteKeywordToolStripMenuItem";
            this.viewDeleteKeywordToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.viewDeleteKeywordToolStripMenuItem.Text = "View/Delete Keyword";
            this.viewDeleteKeywordToolStripMenuItem.Click += new System.EventHandler(this.viewDeleteKeywordToolStripMenuItem_Click);
            // 
            // addKeywordToolStripMenuItem
            // 
            this.addKeywordToolStripMenuItem.Name = "addKeywordToolStripMenuItem";
            this.addKeywordToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.addKeywordToolStripMenuItem.Text = "Add Keyword";
            this.addKeywordToolStripMenuItem.Click += new System.EventHandler(this.addKeywordToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(710, 517);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.webBrowser);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainForm";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.WebBrowser webBrowser;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripTextBox tStxtBox;
        private System.Windows.Forms.ToolStripButton tSbtnGo;
        private System.Windows.Forms.ToolStripButton tSbtnBack;
        private System.Windows.Forms.ToolStripButton tSbtnForward;
        private System.Windows.Forms.ToolStripButton tSbtnHome;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem keywordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewDeleteKeywordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addKeywordToolStripMenuItem;
    }
}

