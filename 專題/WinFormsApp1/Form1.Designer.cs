namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTime = new Label();
            button1 = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            btnPause = new Button();
            btnReset = new Button();
            lblMessage = new Label();
            lblSetTime = new Label();
            txtMinutes = new TextBox();
            lblSetSeconds = new Label();
            txtSeconds = new TextBox();
            SuspendLayout();
            // 
            // lblTime
            // 
            lblTime.Location = new Point(316, 126);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(221, 83);
            lblTime.TabIndex = 0;
            lblTime.Text = "25:00";
            // 
            // button1
            // 
            button1.Location = new Point(289, 223);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "開始";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // timer1
            // 
            timer1.Interval = 500;
            timer1.Tick += timer1_Tick;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(452, 223);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(75, 23);
            btnPause.TabIndex = 2;
            btnPause.Text = "暫停";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(578, 242);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 3;
            btnReset.Text = "重設";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            lblMessage.Location = new Point(498, 106);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 20);
            lblMessage.TabIndex = 4;
            // 
            // lblSetTime
            // 
            lblSetTime.AutoSize = true;
            lblSetTime.Location = new Point(542, 320);
            lblSetTime.Name = "lblSetTime";
            lblSetTime.Size = new Size(55, 15);
            lblSetTime.TabIndex = 5;
            lblSetTime.Text = "設定分鐘";
            // 
            // txtMinutes
            // 
            txtMinutes.Location = new Point(542, 351);
            txtMinutes.Name = "txtMinutes";
            txtMinutes.Size = new Size(100, 23);
            txtMinutes.TabIndex = 6;
            txtMinutes.Text = "25";
            // 
            // lblSetSeconds
            // 
            lblSetSeconds.AutoSize = true;
            lblSetSeconds.Location = new Point(659, 320);
            lblSetSeconds.Name = "lblSetSeconds";
            lblSetSeconds.Size = new Size(55, 15);
            lblSetSeconds.TabIndex = 7;
            lblSetSeconds.Text = "設定秒數";
            // 
            // txtSeconds
            // 
            txtSeconds.Location = new Point(648, 351);
            txtSeconds.Name = "txtSeconds";
            txtSeconds.Size = new Size(100, 23);
            txtSeconds.TabIndex = 8;
            txtSeconds.Text = "0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtSeconds);
            Controls.Add(lblSetSeconds);
            Controls.Add(txtMinutes);
            Controls.Add(lblSetTime);
            Controls.Add(lblMessage);
            Controls.Add(btnReset);
            Controls.Add(btnPause);
            Controls.Add(button1);
            Controls.Add(lblTime);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTime;
        private Button button1;
        private System.Windows.Forms.Timer timer1;
        private Button btnPause;
        private Button btnReset;
        private Label lblMessage;
        private Label lblSetTime;
        private TextBox txtMinutes;
        private Label lblSetSeconds;
        private TextBox txtSeconds;
    }
}
