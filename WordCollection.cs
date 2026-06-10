using System.Collections.ObjectModel;
using System.IO;
using System.Text;

namespace WordCards
{
    public class WordCollection : Collection<WordItem>
    {
        /// <summary>
        /// 從字串陣列載入資料
        /// </summary>
        /// <param name="lines">輸入的單字字串陣列</param>
        public void LoadFromStringArray(string[] lines)
        {
            this.Clear();
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                WordItem item = new WordItem(line);
                if (!string.IsNullOrEmpty(item.Word))
                    this.Add(item);
            }
        }

        /// <summary>
        /// 將 WordCollection 物件的資料儲存到檔案中
        /// </summary>
        /// <param name="filePath">目標檔案路徑</param>
        public void SaveToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                foreach (WordItem item in this)
                {
                    writer.WriteLine(item.ToLineString());
                }
            }
        }
    }
}
