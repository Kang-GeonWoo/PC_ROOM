namespace PC_ROOM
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
            label1 = new Label();
            tbID = new TextBox();
            label2 = new Label();
            tbPassWord = new TextBox();
            btnLogin = new Button();
            btnJoin = new Button();
            saveFileDialog1 = new SaveFileDialog();
            label3 = new Label();
            button1 = new Button();
            btnAccount = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(96, 89);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 0;
            label1.Text = "아이디";
            // 
            // tbID
            // 
            tbID.Location = new Point(179, 86);
            tbID.MaxLength = 12;
            tbID.Name = "tbID";
            tbID.Size = new Size(100, 23);
            tbID.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(96, 140);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 0;
            label2.Text = "비밀번호";
            // 
            // tbPassWord
            // 
            tbPassWord.Location = new Point(179, 137);
            tbPassWord.MaxLength = 12;
            tbPassWord.Name = "tbPassWord";
            tbPassWord.PasswordChar = '*';
            tbPassWord.Size = new Size(100, 23);
            tbPassWord.TabIndex = 1;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(96, 192);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(75, 23);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "로그인";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnJoin
            // 
            btnJoin.Location = new Point(204, 192);
            btnJoin.Name = "btnJoin";
            btnJoin.Size = new Size(75, 23);
            btnJoin.TabIndex = 2;
            btnJoin.Text = "회원가입";
            btnJoin.UseVisualStyleBackColor = true;
            btnJoin.Click += btnJoin_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Cursor = Cursors.IBeam;
            label3.Font = new Font("궁서체", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(79, 21);
            label3.Name = "label3";
            label3.Size = new Size(229, 32);
            label3.TabIndex = 3;
            label3.Text = "건우네 피시방";
            // 
            // button1
            // 
            button1.Location = new Point(96, 221);
            button1.Name = "button1";
            button1.Size = new Size(183, 41);
            button1.TabIndex = 4;
            button1.Text = "시간충전";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnAccount
            // 
            btnAccount.Location = new Point(307, 192);
            btnAccount.Name = "btnAccount";
            btnAccount.Size = new Size(75, 70);
            btnAccount.TabIndex = 5;
            btnAccount.Text = "계정활성화";
            btnAccount.UseVisualStyleBackColor = true;
            btnAccount.Click += btnAccount_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.윈도우_배경화면;
            ClientSize = new Size(394, 274);
            Controls.Add(btnAccount);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(btnJoin);
            Controls.Add(btnLogin);
            Controls.Add(tbPassWord);
            Controls.Add(label2);
            Controls.Add(tbID);
            Controls.Add(label1);
            Name = "Form1";
            Text = "로그인";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbID;
        private Label label2;
        private TextBox tbPassWord;
        private Button btnLogin;
        private Button btnJoin;
        private SaveFileDialog saveFileDialog1;
        private Label label3;
        private Button button1;
        private Button btnAccount;
    }
}
