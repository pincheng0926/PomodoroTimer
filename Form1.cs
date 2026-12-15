using System; // 引入基本系統功能
using System.Drawing; // 引入繪圖與字體設定功能
using System.Windows.Forms; // 引入 Windows Forms 視窗控制項功能

namespace PomodoroTimer; // 專案命名空間（請與你的 Form1.Designer.cs 一致）

public partial class Form1 : Form // 定義主視窗類別
{
    int sec = 25 * 60; // 宣告剩餘秒數變數，正式專注時間設為 25 分鐘（1500 秒）
    int min = 0; // 宣告顯示用分鐘變數
    int remSec = 0; // 宣告顯示用剩餘秒數變數
    int gap = 16; // 宣告按鈕並排時的水平間距變數
    int doneCount = 0; // 宣告已完成專注循環次數變數
    int longMin = 15; // 宣告長休息分鐘數變數，預設 15 分鐘
    int isBreak = 0; // 宣告模式旗標變數：0 代表專注模式，1 代表休息模式
    DialogResult ans = DialogResult.No; // 宣告存放確認彈窗選擇結果的變數
    Label lblStatus = new Label(); // 宣告顯示目前狀態的標籤控制項變數
    ComboBox comboBox1 = new ComboBox(); // 宣告選擇 15/20/25/30 分鐘長休息的下拉選單變數
    Button btnHelp = new Button(); // 宣告右下角「使用說明」按鈕變數

