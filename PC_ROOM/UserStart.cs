using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static System.Net.WebRequestMethods;
namespace PC_ROOM
{
    public partial class UserStart : Form
    {
        
        public UserStart()
        {

            InitializeComponent();
            
            
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;

            PictureBox gifBackground = new PictureBox();
            gifBackground.Dock = DockStyle.Fill;
            gifBackground.Image = Image.FromFile("K:\\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\\융합_1기_수행미션및프로젝트_2025_6_23~2026_1_23\\1_C#키오스크\\22_Kiosk_강건우\\프로젝트\\게임\\c-o-animated-sion-ezgif.com-video-to-gif-converter.gif");
            gifBackground.SizeMode = PictureBoxSizeMode.StretchImage;

            this.Controls.Add(gifBackground);

            gifBackground.SendToBack();


            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;

                    btn.MouseEnter += Button_MouseEnter;
                    btn.MouseLeave += Button_MouseLeave;
                }
            }


        }



        private void UserStart_Load(object sender, EventArgs e)
        {
            timer1.Start();
            label1.Text = Form1.UserName + "님 환영합니다";
            remainingTime = int.Parse(Form1.UserTime);
            lbLeftTime.Text = remainingTime.ToString();

        }
        public static int remainingTime;
        private void timer1_Tick(object sender, EventArgs e)
        {

            if (remainingTime > 0)
            {
                remainingTime--;
                lbLeftTime.Text = remainingTime.ToString();
            }
            else
            {
                timer1.Stop();
                MessageBox.Show("잔여시간이 없습니다.\n컴퓨터를 종료합니다", "잔여시간 부족");
                FormBuy formBuy = new FormBuy();
                
                this.Close();
                Form1.Instance.Show();
                formBuy.ShowDialog();


            }



            
        }

            

        private void btnOrderFood_Click(object sender, EventArgs e)
        {
            FormOrderFood formOrderFood = new FormOrderFood();
            formOrderFood.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            startInfo.Arguments = "https://www.youtube.com/?app=desktop&hl=ko&gl=KR";
            Process.Start(startInfo);
        }
        ProcessStartInfo startInfo = new ProcessStartInfo("C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe");
        private void btnBattleGround_Click(object sender, EventArgs e)
        {
            ProcessStartInfo LOL = new ProcessStartInfo(@"K:\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\융합_1기_수행미션및프로젝트_2025_6_23~2026_1_23\1_C#키오스크\22_Kiosk_강건우\프로젝트\게임\Riot Games\Riot Client\RiotClientServices.exe");
            Process.Start(LOL);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            startInfo.Arguments = "https://www.pubg.com/ko/events/pubgxaespa";
            Process.Start(startInfo);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            startInfo.Arguments = "https://overwatch.blizzard.com/ko-kr/";
            Process.Start(startInfo);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            startInfo.Arguments = "https://www.fortnite.com/?lang=ko";
            Process.Start(startInfo);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            startInfo.Arguments = "https://gostop.pmang.com/newmatgo";
            Process.Start(startInfo);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            startInfo.Arguments = "https://fconline.nexon.com/main/index";
            Process.Start(startInfo);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ProcessStartInfo Steam = new ProcessStartInfo("F:\\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\\융합_1기_수행미션및프로젝트\\강건우\\프로젝트\\게임\\Steam\\새 폴더\\Steam.exe\"");
            Process.Start(Steam);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ProcessStartInfo Crom = new ProcessStartInfo("C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe");
            Process.Start(Crom);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            ProcessStartInfo Kakao = new ProcessStartInfo(@"K:\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\융합_1기_수행미션및프로젝트_2025_6_23~2026_1_23\1_C#키오스크\22_Kiosk_강건우\프로젝트\게임\Kakao\KakaoTalk\KakaoTalk.exe");
            Process.Start(Kakao);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;
            string encodedText = WebUtility.UrlEncode(text);
            startInfo.Arguments = "https://www.google.com/search?q=" + encodedText + "&sca_esv=69b583eab287adc9&source=hp&ei=dIWJaNThK4zi1e8PlM-BqQw&iflsig=AOw8s4IAAAAAaImThEn4I01sz9uTZIjv7Re-VWHXbC6B&ved=0ahUKEwjU64DFxuOOAxUMcfUHHZRnIMUQ4dUDCA8&uact=5&oq=%EC%A7%80%ED%94%BC%ED%8B%B0&gs_lp=Egdnd3Mtd2l6Ignsp4DtlLzti7AyChAAGIAEGEMYigUyCBAAGIAEGLEDMgUQABiABDIKEAAYgAQYQxiKBTIKEAAYgAQYQxiKBTIFEAAYgAQyChAAGIAEGEMYigUyBRAAGIAEMgUQABiABDIFEAAYgARIwBVQkwRYlxRwBXgAkAEDmAH8AaAB-gqqAQUwLjcuMbgBA8gBAPgBAZgCB6AC0gWoAgDCAhEQLhiABBixAxjRAxiDARjHAcICCxAAGIAEGLEDGIMBwgINEC4YgAQY0QMYxwEYCsICBBAAGAPCAggQLhiABBixA8ICBRAuGIAEwgIOEC4YgAQYsQMYgwEY1ALCAg4QLhiABBixAxjRAxjHAcICCxAuGIAEGLEDGIMBwgIEEC4YA5gDAfEFGxKQf9aqV6aSBwMzLjSgB4U_sgcDMC40uAe6BcIHBzAuMi4xLjTIByw&sclient=gws-wiz";
            Process.Start(startInfo);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Process.Start("control", "main.cpl");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Process.Start("control", "mmsys.cpl");
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Process.Start("sndvol");
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Process.Start("explorer.exe", "shell:MyComputerFolder");
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Process.Start("explorer.exe", "shell:ControlPanelFolder");
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.ShowDialog();
        }

        private void btnBattleGround_MouseEnter(object sender, EventArgs e)
        {

        }

        private void btnBattleGround_MouseLeave(object sender, EventArgs e)
        {

        }
        private void Button_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.FlatAppearance.BorderSize = 4;
                btn.FlatAppearance.BorderColor = Color.Gold;
                btn.BackColor = Color.LightYellow;
                btn.ForeColor = Color.Red;
                btn.Cursor = Cursors.Hand;
            }
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = SystemColors.Control;
                btn.ForeColor = SystemColors.ControlText;
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            ProcessStartInfo shutdownInfo = new ProcessStartInfo();
            shutdownInfo.FileName = "cmd.exe";
            shutdownInfo.Arguments = "/c shutdown /s /t 0";
            shutdownInfo.CreateNoWindow = true;
            shutdownInfo.UseShellExecute = false;

            try
            {
                Process.Start(shutdownInfo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("종료 실패: " + ex.Message);
            }
        }
    }

}
