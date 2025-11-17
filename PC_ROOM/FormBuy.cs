using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;



namespace PC_ROOM
{
    public partial class FormBuy : Form
    {
        string filePath = @"K:\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\융합_1기_수행미션및프로젝트_2025_6_23~2026_1_23\1_C#키오스크\22_Kiosk_강건우\프로젝트\PC_ROOM\People_DB.txt";
        List<string> newLines = new List<string>();
        private void buytime(int time)
        {
            newLines.Clear();

            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] parts = line.Trim().Split(',');

                if (parts.Length >= 5 && parts[0] == tbID.Text)
                {

                    int oldTime = int.Parse(parts[4]);
                    int newTime = oldTime + time;


                    string modifiedLine = $"{parts[0]},{parts[1]},{parts[2]},{parts[3]},{newTime}";
                    newLines.Add(modifiedLine);
                }
                else
                {

                    newLines.Add(line);
                }
            }


            File.WriteAllLines(filePath, newLines);
        }

        public FormBuy()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            try
            {


                if (int.Parse(lbMoney.Text) >= 500)
                {
                    buytime(60);
                    MessageBox.Show("1시간 상품권 구매가 완료되었습니다.");
                    lbMoney.Text = (int.Parse(lbMoney.Text) - 500).ToString();
                    foreach (string line in File.ReadAllLines(@"K:\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\융합_1기_수행미션및프로젝트_2025_6_23~2026_1_23\1_C#키오스크\22_Kiosk_강건우\프로젝트\PC_ROOM\People_DB.txt"))
                    {
                        string[] parts = line.Split(',');

                        if (parts[0] == tbID.Text)
                            lbLeftTime.Text = parts[4];
                    }
                }
                else
                    MessageBox.Show("돈이 부족합니다");
            }
            catch (Exception ex)
            {
                MessageBox.Show("올바른 정보로 입력하세요");
            }



        }

        private void btn2_Click(object sender, EventArgs e)
        {
            try
            {


                if (int.Parse(lbMoney.Text) >= 1000)
                {
                    buytime(120);
                    MessageBox.Show("2시간 상품권 구매가 완료되었습니다.");
                    lbMoney.Text = (int.Parse(lbMoney.Text) - 1000).ToString();
                    foreach (string line in File.ReadAllLines(@"K:\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\융합_1기_수행미션및프로젝트_2025_6_23~2026_1_23\1_C#키오스크\22_Kiosk_강건우\프로젝트\PC_ROOM\People_DB.txt"))
                    {
                        string[] parts = line.Split(',');

                        if (parts[0] == tbID.Text)
                            lbLeftTime.Text = parts[4];
                    }
                }
                else
                    MessageBox.Show("돈이 부족합니다");
            }
            catch (Exception ex)
            {
                MessageBox.Show("올바른 정보로 입력하세요");
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.Parse(lbMoney.Text) >= 1500)
                {
                    buytime(180);
                    MessageBox.Show("3시간 상품권 구매가 완료되었습니다.");
                    lbMoney.Text = (int.Parse(lbMoney.Text) - 1500).ToString();
                    foreach (string line in File.ReadAllLines(@"K:\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\융합_1기_수행미션및프로젝트_2025_6_23~2026_1_23\1_C#키오스크\22_Kiosk_강건우\프로젝트\PC_ROOM\People_DB.txt"))
                    {
                        string[] parts = line.Split(',');

                        if (parts[0] == tbID.Text)
                            lbLeftTime.Text = parts[4];
                    }
                }
                else
                    MessageBox.Show("돈이 부족합니다");
            }
            catch (Exception ex)
            {
                MessageBox.Show("올바른 정보로 입력하세요요");
            }
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.Parse(lbMoney.Text) >= 2000)
                {
                    buytime(300);
                    MessageBox.Show("5시간 상품권 구매가 완료되었습니다.");
                    lbMoney.Text = (int.Parse(lbMoney.Text) - 2000).ToString();
                    foreach (string line in File.ReadAllLines(@"K:\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\융합_1기_수행미션및프로젝트_2025_6_23~2026_1_23\1_C#키오스크\22_Kiosk_강건우\프로젝트\PC_ROOM\People_DB.txt"))
                    {
                        string[] parts = line.Split(',');

                        if (parts[0] == tbID.Text)
                            lbLeftTime.Text = parts[4];
                    }
                }
                else
                    MessageBox.Show("돈이 부족합니다");
            }
            catch (Exception ex)
            {
                MessageBox.Show("올바른 정보로 입력하세요");
            }
        }

        private void btn10_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.Parse(lbMoney.Text) >= 3500)
                {
                    buytime(600);
                    MessageBox.Show("10시간 상품권 구매가 완료되었습니다.");
                    lbMoney.Text = (int.Parse(lbMoney.Text) - 3500).ToString();
                    foreach (string line in File.ReadAllLines(filePath))
                    {
                        string[] parts = line.Split(',');

                        if (parts[0] == tbID.Text)
                            lbLeftTime.Text = parts[4];
                    }
                }
                else
                    MessageBox.Show("돈이 부족합니다");
            }
            catch (Exception ex)
            {
                MessageBox.Show("올바른 정보로 입력하세요");
            }
        }

        private void btn24_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.Parse(lbMoney.Text) >= 5000)
                {
                    buytime(1440);
                    MessageBox.Show("24시간 상품권 구매가 완료되었습니다.");
                    lbMoney.Text = (int.Parse(lbMoney.Text) - 5000).ToString();
                    foreach (string line in File.ReadAllLines(filePath))
                    {
                        string[] parts = line.Split(',');

                        if (parts[0] == tbID.Text)
                            lbLeftTime.Text = parts[4];
                    }
                }
                else
                    MessageBox.Show("돈이 부족합니다");
            }
            catch (Exception ex)
            {
                MessageBox.Show("올바른 정보로 입력하세요");
            }
        }

        private void lbLeftTime_Click(object sender, EventArgs e)
        {

        }
        int mymoney = 0;
        private void btnIntputMoney_Click(object sender, EventArgs e)
        {
            try
            {


                int money = int.Parse(tbMoey.Text);

                mymoney += money;
                lbMoney.Text = mymoney.ToString();
                tbMoey.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("돈을 입력해주세요", "오류");
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void brnChange_Click(object sender, EventArgs e)
        {
            lbChange.Text = lbMoney.Text;
            tbID.Text = "";
            lbMoney.Text = "";
            tbMoey.Text = "";
            lbLeftTime.Text = "";



        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (string line in File.ReadAllLines(@"K:\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\융합_1기_수행미션및프로젝트_2025_6_23~2026_1_23\1_C#키오스크\22_Kiosk_강건우\프로젝트\PC_ROOM\People_DB.txt")) 
            {
                string[] parts = line.Split(',');

                if (parts[0] == tbID.Text)
                    lbLeftTime.Text = parts[4];
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
