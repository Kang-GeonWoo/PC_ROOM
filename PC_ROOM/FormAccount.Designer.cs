namespace PC_ROOM
{
    partial class FormAccount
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            tbID = new TextBox();
            tbCode = new TextBox();
            button1 = new Button();
            label4 = new Label();
            tbPS = new TextBox();
            label5 = new Label();
            tbNewPS = new TextBox();
            label6 = new Label();
            tbCheckNewPS = new TextBox();
            checkBox1 = new CheckBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(126, 46);
            label1.Name = "label1";
            label1.Size = new Size(133, 25);
            label1.TabIndex = 0;
            label1.Text = "비밀번호 변경";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(91, 109);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 1;
            label2.Text = "아이디";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(91, 156);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 2;
            label3.Text = "유저코드";
            // 
            // tbID
            // 
            tbID.Location = new Point(188, 109);
            tbID.Name = "tbID";
            tbID.Size = new Size(100, 23);
            tbID.TabIndex = 3;
            // 
            // tbCode
            // 
            tbCode.Location = new Point(188, 153);
            tbCode.Name = "tbCode";
            tbCode.Size = new Size(100, 23);
            tbCode.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(126, 364);
            button1.Name = "button1";
            button1.Size = new Size(124, 44);
            button1.TabIndex = 4;
            button1.Text = "비밀번호 변경";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(91, 195);
            label4.Name = "label4";
            label4.Size = new Size(83, 15);
            label4.TabIndex = 2;
            label4.Text = "현재 비밀번호";
            // 
            // tbPS
            // 
            tbPS.Location = new Point(188, 192);
            tbPS.Name = "tbPS";
            tbPS.Size = new Size(100, 23);
            tbPS.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(91, 255);
            label5.Name = "label5";
            label5.Size = new Size(71, 15);
            label5.TabIndex = 2;
            label5.Text = "새 비밀번호";
            // 
            // tbNewPS
            // 
            tbNewPS.Location = new Point(188, 247);
            tbNewPS.Name = "tbNewPS";
            tbNewPS.Size = new Size(100, 23);
            tbNewPS.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(91, 303);
            label6.Name = "label6";
            label6.Size = new Size(83, 15);
            label6.TabIndex = 2;
            label6.Text = "비밀번호 확인";
            // 
            // tbCheckNewPS
            // 
            tbCheckNewPS.Location = new Point(188, 295);
            tbCheckNewPS.Name = "tbCheckNewPS";
            tbCheckNewPS.PasswordChar = '●';
            tbCheckNewPS.Size = new Size(100, 23);
            tbCheckNewPS.TabIndex = 3;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(315, 251);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(62, 19);
            checkBox1.TabIndex = 5;
            checkBox1.Text = "보이기";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // FormAccount
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(421, 450);
            Controls.Add(checkBox1);
            Controls.Add(button1);
            Controls.Add(tbCheckNewPS);
            Controls.Add(tbNewPS);
            Controls.Add(tbPS);
            Controls.Add(tbCode);
            Controls.Add(tbID);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormAccount";
            Text = "FormAccount";
            Load += FormAccount_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tbID;
        private TextBox tbCode;
        private Button button1;
        private Label label4;
        private TextBox tbPS;
        private Label label5;
        private TextBox tbNewPS;
        private Label label6;
        private TextBox tbCheckNewPS;
        private CheckBox checkBox1;
    }
}