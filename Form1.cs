using System; // 引入基本系統功能
using System.Drawing; // 引入字體與視窗繪圖功能
using System.Windows.Forms; // 引入 Windows Forms 控制項

namespace PomodoroTimer; // 設定專案命名空間

public partial class Form1 : Form // 定義番茄鐘主視窗
{
    private const int FocusSeconds = 25 * 60; // 正式專注時間：25 分鐘
    private const int ShortBreakSeconds = 5 * 60; // 正式短休息時間：5 分鐘

    private int sec = FocusSeconds; // 設定專注時間為 25 分鐘
    private int doneCount = 0; // 記錄已完成的專注循環次數
    private int gap = 16; // 設定按鈕之間的水平間距
    private bool isBreak = false; // 記錄目前是否處於休息模式
    private DateTime deadline; // 記錄目前倒數的預計結束時間
    private Label lblStatus = new Label(); // 建立顯示目前狀態的標籤
    private ComboBox comboBox1 = new ComboBox(); // 建立長休息時間選單
    private Button btnHelp = new Button(); // 建立使用說明按鈕

    public Form1() // 建立主視窗建構函式
    {
        InitializeComponent(); // 初始化 Designer 設計的控制項
        this.MaximizeBox = false; // 停用視窗最大化按鈕
        timer1.Interval = 100; // 設定計時器每 100 毫秒更新一次
        timer1.Enabled = false; // 初始關閉計時器

        UpdateTimeDisplay(); // 設定初始顯示時間（25:00）

        lblStatus.AutoSize = true; // 讓狀態標籤依文字自動調整大小
        lblStatus.Font = new Font("Microsoft JhengHei UI", 14F, FontStyle.Bold); // 設定狀態標籤字體
        lblStatus.Text = "準備開始"; // 設定初始狀態文字
        lblStatus.Top = label1.Top - 40; // 將狀態標籤放在時間上方
        this.Controls.Add(lblStatus); // 將狀態標籤加入主視窗
        SetStatus("準備開始"); // 更新並置中狀態標籤

        button1.Text = "開始"; // 設定主要按鈕文字
        button2.Text = "重設"; // 設定重設按鈕文字
        button2.Visible = false; // 初始隱藏重設按鈕
        button1.Left = (this.ClientSize.Width - button1.Width) / 2; // 讓主要按鈕水平置中

        comboBox1.DropDownStyle = ComboBoxStyle.DropDownList; // 限制使用者只能選擇選項
        comboBox1.Width = 130; // 設定下拉選單寬度
        comboBox1.Items.Add("15 分鐘"); // 加入 15 分鐘選項
        comboBox1.Items.Add("20 分鐘"); // 加入 20 分鐘選項
        comboBox1.Items.Add("25 分鐘"); // 加入 25 分鐘選項
        comboBox1.Items.Add("30 分鐘"); // 加入 30 分鐘選項
        comboBox1.SelectedIndex = 0; // 預設選擇 15 分鐘
        comboBox1.Visible = false; // 初始隱藏長休息選單
        this.Controls.Add(comboBox1); // 將長休息選單加入主視窗

        btnHelp.Text = "使用說明"; // 設定使用說明按鈕文字
        btnHelp.Font = new Font("Microsoft JhengHei UI", 10F); // 設定使用說明按鈕字體
        btnHelp.Width = 96; // 設定使用說明按鈕寬度
        btnHelp.Height = 32; // 設定使用說明按鈕高度
        btnHelp.Left = this.ClientSize.Width - btnHelp.Width - 12; // 將按鈕靠右排列
        btnHelp.Top = this.ClientSize.Height - btnHelp.Height - 12; // 將按鈕靠下排列
        btnHelp.Click += btnHelp_Click; // 綁定使用說明點擊事件
        this.Controls.Add(btnHelp); // 將使用說明按鈕加入主視窗
    }

    private void SetStatus(string message) // 建立統一更新狀態的方法
    {
        lblStatus.Text = message; // 更新狀態文字
        lblStatus.Left = (this.ClientSize.Width - lblStatus.Width) / 2; // 重新計算水平置中位置
        lblStatus.BringToFront(); // 將狀態標籤移到最上層
    }

    private void UpdateTimeDisplay() // 建立更新時間顯示的方法
    {
        int min = sec / 60; // 計算剩餘分鐘數
        int remSec = sec % 60; // 計算剩餘秒數
        label1.Text = min.ToString("00") + ":" + remSec.ToString("00"); // 顯示 MM:SS 格式
    }

    private void ArrangeButtons() // 建立統一排列按鈕的方法
    {
        button2.Top = button1.Top; // 讓重設按鈕與主要按鈕垂直對齊
        button1.Left = (this.ClientSize.Width - (button1.Width + gap + button2.Width)) / 2; // 計算兩顆按鈕整體置中的位置
        button2.Left = button1.Left + button1.Width + gap; // 將重設按鈕放在主要按鈕右側
    }

