using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using WMPLib;

namespace WordCards
{
    public partial class frmWordCards : Form
    {
        /// <summary>
        /// 單字清單
        /// </summary>
        WordCollection _WordList = new WordCollection();

        /// <summary>
        /// Windows Media Player 播放器
        /// </summary>
        WindowsMediaPlayer wmp = new WindowsMediaPlayer();

        string strWordFile = "WordCards.txt";

        /// <summary>
        /// 是否自動播放
        /// </summary>
        bool isPlay = false;

        public frmWordCards()
        {
            InitializeComponent();
        }

        // ────────────────────────────────────────────────
        // 表單載入
        // ────────────────────────────────────────────────
        private void frmWordCards_Load(object sender, EventArgs e)
        {
            if (File.Exists(strWordFile))
            {
                string[] lines = File.ReadAllLines(strWordFile, Encoding.UTF8);
                _WordList.LoadFromStringArray(lines);
            }
            else
            {
                MessageBox.Show($"找不到單字檔\n{strWordFile}", "錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            if (_WordList.Count > 0)
            {
                UpdateWordList();
                lstWordList.SelectedIndex = 0;
                ShowWord(_WordList[0]);
                tsslMessage.Text = $"單字數量：{_WordList.Count}";
            }
        }

        // ────────────────────────────────────────────────
        // 輔助函式
        // ────────────────────────────────────────────────

        /// <summary>顯示單字內容</summary>
        private void ShowWord(WordItem word)
        {
            txtWord.Text      = word.Word;
            txtPhonogram.Text = word.Phonogram;
            txtExplain.Text   = word.Explain;
        }

        /// <summary>更新左側單字清單</summary>
        private void UpdateWordList()
        {
            lstWordList.BeginUpdate();
            lstWordList.Items.Clear();
            foreach (WordItem item in _WordList)
                lstWordList.Items.Add(item);
            lstWordList.EndUpdate();
        }

        /// <summary>播放音效檔</summary>
        public void PlayWord(WordItem word)
        {
            if (File.Exists(word.SoundPath))
            {
                wmp.URL = word.SoundPath;
                wmp.settings.autoStart = false;
                wmp.settings.mute      = false;
                wmp.controls.play();
            }
            else
            {
                tsslMessage.Text = $"找無 {word.SoundPath} 音效檔";
            }
        }

        /// <summary>顯示並播放目前選取的單字</summary>
        private void PlaySelectedWord()
        {
            if (lstWordList.SelectedItem != null)
            {
                int idx = lstWordList.SelectedIndex;
                ShowWord(_WordList[idx]);
                PlayWord(_WordList[idx]);
            }
        }

        /// <summary>將單字清單移到下一個</summary>
        private void NextWordList()
        {
            lstWordList.Focus();

            if (lstWordList.SelectedIndex + 1 >= lstWordList.Items.Count)
                lstWordList.SelectedIndex = 0;
            else
                lstWordList.SelectedIndex++;

            int lstRows = lstWordList.Height / lstWordList.GetItemHeight(0);
            if (lstWordList.SelectedIndex >= lstRows / 2)
                lstWordList.TopIndex = lstWordList.SelectedIndex - lstRows / 2;
        }

        // ────────────────────────────────────────────────
        // 事件處理
        // ────────────────────────────────────────────────

        private void lstWordList_Click(object sender, EventArgs e)
        {
            if (isPlay) btnAutoPlay.PerformClick();

            if (lstWordList.SelectedItem != null &&
                lstWordList.SelectedItem.ToString().Length != 0)
                PlaySelectedWord();
        }

        private void lstWordList_DoubleClick(object sender, EventArgs e)
        {
            lstWordList.Focus();
            int idx = lstWordList.SelectedIndex;
            if (idx < 0) return;

            frmEditWord edit = new frmEditWord(_WordList[idx]);
            DialogResult result = edit.ShowDialog(this);

            if (result == DialogResult.Yes)
            {
                PlaySelectedWord();
                _WordList.SaveToFile(strWordFile);
            }
        }

        private void btnAutoPlay_Click(object sender, EventArgs e)
        {
            lstWordList.Focus();
            if (!isPlay)
            {
                btnAutoPlay.Text = "Stop";
                isPlay = true;
                PlaySelectedWord();
                timPlayer.Start();
            }
            else
            {
                btnAutoPlay.Text = "Play";
                isPlay = false;
                timPlayer.Stop();
            }
        }

        private void timPlayer_Tick(object sender, EventArgs e)
        {
            NextWordList();
            PlaySelectedWord();
        }

        private void frmWordCards_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (isPlay) return;

            switch (e.KeyChar)
            {
                case (char)Keys.Return:
                    NextWordList();
                    PlaySelectedWord();
                    e.Handled = true;
                    break;
                case (char)Keys.Space:
                    if (lstWordList.SelectedIndex >= 0)
                        PlaySelectedWord();
                    e.Handled = true;
                    break;
            }
        }
    }
}
