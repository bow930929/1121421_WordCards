namespace WordCards
{
    partial class frmWordCards
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components    = new System.ComponentModel.Container();
            this.lstWordList   = new System.Windows.Forms.ListBox();
            this.palMain       = new System.Windows.Forms.Panel();
            this.txtWord       = new System.Windows.Forms.TextBox();
            this.txtPhonogram  = new System.Windows.Forms.TextBox();
            this.txtExplain    = new System.Windows.Forms.TextBox();
            this.picLogo       = new System.Windows.Forms.PictureBox();
            this.btnAutoPlay   = new System.Windows.Forms.Button();
            this.lblHelp       = new System.Windows.Forms.Label();
            this.sssWord       = new System.Windows.Forms.StatusStrip();
            this.tsslMessage   = new System.Windows.Forms.ToolStripStatusLabel();
            this.timPlayer     = new System.Windows.Forms.Timer(this.components);

            this.palMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.sssWord.SuspendLayout();
            this.SuspendLayout();

            // lstWordList
            this.lstWordList.Dock         = System.Windows.Forms.DockStyle.Left;
            this.lstWordList.Font         = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lstWordList.ForeColor    = System.Drawing.Color.Green;
            this.lstWordList.Width        = 120;
            this.lstWordList.Click       += new System.EventHandler(this.lstWordList_Click);
            this.lstWordList.DoubleClick += new System.EventHandler(this.lstWordList_DoubleClick);

            // palMain
            this.palMain.BackColor = System.Drawing.Color.FromArgb(255, 254, 242);
            this.palMain.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.palMain.Controls.Add(this.txtExplain);
            this.palMain.Controls.Add(this.txtPhonogram);
            this.palMain.Controls.Add(this.txtWord);
            this.palMain.Controls.Add(this.picLogo);
            this.palMain.Controls.Add(this.btnAutoPlay);
            this.palMain.Controls.Add(this.lblHelp);

            // txtWord
            this.txtWord.Anchor      = System.Windows.Forms.AnchorStyles.Top |
                                       System.Windows.Forms.AnchorStyles.Left |
                                       System.Windows.Forms.AnchorStyles.Right;
            this.txtWord.BackColor   = System.Drawing.Color.FromArgb(255, 254, 242);
            this.txtWord.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtWord.ForeColor   = System.Drawing.SystemColors.HotTrack;
            this.txtWord.Font        = new System.Drawing.Font("Microsoft Sans Serif", 32F, System.Drawing.FontStyle.Bold);
            this.txtWord.Location    = new System.Drawing.Point(10, 10);
            this.txtWord.Size        = new System.Drawing.Size(480, 60);
            this.txtWord.ReadOnly    = true;
            this.txtWord.TabStop     = false;

            // txtPhonogram
            this.txtPhonogram.Anchor      = System.Windows.Forms.AnchorStyles.Top |
                                            System.Windows.Forms.AnchorStyles.Left |
                                            System.Windows.Forms.AnchorStyles.Right;
            this.txtPhonogram.BackColor   = System.Drawing.Color.FromArgb(255, 254, 242);
            this.txtPhonogram.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPhonogram.ForeColor   = System.Drawing.Color.FromArgb(64, 64, 64);
            this.txtPhonogram.Font        = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.txtPhonogram.Location    = new System.Drawing.Point(10, 75);
            this.txtPhonogram.Size        = new System.Drawing.Size(480, 28);
            this.txtPhonogram.ReadOnly    = true;
            this.txtPhonogram.TabStop     = false;

            // txtExplain
            this.txtExplain.Anchor      = System.Windows.Forms.AnchorStyles.Top |
                                          System.Windows.Forms.AnchorStyles.Bottom |
                                          System.Windows.Forms.AnchorStyles.Left |
                                          System.Windows.Forms.AnchorStyles.Right;
            this.txtExplain.BackColor   = System.Drawing.Color.FromArgb(255, 254, 242);
            this.txtExplain.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtExplain.ForeColor   = System.Drawing.Color.FromArgb(64, 64, 64);
            this.txtExplain.Font        = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.txtExplain.Location    = new System.Drawing.Point(10, 110);
            this.txtExplain.Size        = new System.Drawing.Size(480, 200);
            this.txtExplain.Multiline   = true;
            this.txtExplain.ReadOnly    = true;
            this.txtExplain.ScrollBars  = System.Windows.Forms.ScrollBars.Vertical;
            this.txtExplain.TabStop     = false;

            // picLogo
            this.picLogo.Anchor   = System.Windows.Forms.AnchorStyles.Top |
                                    System.Windows.Forms.AnchorStyles.Right;
            this.picLogo.Size     = new System.Drawing.Size(86, 104);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.Location = new System.Drawing.Point(500, 10);

            // btnAutoPlay
            this.btnAutoPlay.Anchor   = System.Windows.Forms.AnchorStyles.Top |
                                        System.Windows.Forms.AnchorStyles.Right;
            this.btnAutoPlay.Text     = "Play";
            this.btnAutoPlay.Location = new System.Drawing.Point(510, 120);
            this.btnAutoPlay.Size     = new System.Drawing.Size(70, 28);
            this.btnAutoPlay.Click   += new System.EventHandler(this.btnAutoPlay_Click);

            // lblHelp
            this.lblHelp.Anchor    = System.Windows.Forms.AnchorStyles.Bottom |
                                     System.Windows.Forms.AnchorStyles.Right;
            this.lblHelp.ForeColor = System.Drawing.Color.Red;
            this.lblHelp.Text      = "Enter 下一個\r\nSpace 重覆";
            this.lblHelp.Location  = new System.Drawing.Point(490, 290);
            this.lblHelp.Size      = new System.Drawing.Size(110, 40);
            this.lblHelp.AutoSize  = false;

            // sssWord (StatusStrip)
            this.sssWord.Items.Add(this.tsslMessage);
            this.sssWord.BackColor = System.Drawing.Color.FromArgb(206, 221, 239);

            // tsslMessage
            this.tsslMessage.Text = "請開啟單字檔";

            // timPlayer
            this.timPlayer.Interval = 2000;
            this.timPlayer.Tick    += new System.EventHandler(this.timPlayer_Tick);

            // frmWordCards
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(740, 460);
            this.Controls.Add(this.palMain);
            this.Controls.Add(this.lstWordList);
            this.Controls.Add(this.sssWord);
            this.KeyPreview  = true;
            this.Text        = "單字卡";
            this.KeyPress   += new System.Windows.Forms.KeyPressEventHandler(this.frmWordCards_KeyPress);
            this.Load       += new System.EventHandler(this.frmWordCards_Load);

            this.palMain.ResumeLayout(false);
            this.palMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.sssWord.ResumeLayout(false);
            this.sssWord.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ListBox             lstWordList;
        private System.Windows.Forms.Panel               palMain;
        private System.Windows.Forms.TextBox             txtWord;
        private System.Windows.Forms.TextBox             txtPhonogram;
        private System.Windows.Forms.TextBox             txtExplain;
        private System.Windows.Forms.PictureBox          picLogo;
        private System.Windows.Forms.Button              btnAutoPlay;
        private System.Windows.Forms.Label               lblHelp;
        private System.Windows.Forms.StatusStrip         sssWord;
        private System.Windows.Forms.ToolStripStatusLabel tsslMessage;
        private System.Windows.Forms.Timer               timPlayer;
    }
}
