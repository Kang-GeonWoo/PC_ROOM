using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PC_ROOM
{
    public partial class FormAccount : Form
    {
       
        public FormAccount()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string filePath = @"K:\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\융합_1기_수행미션및프로젝트_2025_6_23~2026_1_23\1_C#키오스크\22_Kiosk_강건우\프로젝트\PC_ROOM\People_DB.txt";
            List<string> newLines = new List<string>();
            bool checking = false;

            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] parts = line.Split(',');

                if (parts.Length == 6)
                {
                    if (parts[0] == tbID.Text.Trim() && parts[1] == tbPS.Text.Trim() && parts[3] == tbCode.Text.Trim())
                    {
                        if (tbNewPS.Text == tbCheckNewPS.Text)
                        {
                            checking = true;
                            
                            newLines.Add($"{parts[0]},{tbNewPS.Text},{parts[2]},{parts[3]},{parts[4]}");
                        }
                        else
                        {
                            MessageBox.Show("새 비밀번호가 일치하지 않습니다.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        newLines.Add(line); 
                    }
                }
            }

            if (checking)
            {
                File.WriteAllLines(filePath, newLines);
                MessageBox.Show("비밀번호 수정이 완료되었습니다");
                this.Close();
            }
            else
            {
                MessageBox.Show("유저정보가 일치하지 않습니다.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                tbNewPS.UseSystemPasswordChar = false;
            }
            else
                tbNewPS.UseSystemPasswordChar = true;
        }

        private void FormAccount_Load(object sender, EventArgs e)
        {
            tbNewPS.UseSystemPasswordChar = true;
        }
    }
}

