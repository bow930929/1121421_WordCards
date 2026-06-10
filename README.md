## 專案簡介

本程式為一個英文單字卡學習工具，能從 TSV 格式的單字檔讀取單字、音標、音效路徑與解釋，並以視覺化卡片方式呈現，支援自動播放與手動逐字瀏覽，也可直接在程式內編輯並儲存單字資料。

---

## 開發環境

| 項目 | 內容 |
|------|------|
| 語言 | C# (.NET Framework 4.8) |
| IDE | Visual Studio 2022 |
| UI 框架 | Windows Forms (WinForms) |
| 音效播放 | Windows Media Player (WMPLib COM) |

---

## 功能說明

- **單字瀏覽**：左側清單顯示所有單字，點擊即可查看音標、解釋並自動播放發音
- **自動播放**：點擊 `Play` 按鈕後，每隔 2 秒自動切換至下一個單字並播放發音
- **鍵盤操作**：
  - `Enter` — 跳至下一個單字
  - `Space` — 重複播放目前單字發音
- **編輯單字**：雙擊清單中的單字，可開啟編輯視窗修改單字、音標、音檔路徑與解釋，儲存後自動寫回 `WordCards.txt`

---

## 資料檔格式

`WordCards.txt` 為 Tab 分隔的 Unicode 文字檔，每行格式如下：

```
單字[Tab]音標[Tab]音檔路徑[Tab]解釋1[Tab]解釋2...
```

範例：
```
abacus	`æbəkəs	Sound\A\abacus.mp3	<aba-=abax-:一種計算工具>+<-us: calculus 小圓石>	一種利用小圓石幫助計算的工具
```

---

## 環境設定與執行步驟

### 1. 加入 Windows Media Player 參考

在 Visual Studio 方案總管，對「參考」按右鍵 → 加入參考 → COM → 勾選 **Windows Media Player** → 確定

### 2. 設定音效檔複製規則

選取方案總管中 `Sound\A\` 底下所有 `.mp3` 檔案，在屬性視窗設定：

> **複製到輸出目錄 → 有更新時才複製**

同樣對 `WordCards.txt` 也設定相同屬性。

### 3. 確認執行目錄結構

建置後 `bin\Debug\` 目錄結構需如下：

```
bin\Debug\
├── WordCards.exe
├── WordCards.txt
└── Sound\
    └── A\
        └── *.mp3
```

## 常見問題

| 問題 | 原因 | 解決方式 |
|------|------|----------|
| 找無 `Sound\A\xxx.mp3` 音效檔 | mp3 未複製到輸出目錄 | 設定「複製到輸出目錄：有更新時才複製」，或手動複製 Sound 資料夾到 `bin\Debug\` |

---