    private void StartTimer() // 建立啟動計時器的方法
    {
        deadline = DateTime.Now.AddSeconds(sec); // 計算目前階段的預計結束時間
        timer1.Enabled = true; // 啟動計時器
        button1.Text = "暫停"; // 將主要按鈕文字改成暫停
        button2.Visible = true; // 顯示重設按鈕
        SetStatus(isBreak ? "休息中" : "專注中"); // 根據目前模式更新狀態
        ArrangeButtons(); // 重新排列按鈕
    }

    private void button1_Click(object sender, EventArgs e) // 處理開始、暫停及繼續事件
    {
        if (!timer1.Enabled) // 判斷目前計時器是否停止
        {
            StartTimer(); // 啟動或繼續計時器
        }
        else // 如果計時器正在倒數
        {
            sec = Math.Max(0, (int)Math.Ceiling((deadline - DateTime.Now).TotalSeconds)); // 計算暫停時實際剩餘秒數
            timer1.Enabled = false; // 停止計時器
            UpdateTimeDisplay(); // 更新剩餘時間顯示
            button1.Text = "繼續"; // 將主要按鈕改成繼續
            SetStatus("暫停"); // 更新狀態文字
        }
    }

    private void button2_Click(object sender, EventArgs e) // 處理重設按鈕事件
    {
        DialogResult ans = MessageBox.Show("確定要重設目前番茄鐘嗎？", "確認重設", MessageBoxButtons.YesNo, MessageBoxIcon.Question); // 顯示重設確認視窗

        if (ans == DialogResult.Yes) // 判斷使用者是否確認重設
        {
            timer1.Enabled = false; // 停止計時器
            sec = FocusSeconds; // 恢復專注時間為 25 分鐘
            doneCount = 0; // 清除已完成循環次數
            isBreak = false; // 恢復專注模式
            comboBox1.SelectedIndex = 0; // 恢復長休息預設選項
            comboBox1.Visible = false; // 隱藏長休息選單
            UpdateTimeDisplay(); // 更新畫面時間
            SetStatus("準備開始"); // 恢復初始狀態文字
            button1.Text = "開始"; // 恢復主要按鈕文字
            button2.Visible = false; // 隱藏重設按鈕
            button1.Left = (this.ClientSize.Width - button1.Width) / 2; // 讓主要按鈕重新置中
        }
    }

    private void timer1_Tick(object sender, EventArgs e) // 處理計時器每次觸發的事件
    {
        sec = Math.Max(0, (int)Math.Ceiling((deadline - DateTime.Now).TotalSeconds)); // 根據實際時間計算剩餘秒數
        UpdateTimeDisplay(); // 更新畫面倒數時間

        if (sec <= 0) // 判斷倒數是否已經結束
        {
            timer1.Enabled = false; // 停止計時器
            CompletePhase(); // 執行目前階段結束流程
        }
    }

    private void CompletePhase() // 統一處理專注與休息結束事件
    {
        if (!isBreak) // 判斷剛結束的是專注階段
        {
            doneCount++; // 已完成專注循環次數增加一次

            if (doneCount % 4 == 0) // 判斷是否完成第四輪
            {
                MessageBox.Show("已完成 " + doneCount + " 個循環！\n按下確定後選擇長休息時間。", "專注完成", MessageBoxButtons.OK, MessageBoxIcon.Information); // 顯示第一個完成提示彈窗

                int selectedMinutes = SelectLongBreak(); // 開啟長休息選擇視窗並取得選擇的分鐘數

                sec = selectedMinutes * 60; // 將長休息分鐘數轉換成秒數
                isBreak = true; // 切換成休息模式
                UpdateTimeDisplay(); // 更新長休息時間顯示
                StartTimer(); // 第二次確定後直接開始長休息
            }
            else // 如果尚未完成四輪
            {
                MessageBox.Show("專注時間到！\n已完成 " + doneCount + " 輪。\n按下確定後直接開始 5 分鐘休息。", "專注完成", MessageBoxButtons.OK, MessageBoxIcon.Information); // 顯示專注完成提示彈窗

                sec = ShortBreakSeconds; // 設定短休息時間為 5 分鐘
                isBreak = true; // 切換成休息模式
                UpdateTimeDisplay(); // 更新短休息時間顯示
                StartTimer(); // 按下確定後直接開始短休息
            }
        }
        else // 如果剛結束的是休息階段
        {
            MessageBox.Show("休息結束！\n按下確定後直接開始下一輪 25 分鐘專注。", "休息完成", MessageBoxButtons.OK, MessageBoxIcon.Information); // 顯示休息結束提示彈窗

            sec = FocusSeconds; // 設定下一輪專注時間為 25 分鐘
            isBreak = false; // 切換回專注模式
            UpdateTimeDisplay(); // 更新下一輪專注時間
            StartTimer(); // 按下確定後直接開始下一輪專注
        }
    }

