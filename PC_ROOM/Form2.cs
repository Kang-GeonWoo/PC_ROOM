using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PC_ROOM
{
    public partial class Form2 : Form
    {
        bool CheckSame = false;
        bool CheckSamePS = false;
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (tbPassWord.Text == tbCheckPassWord.Text)
            {
                CheckSamePS = true;
            }
        }

        private void check_CheckedChanged(object sender, EventArgs e)
        {
            if (check.Checked == true)
            {
                tbPassWord.UseSystemPasswordChar = false;
            }
            else
                tbPassWord.UseSystemPasswordChar = true;
        }

        private void btnJoin_Click(object sender, EventArgs e)
        {
            string filePath = @"K:\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\융합_1기_수행미션및프로젝트_2025_6_23~2026_1_23\1_C#키오스크\22_Kiosk_강건우\프로젝트\PC_ROOM\People_DB.txt";
            string password = tbPassWord.Text;
            char[] forbiddenChars = { ' ', ',', '\t', '\n', '\r' }; // 금지문자

            bool hasForbidden = password.IndexOfAny(forbiddenChars) >= 0;
            if (CheckSame == true && CheckSamePS == true)
            {

                if (hasForbidden)
                {
                    MessageBox.Show("비밀번호에는 공백, 쉼표 등 특수문자를 사용할 수 없습니다.", "입력 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    using (StreamWriter writer = new StreamWriter(filePath, true)) // true = 이어쓰기
                    {
                        writer.Write(tbID.Text);
                        writer.Write("," + tbPassWord.Text);
                        writer.Write("," + tbName.Text);
                        writer.Write("," + tbUsercode.Text);
                        writer.Write("," + "0" + "\n");
                    }

                    MessageBox.Show("회원가입이 완료되었습니다.", "완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("파일 저장 중 오류 발생: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            else
            {
                if (CheckSame == false)
                {
                    MessageBox.Show("아이디를 확인해주세요", "오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (CheckSamePS == false)
                {
                    MessageBox.Show("비밃번호를 확인해주세요", "오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }



               
                
            }
            }
        

        private void Form2_Load(object sender, EventArgs e)
        {
            tbPassWord.UseSystemPasswordChar = true;

        }
        
        private void btnSame_Click(object sender, EventArgs e)
        {
            int check=0;
            foreach (string line in File.ReadAllLines(@"K:\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\융합_1기_수행미션및프로젝트_2025_6_23~2026_1_23\1_C#키오스크\22_Kiosk_강건우\프로젝트\PC_ROOM\People_DB.txt"))
            {
                string[] parts = line.Split(',');

                if (parts[0] == tbID.Text)
                {
                    check++;
                }
                 
            }
            if(check == 0)
            {
                CheckSame = true;
                MessageBox.Show("사용가능한 아이디입니다");
                return;
            }
            else
            {
                CheckSame=false;
                MessageBox.Show("이미 사용중인 아이디입니다");
                return;
            }
        }
    }
}
