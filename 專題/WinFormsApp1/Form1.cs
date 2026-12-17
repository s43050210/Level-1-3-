namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int timeLeft = 25 * 60; // 設定時間
        private void button1_Click(object sender, EventArgs e)
        {
            int minutes; // 宣告分鐘
            int seconds; // 宣告秒數

            if (int.TryParse(txtMinutes.Text, out minutes) && // 確認分鐘是數字
                int.TryParse(txtSeconds.Text, out seconds)) // 確認秒數是數字
            {
                if (minutes >= 0 && seconds >= 0 && seconds < 60 && (minutes + seconds) > 0) // 檢查時間是否正確
                {
                    timer1.Stop(); // 停止原本的計時器

                    timeLeft = minutes * 60 + seconds; // 輸入時間換算成秒數

                    lblTime.Text = minutes.ToString("00") + ":" + seconds.ToString("00"); // 顯示設定時間

                    lblMessage.Text = ""; // 清除時間到的訊息

                    timer1.Start(); // 開始倒數
                }
                else
                {
                    MessageBox.Show("請輸入正確的時間！"); // 顯示錯誤訊息
                }
            }
            else
            {
                MessageBox.Show("請輸入數字！"); // 顯示錯誤訊息
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timeLeft--; // 每執行一次減少一秒

            int minutes = timeLeft / 60; // 計算剩餘分鐘
            int seconds = timeLeft % 60; // 計算剩餘秒數

            lblTime.Text = minutes.ToString("00") + ":" + seconds.ToString("00"); // 顯示倒數時間

            if (timeLeft <= 0) // 如果時間到了
            {
                timer1.Stop(); // 停止計時器

                lblTime.Text = "00:00"; // 顯示00:00

                lblMessage.Text = "時間到，休息一下！"; // 顯示時間到的話
            }
        }
        private void btnPause_Click(object sender, EventArgs e)
        {
            timer1.Stop(); // 暫停倒數
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            timer1.Stop(); // 停止計時器

            int minutes; // 宣告分鐘變數
            int seconds; // 宣告秒數變數

            if (int.TryParse(txtMinutes.Text, out minutes) && // 確認分鐘是數字
                int.TryParse(txtSeconds.Text, out seconds) && // 確認秒數是數字
                minutes >= 0 && seconds >= 0 && seconds < 60 && (minutes + seconds) > 0) // 檢查時間
            {
                timeLeft = minutes * 60 + seconds; // 計算總秒數

                lblTime.Text = minutes.ToString("00") + ":" + seconds.ToString("00"); // 顯示設定時間

                lblMessage.Text = ""; // 清除提醒訊息
            }
            else
            {
                MessageBox.Show("請輸入正確的時間！"); // 顯示錯誤訊息
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

