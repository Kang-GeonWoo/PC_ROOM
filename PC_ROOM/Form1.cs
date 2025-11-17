using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace PC_ROOM
{
    public partial class Form1 : Form
    {
        public static Form1 Instance;
        public Form1()
        {
            InitializeComponent();
            Instance = this;
        }
        UserStart userStart = new UserStart();
        int IDCount = 0;
        int PsCount = 0;
        int warningcount = 0;
        public static string UserID;
        public static string UserName;
        public static string UserTime;
        private void btnJoin_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string filePath = @"K:\1_프로젝트_C#_C++_OpenCV_라즈베리파이_최종프로젝포함\융합_1기_수행미션및프로젝트_2025_6_23~2026_1_23\1_C#키오스크\22_Kiosk_강건우\프로젝트\PC_ROOM\People_DB.txt";
            List<string> newLines = new List<string>();
            bool found = false;

            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] parts = line.Split(',');

                if (parts.Length == 5)
                {
                    if (parts[0].Trim() == tbID.Text.Trim())
                    {
                        if (parts[1] == tbPassWord.Text)
                        {
                            // 로그인 성공
                            UserID = parts[0];
                            UserName = parts[2];
                            UserTime = parts[4];
                            MessageBox.Show(parts[2] + "님 환영합니다");
                            PsCount = 0;
                            userStart.Show();
                            this.Hide(); // 또는 this.Close();

                            found = true;
                            break;
                        }
                        else
                        {
                            PsCount++;
                            found = true;
                            break;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("보호조치된 계정입니다. 계정을 다시 활성화해주세요.");
                    return;
                }
            }

            if (!found)
            {
                MessageBox.Show("등록되지 않은 회원입니다", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (PsCount > 0)
            {
                MessageBox.Show("비밀번호가 틀렸습니다", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                warningcount++;

                if (warningcount >= 5)
                {
                    MessageBox.Show("비밀번호를 5회 틀렸습니다.\n계정이 보호조치됩니다.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    foreach (string line in File.ReadAllLines(filePath))
                    {
                        string[] parts = line.Split(',');

                        if (parts[0] == tbID.Text)
                        {
                            string modifiedLine = line + ",@@@";
                            newLines.Add(modifiedLine);
                        }
                        else
                        {
                            newLines.Add(line);
                        }
                    }

                    File.WriteAllLines(filePath, newLines);
                    warningcount = 0;

                }
            }






        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            FormAccount faccount = new FormAccount();
            faccount.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormBuy formBuy = new FormBuy();
            formBuy.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PsCount = 0;
        }
    }
}