    private int SelectLongBreak() // 建立長休息時間選擇視窗並回傳選擇分鐘數
    {
        Form selectForm = new Form(); // 建立長休息選擇視窗
        selectForm.Text = "選擇長休息時間"; // 設定視窗標題
        selectForm.ClientSize = new Size(300, 150); // 設定視窗大小
        selectForm.FormBorderStyle = FormBorderStyle.FixedDialog; // 固定視窗大小
        selectForm.MaximizeBox = false; // 停用最大化按鈕
        selectForm.MinimizeBox = false; // 停用最小化按鈕
        selectForm.ControlBox = false; // 隱藏視窗關閉按鈕，確保使用者完成選擇
        selectForm.StartPosition = FormStartPosition.CenterParent; // 讓選擇視窗置中顯示

        Label lblSelect = new Label(); // 建立選擇提示標籤
        lblSelect.Text = "請選擇長休息時間："; // 設定提示文字
        lblSelect.Font = new Font("Microsoft JhengHei UI", 11F); // 設定提示文字字體
        lblSelect.AutoSize = true; // 讓標籤依文字自動調整大小
        lblSelect.Location = new Point(25, 20); // 設定提示標籤位置

        ComboBox selectBox = new ComboBox(); // 建立選擇長休息時間的下拉選單
        selectBox.DropDownStyle = ComboBoxStyle.DropDownList; // 限制使用者只能選擇選項
        selectBox.Items.Add("15 分鐘"); // 加入 15 分鐘選項
        selectBox.Items.Add("20 分鐘"); // 加入 20 分鐘選項
        selectBox.Items.Add("25 分鐘"); // 加入 25 分鐘選項
        selectBox.Items.Add("30 分鐘"); // 加入 30 分鐘選項
        selectBox.SelectedIndex = 0; // 預設選擇 15 分鐘
        selectBox.Width = 120; // 設定下拉選單寬度
        selectBox.Location = new Point(25, 55); // 設定下拉選單位置

        Button btnConfirm = new Button(); // 建立確認按鈕
        btnConfirm.Text = "確定"; // 設定確認按鈕文字
        btnConfirm.Size = new Size(90, 32); // 設定確認按鈕大小
        btnConfirm.Location = new Point(185, 100); // 設定確認按鈕位置
        btnConfirm.DialogResult = DialogResult.OK; // 設定按下按鈕後回傳確定結果

        selectForm.Controls.Add(lblSelect); // 將提示標籤加入選擇視窗
        selectForm.Controls.Add(selectBox); // 將下拉選單加入選擇視窗
        selectForm.Controls.Add(btnConfirm); // 將確認按鈕加入選擇視窗
        selectForm.AcceptButton = btnConfirm; // 設定 Enter 鍵也能確認選擇

        selectForm.ShowDialog(this); // 顯示長休息選擇視窗

        int[] minutes = { 15, 20, 25, 30 }; // 建立長休息分鐘數對照陣列
        return minutes[selectBox.SelectedIndex]; // 回傳使用者選擇的長休息分鐘數
    }

    private void btnHelp_Click(object sender, EventArgs e) // 處理使用說明按鈕事件
    {
        Form helpForm = new Form(); // 建立使用說明視窗
        helpForm.Text = "使用說明"; // 設定說明視窗標題
        helpForm.ClientSize = new Size(440, 290); // 設定說明視窗大小
        helpForm.MaximizeBox = false; // 停用最大化按鈕
        helpForm.MinimizeBox = false; // 停用最小化按鈕
        helpForm.FormBorderStyle = FormBorderStyle.FixedDialog; // 固定視窗大小
        helpForm.StartPosition = FormStartPosition.CenterParent; // 讓說明視窗置中

        Label lblHelpText = new Label(); // 建立說明文字標籤
        lblHelpText.Font = new Font("Microsoft JhengHei UI", 11F); // 設定說明文字字體
        lblHelpText.Location = new Point(20, 18); // 設定說明文字位置
        lblHelpText.Size = new Size(400, 205); // 設定說明文字顯示範圍
        lblHelpText.Text = "【番茄鐘工作法】\n" + // 加入番茄鐘介紹標題
                           "專注 25 分鐘後休息 5 分鐘，每完成 4 輪可選擇 15～30 分鐘長休息。\n\n" + // 說明正式時間規則
                           "【操作說明】\n" + // 加入操作說明標題
                           "1. 按開始即可啟動倒數。\n" + // 說明開始操作
                           "2. 計時中可以暫停或繼續。\n" + // 說明暫停操作
                           "3. 時間到後按確定，自動進入下一階段。\n" + // 說明自動切換流程
                           "4. 第四輪結束後，先確認再選擇長休息時間。\n" + // 說明長休息選擇流程
                           "5. 重設會清除目前所有循環紀錄。"; // 說明重設功能

        Button btnClose = new Button(); // 建立關閉說明視窗的按鈕
        btnClose.Text = "知道了"; // 設定關閉按鈕文字
        btnClose.Size = new Size(100, 34); // 設定關閉按鈕大小
        btnClose.Location = new Point(170, 238); // 設定關閉按鈕位置
        btnClose.Click += (s, args) => helpForm.Close(); // 綁定關閉說明視窗事件

        helpForm.Controls.Add(lblHelpText); // 將說明文字加入視窗
        helpForm.Controls.Add(btnClose); // 將關閉按鈕加入視窗
        helpForm.ShowDialog(this); // 顯示使用說明視窗
    }
}