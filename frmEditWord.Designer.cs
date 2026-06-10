namespace WordCards
{
    partial class frmEditWord
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpWord       = new System.Windows.Forms.GroupBox();
            this.txtWord       = new System.Windows.Forms.TextBox();
            this.grpPhonogram  = new System.Windows.Forms.GroupBox();
            this.txtPhonogram  = new System.Windows.Forms.TextBox();
            this.grpSoundPath  = new System.Windows.Forms.GroupBox();
            this.txtSoundPath  = new System.Windows.Forms.TextBox();
            this.grpExplain    = new System.Windows.Forms.GroupBox();
            this.txtExplain    = new System.Windows.Forms.TextBox();
            this.btnSave       = new System.Windows.Forms.Button();

            this.grpWord.SuspendLayout();
            this.grpPhonogram.SuspendLayout();
            this.grpSoundPath.SuspendLayout();
            this.grpExplain.SuspendLayout();
            this.SuspendLayout();

            // grpWord
            this.grpWord.Controls.Add(this.txtWord);
            this.grpWord.Location = new System.Drawing.Point(12, 12);
            this.grpWord.Size     = new System.Drawing.Size(360, 55);
            this.grpWord.Text     = "單字";
            // txtWord
            this.txtWord.Dock     = System.Windows.Forms.DockStyle.Fill;
            this.txtWord.Font     = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtWord.Location = new System.Drawing.Point(3, 18);
            this.txtWord.Size     = new System.Drawing.Size(354, 26);

            // grpPhonogram
            this.grpPhonogram.Controls.Add(this.txtPhonogram);
            this.grpPhonogram.Location = new System.Drawing.Point(12, 75);
            this.grpPhonogram.Size     = new System.Drawing.Size(360, 55);
            this.grpPhonogram.Text     = "音標";
            // txtPhonogram
            this.txtPhonogram.Dock     = System.Windows.Forms.DockStyle.Fill;
            this.txtPhonogram.Font     = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtPhonogram.Location = new System.Drawing.Point(3, 18);
            this.txtPhonogram.Size     = new System.Drawing.Size(354, 26);

            // grpSoundPath
            this.grpSoundPath.Controls.Add(this.txtSoundPath);
            this.grpSoundPath.Location = new System.Drawing.Point(12, 138);
            this.grpSoundPath.Size     = new System.Drawing.Size(360, 55);
            this.grpSoundPath.Text     = "音檔路徑";
            // txtSoundPath
            this.txtSoundPath.Dock     = System.Windows.Forms.DockStyle.Fill;
            this.txtSoundPath.Font     = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtSoundPath.Location = new System.Drawing.Point(3, 18);
            this.txtSoundPath.Size     = new System.Drawing.Size(354, 23);

            // grpExplain
            this.grpExplain.Controls.Add(this.txtExplain);
            this.grpExplain.Location = new System.Drawing.Point(12, 201);
            this.grpExplain.Size     = new System.Drawing.Size(360, 160);
            this.grpExplain.Text     = "解譯";
            // txtExplain
            this.txtExplain.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.txtExplain.Multiline = true;
            this.txtExplain.ScrollBars= System.Windows.Forms.ScrollBars.Vertical;
            this.txtExplain.Font      = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtExplain.Location  = new System.Drawing.Point(3, 18);
            this.txtExplain.Size      = new System.Drawing.Size(354, 139);

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(297, 375);
            this.btnSave.Size     = new System.Drawing.Size(75, 30);
            this.btnSave.Text     = "儲存";
            this.btnSave.Click   += new System.EventHandler(this.btnSave_Click);

            // frmEditWord
            this.ClientSize = new System.Drawing.Size(384, 420);
            this.Controls.Add(this.grpWord);
            this.Controls.Add(this.grpPhonogram);
            this.Controls.Add(this.grpSoundPath);
            this.Controls.Add(this.grpExplain);
            this.Controls.Add(this.btnSave);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "編輯單字";

            this.grpWord.ResumeLayout(false);
            this.grpPhonogram.ResumeLayout(false);
            this.grpSoundPath.ResumeLayout(false);
            this.grpExplain.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox  grpWord;
        private System.Windows.Forms.TextBox   txtWord;
        private System.Windows.Forms.GroupBox  grpPhonogram;
        private System.Windows.Forms.TextBox   txtPhonogram;
        private System.Windows.Forms.GroupBox  grpSoundPath;
        private System.Windows.Forms.TextBox   txtSoundPath;
        private System.Windows.Forms.GroupBox  grpExplain;
        private System.Windows.Forms.TextBox   txtExplain;
        private System.Windows.Forms.Button    btnSave;
    }
}
