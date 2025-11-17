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
    public partial class FormOrderFood : Form
    {
        public FormOrderFood()
        {
            InitializeComponent();
        }

        private void tabPage5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        
        private void FormOrderFood_Load(object sender, EventArgs e)
        {
            UserStart.remainingTime = int.Parse(Form1.UserTime);
            lbLeftTime.Text = UserStart.remainingTime.ToString();
            
        }
        string Order;
        int Price = 0;
        private void button2_Click(object sender, EventArgs e)
        {

            Order += label19.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label12.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Order += label20.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label11.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Order += label23.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label9.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Order += label24.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label10.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Order += label22.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label8.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Order += label21.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label7.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            Order += label18.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label1.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Order += label17.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label2.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Order += label16.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label3.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Order += label15.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label4.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Order += label14.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label5.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Order += label13.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label6.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Order += label31.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label30.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Order += label32.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label29.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Order += label35.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label27.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Order += label36.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label28.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Order += label34.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label26.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Order += label33.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label25.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button20_Click(object sender, EventArgs e)
        {
            Order += label43.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label42.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button23_Click(object sender, EventArgs e)
        {
            Order += label44.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label41.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button24_Click(object sender, EventArgs e)
        {
            Order += label47.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label39.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button22_Click(object sender, EventArgs e)
        {
            Order += label48.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label40.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button21_Click(object sender, EventArgs e)
        {
            Order += label46.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label38.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            Order += label45.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label37.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button26_Click(object sender, EventArgs e)
        {
            Order += label55.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label54.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button29_Click(object sender, EventArgs e)
        {
            Order += label56.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label53.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button30_Click(object sender, EventArgs e)
        {
            Order += label59.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label51.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button28_Click(object sender, EventArgs e)
        {
            Order += label60.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label52.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button27_Click(object sender, EventArgs e)
        {
            Order += label58.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label50.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button25_Click(object sender, EventArgs e)
        {
            Order += label57.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label49.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button32_Click(object sender, EventArgs e)
        {
            Order += label67.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label66.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button35_Click(object sender, EventArgs e)
        {
            Order += label68.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label65.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button36_Click(object sender, EventArgs e)
        {
            Order += label71.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label63.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button34_Click(object sender, EventArgs e)
        {
            Order += label72.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label64.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button33_Click(object sender, EventArgs e)
        {
            Order += label70.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label62.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button31_Click(object sender, EventArgs e)
        {
            Order += label69.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label61.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button38_Click(object sender, EventArgs e)
        {
            Order += label79.Text + ", ";
            lbOrder.Text = Order;
            Price += int.Parse(label78.Text);
            lbPrice.Text = Price.ToString();
        }

        private void button37_Click(object sender, EventArgs e)
        {
            if (UserStart.remainingTime >= Price)
            {


                UserStart.remainingTime -=Price;
                MessageBox.Show(Order + "주문되었습니다.\n 결제금액: " + Price + "\n남은시간: " + UserStart.remainingTime.ToString());
                lbLeftTime.Text = UserStart.remainingTime.ToString();
                this.Close();
            }
            else
                MessageBox.Show("금액이 부족합니다");
        }

        private void button39_Click(object sender, EventArgs e)
        {
            Price = 0;
            Order = "";
            lbOrder.Text = "";
            lbPrice.Text = "";
        }
    }
}
