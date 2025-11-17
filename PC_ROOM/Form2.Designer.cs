namespace PC_ROOM
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbID = new Label();
            tbID = new TextBox();
            lbPassWord = new Label();
            tbPassWord = new TextBox();
            btnSame = new Button();
            check = new CheckBox();
            btnJoin = new Button();
            saveFileDialog1 = new SaveFileDialog();
            lbCheckPassWord = new Label();
            tbCheckPassWord = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            label1 = new Label();
            tbName = new TextBox();
            lbCode = new Label();
            tbUsercode = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // lbID
            // 
            lbID.AutoSize = true;
            lbID.Location = new Point(66, 52);
            lbID.Name = "lbID";
            lbID.Size = new Size(77, 15);
            lbID.TabIndex = 0;
            lbID.Text = "아이디(12자)";
            // 
            // tbID
            // 
            tbID.Location = new Point(176, 50);
            tbID.MaxLength = 12;
            tbID.Name = "tbID";
            tbID.Size = new Size(123, 23);
            tbID.TabIndex = 1;
            // 
            // lbPassWord
            // 
            lbPassWord.AutoSize = true;
            lbPassWord.Location = new Point(66, 97);
            lbPassWord.Name = "lbPassWord";
            lbPassWord.Size = new Size(89, 15);
            lbPassWord.TabIndex = 0;
            lbPassWord.Text = "비밀번호(12자)";
            // 
            // tbPassWord
            // 
            tbPassWord.Location = new Point(176, 94);
            tbPassWord.MaxLength = 12;
            tbPassWord.Name = "tbPassWord";
            tbPassWord.Size = new Size(123, 23);
            tbPassWord.TabIndex = 1;
            tbPassWord.TextChanged += textBox2_TextChanged;
            // 
            // btnSame
            // 
            btnSame.Location = new Point(329, 48);
            btnSame.Name = "btnSame";
            btnSame.Size = new Size(75, 23);
            btnSame.TabIndex = 2;
            btnSame.Text = "중복체크";
            btnSame.UseVisualStyleBackColor = true;
            btnSame.Click += btnSame_Click;
            // 
            // check
            // 
            check.AutoSize = true;
            check.Location = new Point(330, 98);
            check.Name = "check";
            check.Size = new Size(74, 19);
            check.TabIndex = 5;
            check.Text = "   보이기";
            check.UseVisualStyleBackColor = true;
            check.CheckedChanged += check_CheckedChanged;
            // 
            // btnJoin
            // 
            btnJoin.Location = new Point(145, 284);
            btnJoin.Name = "btnJoin";
            btnJoin.Size = new Size(154, 62);
            btnJoin.TabIndex = 6;
            btnJoin.Text = "회원가입";
            btnJoin.UseVisualStyleBackColor = true;
            btnJoin.Click += btnJoin_Click;
            // 
            // lbCheckPassWord
            // 
            lbCheckPassWord.AutoSize = true;
            lbCheckPassWord.Location = new Point(66, 142);
            lbCheckPassWord.Name = "lbCheckPassWord";
            lbCheckPassWord.Size = new Size(79, 15);
            lbCheckPassWord.TabIndex = 0;
            lbCheckPassWord.Text = "비밀번호확인";
            // 
            // tbCheckPassWord
            // 
            tbCheckPassWord.Location = new Point(176, 139);
            tbCheckPassWord.MaxLength = 12;
            tbCheckPassWord.Name = "tbCheckPassWord";
            tbCheckPassWord.PasswordChar = '●';
            tbCheckPassWord.Size = new Size(123, 23);
            tbCheckPassWord.TabIndex = 1;
            tbCheckPassWord.TextChanged += textBox2_TextChanged;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(66, 191);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 7;
            label1.Text = "이름";
            // 
            // tbName
            // 
            tbName.Location = new Point(176, 188);
            tbName.MaxLength = 8;
            tbName.Name = "tbName";
            tbName.Size = new Size(123, 23);
            tbName.TabIndex = 8;
            // 
            // lbCode
            // 
            lbCode.AutoSize = true;
            lbCode.Location = new Point(66, 233);
            lbCode.Name = "lbCode";
            lbCode.Size = new Size(55, 15);
            lbCode.TabIndex = 9;
            lbCode.Text = "유저코드";
            // 
            // tbUsercode
            // 
            tbUsercode.Location = new Point(176, 233);
            tbUsercode.Name = "tbUsercode";
            tbUsercode.Size = new Size(123, 23);
            tbUsercode.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(305, 233);
            label2.Name = "label2";
            label2.Size = new Size(186, 60);
            label2.TabIndex = 11;
            label2.Text = "비밀코드는 계정이 잠기거나\r\n비밀번호를 잊었을때 사용됩니다.\r\n\r\n\r\n";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(495, 358);
            Controls.Add(label2);
            Controls.Add(tbUsercode);
            Controls.Add(lbCode);
            Controls.Add(tbName);
            Controls.Add(label1);
            Controls.Add(btnJoin);
            Controls.Add(check);
            Controls.Add(btnSame);
            Controls.Add(tbCheckPassWord);
            Controls.Add(lbCheckPassWord);
            Controls.Add(tbPassWord);
            Controls.Add(lbPassWord);
            Controls.Add(tbID);
            Controls.Add(lbID);
            Name = "Form2";
            Text = "회원가입";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbID;
        private TextBox tbID;
        private Label lbPassWord;
        private TextBox tbPassWord;
        private Button btnSame;
        private CheckBox check;
        private Button btnJoin;
        private SaveFileDialog saveFileDialog1;
        protected Label lbCheckPassWord;
        protected TextBox tbCheckPassWord;
        private OpenFileDialog openFileDialog1;
        private Label label1;
        private TextBox tbName;
        private Label lbCode;
        private TextBox tbUsercode;
        private Label label2;
    }
}