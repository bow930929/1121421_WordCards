using System;
using System.Windows.Forms;

namespace WordCards
{
    public partial class frmEditWord : Form
    {
        public WordItem Word { get; set; } = null;

        /// <summary>
        /// 建構子，傳入要編輯的 WordItem
        /// </summary>
        public frmEditWord(WordItem word)
        {
            InitializeComponent();
            this.Word = word;
            txtWord.Text = word.Word;
            txtPhonogram.Text = word.Phonogram;
            txtSoundPath.Text = word.SoundPath;
            txtExplain.Text = word.Explain;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 儲存單字資料回 WordItem 物件
            Word.Word      = txtWord.Text;
            Word.Phonogram = txtPhonogram.Text;
            Word.SoundPath = txtSoundPath.Text;
            Word.Explain   = txtExplain.Text;

            this.DialogResult = DialogResult.Yes;
            this.Close();
        }
    }
}