    public Form1() // 視窗建構函式，程式啟動時執行
    {
        InitializeComponent(); // 初始化設計工具建立的控制項
        this.MaximizeBox = false; // 停用視窗右上角最大化按鈕，避免全螢幕排版跑掉
        timer1.Interval = 1000; // 設定計時器每 1000 毫秒（1 秒）觸發一次
        timer1.Enabled = false; // 初始設定計時器為關閉狀態
        min = sec / 60; // 用整數除法計算初始分鐘數
        remSec = sec % 60; // 用餘數計算初始剩餘秒數
        label1.Text = min.ToString("00") + ":" + remSec.ToString("00"); // 顯示初始倒數時間 25:00
        lblStatus.AutoSize = true; // 讓狀態標籤依文字大小自動調整寬度與高度
        lblStatus.Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold); // 放大狀態字體為 14pt 粗體
        lblStatus.Text = "準備開始"; // 設定初始狀態文字為「準備開始」
        lblStatus.Top = label1.Top - lblStatus.Height - 16; // 將放大後的狀態標籤放在時間 label1 上方並留間距
        if (lblStatus.Top < 8) // 判斷狀態標籤是否太靠近視窗頂部邊緣
        {
            lblStatus.Top = 8; // 限制狀態標籤最小上邊距為 8 像素
            label1.Top = lblStatus.Top + lblStatus.Height + 8; // 讓時間 label1 往下移避免與放大後的狀態字重疊
        }
        lblStatus.Left = (this.ClientSize.Width - lblStatus.Width) / 2; // 讓狀態標籤在時間上方水平置中
        this.Controls.Add(lblStatus); // 將狀態標籤加入表單控制項集合
        lblStatus.BringToFront(); // 將狀態標籤移到最上層確保清楚顯示
        button1.Text = "開始"; // 設定主按鈕文字為「開始」
        button2.Text = "重設"; // 設定重設按鈕文字為「重設」
        button2.Visible = false; // 一開始尚未開始計時，先隱藏重設按鈕
        button1.Left = (this.ClientSize.Width - button1.Width) / 2; // 讓開始按鈕一開始水平置中
        comboBox1.DropDownStyle = ComboBoxStyle.DropDownList; // 設定下拉選單只能選擇不能亂打字
        comboBox1.Width = 130; // 設定下拉選單寬度為 130 像素，容納「XX 分鐘」
        comboBox1.Top = button1.Top + button1.Height + 12; // 放在按鈕下方 12 像素，避免往上撞到 label1
        comboBox1.Left = (this.ClientSize.Width - comboBox1.Width) / 2; // 讓下拉選單水平置中
        comboBox1.Items.Add("15 分鐘"); // 加入長休息選項 15 分鐘
        comboBox1.Items.Add("20 分鐘"); // 加入長休息選項 20 分鐘
        comboBox1.Items.Add("25 分鐘"); // 加入長休息選項 25 分鐘
        comboBox1.Items.Add("30 分鐘"); // 加入長休息選項 30 分鐘
        comboBox1.SelectedIndex = 0; // 預設選取第一個選項（15 分鐘）
        comboBox1.Visible = false; // 預設先隱藏長休息下拉選單
        this.Controls.Add(comboBox1); // 將下拉選單加入表單控制項集合
        comboBox1.BringToFront(); // 將下拉選單移到最上層，避免被蓋住
        btnHelp.Text = "使用說明"; // 設定右下角按鈕文字為「使用說明」
        btnHelp.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Regular); // 設定按鈕上的字體為 10pt
        btnHelp.Width = 96; // 設定使用說明按鈕寬度為 96 像素
        btnHelp.Height = 32; // 設定使用說明按鈕高度為 32 像素
        btnHelp.Left = this.ClientSize.Width - btnHelp.Width - 12; // 靠右對齊表單右邊界並留 12 像素間距
        btnHelp.Top = this.ClientSize.Height - btnHelp.Height - 12; // 靠下對齊表單底邊並留 12 像素間距
        btnHelp.Click += btnHelp_Click; // 綁定使用說明按鈕的點擊事件
        this.Controls.Add(btnHelp); // 將使用說明按鈕加入表單控制項集合
        btnHelp.BringToFront(); // 將使用說明按鈕放在最上層方便點擊
    }

    private void btnHelp_Click(object sender, EventArgs e) // 點擊右下角「使用說明」按鈕時執行
    {
        Form helpForm = new Form(); // 建立一個可自訂字體大小的說明視窗
        helpForm.Text = "使用說明"; // 設定說明視窗標題
        helpForm.ClientSize = new Size(440, 290); // 設定說明視窗寬度與高度
        helpForm.MaximizeBox = false; // 停用說明視窗最大化按鈕
        helpForm.MinimizeBox = false; // 停用說明視窗最小化按鈕
        helpForm.FormBorderStyle = FormBorderStyle.FixedDialog; // 固定說明視窗邊框避免亂拉
        helpForm.StartPosition = FormStartPosition.CenterParent; // 讓說明視窗置中於主視窗
        Label lblHelpText = new Label(); // 建立顯示放大說明文字的標籤
        lblHelpText.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular); // 設定說明文字字體為 12pt
        lblHelpText.Location = new Point(20, 18); // 設定說明文字左上角座標
        lblHelpText.Size = new Size(400, 205); // 設定說明文字顯示區域大小
        lblHelpText.Text = // 填入番茄鐘介紹與操作說明
            "【什麼是番茄鐘工作法？】\n" + // 番茄鐘介紹標題
            "專注 25 分鐘後休息 5 分鐘；每完成 4 個循環，可自訂休息 15～30 分鐘，幫助集中精神、避免疲勞。\n\n" + // 番茄鐘規則
            "【操作說明】\n" + // 操作說明標題
            "1. 按「開始」倒數，右側會出現「重設」，中途可「暫停／繼續」。\n" + // 開始與重設說明
            "2. 時間到按確定後直接接續休息或下一輪專注；第 4 輪可選長休息。\n" + // 自動接續與長休息說明
            "3. 按「重設」會跳出確認視窗，避免手滑誤觸。"; // 防誤觸確認說明
        Button btnClose = new Button(); // 建立關閉說明視窗的按鈕
        btnClose.Text = "知道了"; // 設定關閉按鈕文字
        btnClose.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Regular); // 設定關閉按鈕字體大小
        btnClose.Size = new Size(100, 34); // 設定關閉按鈕大小
        btnClose.Location = new Point((helpForm.ClientSize.Width - 100) / 2, 238); // 讓關閉按鈕水平置中在下方
        btnClose.Click += (s, args) => helpForm.Close(); // 點擊「知道了」關閉說明視窗
        helpForm.Controls.Add(lblHelpText); // 將說明文字標籤加入說明視窗
        helpForm.Controls.Add(btnClose); // 將關閉按鈕加入說明視窗
        helpForm.ShowDialog(this); // 以對話框方式顯示說明視窗
    }

    private void button1_Click(object sender, EventArgs e) // 點擊「開始 / 暫停 / 繼續」按鈕時執行
    {
        if (timer1.Enabled == false) // 判斷計時器目前是否處於停止狀態
        {
            timer1.Interval = 1000; // 確保計時器間隔為 1000 毫秒
            timer1.Enabled = true; // 啟動計時器開始倒數
            if (isBreak == 0) // 判斷目前是專注模式還是休息模式
            {
                lblStatus.Text = "專注中"; // 專注倒數時狀態顯示「專注中」
            }
            else // 若為休息模式
            {
                lblStatus.Text = "休息中"; // 休息倒數時狀態顯示「休息中」
            }
            lblStatus.Left = (this.ClientSize.Width - lblStatus.Width) / 2; // 每次更新狀態文字後重新水平置中
            button1.Text = "暫停"; // 將按鈕文字改為「暫停」
            button2.Top = button1.Top; // 讓重設按鈕與開始按鈕垂直對齊
            button1.Left = (this.ClientSize.Width - (button1.Width + gap + button2.Width)) / 2; // 兩顆按鈕整體置中後，button1 放左側
            button2.Left = button1.Left + button1.Width + gap; // button2 放 button1 右側並留間距
            button2.Visible = true; // 開始計時後顯示重設按鈕
        }
        else // 如果計時器目前正在倒數
        {
            timer1.Enabled = false; // 停止計時器做到暫停
            lblStatus.Text = "暫停"; // 暫停倒數時狀態顯示「暫停」
            lblStatus.Left = (this.ClientSize.Width - lblStatus.Width) / 2; // 重新讓狀態標籤水平置中
            button1.Text = "繼續"; // 將按鈕文字改為「繼續」
        }
    }

    private void button2_Click(object sender, EventArgs e) // 點擊「重設」按鈕時執行
    {
        ans = MessageBox.Show("確定要重設目前倒數時間嗎？", "確認重設", MessageBoxButtons.YesNo, MessageBoxIcon.Question); // 跳出確認視窗避免誤觸重設
        if (ans == DialogResult.Yes) // 判斷使用者是否按下「是」
        {
            timer1.Enabled = false; // 停止計時器
            isBreak = 0; // 回到專注模式
            sec = 25 * 60; // 將剩餘秒數重設回正式專注 25 分鐘
            min = sec / 60; // 用整數除法重算分鐘數
            remSec = sec % 60; // 用餘數重算剩餘秒數
            label1.Text = min.ToString("00") + ":" + remSec.ToString("00"); // 更新畫面時間為 25:00
            lblStatus.Text = "準備開始"; // 重設後狀態恢復為「準備開始」
            lblStatus.Left = (this.ClientSize.Width - lblStatus.Width) / 2; // 重新讓狀態標籤水平置中
            button1.Text = "開始"; // 將主按鈕文字恢復為「開始」
            button1.Left = (this.ClientSize.Width - button1.Width) / 2; // 讓主按鈕回到水平置中
            button2.Visible = false; // 隱藏重設按鈕
            comboBox1.Visible = false; // 隱藏長休息選單
        }
    }

    private void timer1_Tick(object sender, EventArgs e) // 計時器每次 Tick（每秒一次）執行
    {
        if (sec > 0) // 判斷剩餘秒數是否大於 0
        {
            sec = sec - 1; // 剩餘秒數減 1
            min = sec / 60; // 用整數除法算出分鐘數
            remSec = sec % 60; // 用餘數算出剩餘秒數
            label1.Text = min.ToString("00") + ":" + remSec.ToString("00"); // 更新時間顯示為 MM:SS
        }
        else // 當剩餘秒數歸零時
        {
            timer1.Enabled = false; // 先暫停計時器等提示視窗按確定
            if (isBreak == 0) // 判斷剛剛結束的是不是專注階段
            {
                doneCount = doneCount + 1; // 已完成專注循環數加 1
                if (doneCount % 4 == 0) // 用餘數判斷是否已完成 4 個循環
                {
                    comboBox1.Top = button1.Top + button1.Height + 12; // 將下拉選單放在按鈕下方並留出間距
                    comboBox1.Left = (this.ClientSize.Width - comboBox1.Width) / 2; // 讓下拉選單水平置中
                    comboBox1.Visible = true; // 顯示「15 分鐘 ~ 30 分鐘」選單讓使用者選長休息
                    comboBox1.BringToFront(); // 確保下拉選單在最上層不被蓋住
                    MessageBox.Show("已完成 " + doneCount + " 個循環！按下確定後直接進入長休息（可選 15～30 分鐘）。"); // 提示完成 4 輪並可直接開始長休息
                    if (comboBox1.SelectedIndex == 0) // 判斷下拉選單是否選到第 1 項（15 分鐘）
                    {
                        longMin = 15; // 設定長休息為 15 分鐘
                    }
                    if (comboBox1.SelectedIndex == 1) // 判斷下拉選單是否選到第 2 項（20 分鐘）
                    {
                        longMin = 20; // 設定長休息為 20 分鐘
                    }
                    if (comboBox1.SelectedIndex == 2) // 判斷下拉選單是否選到第 3 項（25 分鐘）
                    {
                        longMin = 25; // 設定長休息為 25 分鐘
                    }
                    if (comboBox1.SelectedIndex == 3) // 判斷下拉選單是否選到第 4 項（30 分鐘）
                    {
                        longMin = 30; // 設定長休息為 30 分鐘
                    }
                    sec = longMin * 60; // 依選擇的長休息分鐘數設定秒數
                }
                else // 未滿 4 輪時進入正式短休息
                {
                    comboBox1.Visible = false; // 未滿 4 輪時隱藏長休息選單
                    MessageBox.Show("專注時間到（已完成 " + doneCount + " 輪）！按下確定後直接開始 5 分鐘休息。"); // 提示專注結束並直接開始休息
                    sec = 5 * 60; // 正式短休息設為 5 分鐘（300 秒）
                }
                isBreak = 1; // 切換成休息模式
                min = sec / 60; // 用整數除法計算休息分鐘數
                remSec = sec % 60; // 用餘數計算休息剩餘秒數
                label1.Text = min.ToString("00") + ":" + remSec.ToString("00"); // 立即更新畫面顯示休息倒數時間
                lblStatus.Text = "休息中"; // 切換到休息階段後狀態顯示「休息中」
                lblStatus.Left = (this.ClientSize.Width - lblStatus.Width) / 2; // 重新讓狀態標籤水平置中
                button1.Text = "暫停"; // 主按鈕顯示為「暫停」
                button2.Top = button1.Top; // 讓重設按鈕與主按鈕垂直對齊
                button1.Left = (this.ClientSize.Width - (button1.Width + gap + button2.Width)) / 2; // 兩顆按鈕置中後 button1 放左側
                button2.Left = button1.Left + button1.Width + gap; // button2 放右側
                button2.Visible = true; // 顯示重設按鈕
                timer1.Interval = 1000; // 設定計時器每 1 秒觸發一次
                timer1.Enabled = true; // 按下確定後直接啟動計時器開始休息倒數
            }
            else // 剛剛結束的是休息階段
            {
                isBreak = 0; // 切換回專注模式
                comboBox1.Visible = false; // 隱藏長休息選單
                MessageBox.Show("休息結束！按下確定後直接開始下一輪 25 分鐘專注。"); // 提示休息結束並直接開始下一輪專注
                sec = 25 * 60; // 重設剩餘秒數為下一輪正式專注 25 分鐘
                min = sec / 60; // 用整數除法重算分鐘數
                remSec = sec % 60; // 用餘數重算剩餘秒數
                label1.Text = min.ToString("00") + ":" + remSec.ToString("00"); // 立即更新畫面顯示專注時間
                lblStatus.Text = "專注中"; // 回到專注階段後狀態顯示「專注中」
                lblStatus.Left = (this.ClientSize.Width - lblStatus.Width) / 2; // 重新讓狀態標籤水平置中
                button1.Text = "暫停"; // 主按鈕顯示為「暫停」
                button2.Top = button1.Top; // 讓重設按鈕與主按鈕垂直對齊
                button1.Left = (this.ClientSize.Width - (button1.Width + gap + button2.Width)) / 2; // 兩顆按鈕置中後 button1 放左側
                button2.Left = button1.Left + button1.Width + gap; // button2 放右側
                button2.Visible = true; // 顯示重設按鈕
                timer1.Interval = 1000; // 設定計時器每 1 秒觸發一次
                timer1.Enabled = true; // 按下確定後直接啟動計時器開始專注倒數
            }
        }
    }
}