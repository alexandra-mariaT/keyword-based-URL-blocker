namespace Proiect1MIP
{
    partial class ViewDeleteForm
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
            this.comboBoxKeywords = new System.Windows.Forms.ComboBox();
            this.btnDeleteKeyword = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // comboBoxKeywords
            // 
            this.comboBoxKeywords.FormattingEnabled = true;
            this.comboBoxKeywords.Location = new System.Drawing.Point(22, 27);
            this.comboBoxKeywords.Name = "comboBoxKeywords";
            this.comboBoxKeywords.Size = new System.Drawing.Size(108, 21);
            this.comboBoxKeywords.TabIndex = 0;
            // 
            // btnDeleteKeyword
            // 
            this.btnDeleteKeyword.Location = new System.Drawing.Point(148, 25);
            this.btnDeleteKeyword.Name = "btnDeleteKeyword";
            this.btnDeleteKeyword.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteKeyword.TabIndex = 1;
            this.btnDeleteKeyword.Text = "Delete";
            this.btnDeleteKeyword.UseVisualStyleBackColor = true;
            this.btnDeleteKeyword.Click += new System.EventHandler(this.btnDeleteKeyword_Click);
            // 
            // ViewDeleteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(249, 116);
            this.Controls.Add(this.btnDeleteKeyword);
            this.Controls.Add(this.comboBoxKeywords);
            this.Name = "ViewDeleteForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View/Delete Keywords";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxKeywords;
        private System.Windows.Forms.Button btnDeleteKeyword;
    }
}