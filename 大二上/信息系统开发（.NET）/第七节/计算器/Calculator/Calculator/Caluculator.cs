using System.Text.RegularExpressions;

namespace Calculator
{
    public partial class Caluculator : Form
    {
        public enum CalcuType
        {
            None,
            Addition,
            Substraction,
            Multiplication,
            Division,
            Mod
        }

        private bool _IsFirst = true;    //判断是否是输入得第一个数字
        private bool _IsVisible = false;
        private CalcuType calcuType = CalcuType.None;
        private double num1;
        private double num2;
        private string record = "";

        public Caluculator()
        {
            InitializeComponent();
        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void Caluculator_Load(object sender, EventArgs e)
        {
            btn0.Click += new EventHandler(btnVal_Click);
            btn1.Click += new EventHandler(btnVal_Click);
            btn2.Click += new EventHandler(btnVal_Click);
            btn3.Click += new EventHandler(btnVal_Click);
            btn4.Click += new EventHandler(btnVal_Click);
            btn5.Click += new EventHandler(btnVal_Click);
            btn6.Click += new EventHandler(btnVal_Click);   
            btn7.Click += new EventHandler(btnVal_Click);
            btn8.Click += new EventHandler(btnVal_Click);
            btn9.Click += new EventHandler(btnVal_Click);
        }

        private void btnVal_Click(object sender, EventArgs e)
        {
            string number = this.txtOutput.Text;
            Button btn = (Button)sender;
            if (_IsFirst)
            {
                
                if (number == "0")
                {
                    number = btn.Text;
                }
                else
                {
                    number += btn.Text;
                }
            }
            else
            {
                _IsFirst = true;
                txtOutput.Text = btn.Text;
            }
            txtOutput.Text = number;
        }

        private void btnDoc_Click(object sender, EventArgs e)
        {
            if (txtOutput.Text.Contains("."))
            {
                return;
            }
            else
            {
                txtOutput.Text += ".";
            }
        }

        private void btnNeg_Click(object sender, EventArgs e)
        {
            if (txtOutput.Text.StartsWith("-"))
            {
                txtOutput.Text = txtOutput.Text.Substring(1);
            }
            else
            {
                if (txtOutput.Text.Equals("0"))
                {
                    return;
                }
                txtOutput.Text = "-" + txtOutput.Text;
            }
        }

        private void BtnEqual_Click(object sender, EventArgs e)
        {
            num2 = Convert.ToDouble(txtOutput.Text);
            num1 = Convert.ToDouble(txtInput.Text.ToString());
            txtInput.Text = "";
            record += (" " + txtOutput.Text);
            switch (calcuType)
            {
                case CalcuType.Addition:
                    txtOutput.Text = (num1 + num2).ToString();
                    break;
                case CalcuType.Substraction:
                    txtOutput.Text = (num1 - num2).ToString();
                    break;
                case CalcuType.Division:
                    txtOutput.Text = (num1 / num2).ToString();
                    break;
                case CalcuType.Multiplication:
                    txtOutput.Text = (num1 * num2).ToString();
                    break;
                case CalcuType.Mod:
                    txtOutput.Text = ((int)num1 % (int)num2).ToString();
                    break;
                default:
                    break;
            }
            record += ("= " + txtOutput.Text);
            //textbox1.Text += record + "\r\n";
            record = "";
            _IsFirst = false;
        }

        private bool IsNumber(string value)
        {
            return Regex.IsMatch(value, @"^-?[0-9]*[.]?[0-9]*$");
        }

        private void btnSquareRoot_Click(object sender, EventArgs e)
        {
            if (IsNumber(txtInput.Text)) 
            {
                double num = Convert.ToDouble(txtInput.Text);
                if(num >= 0)
                {
                    txtOutput.Text=Math.Sqrt(num).ToString();
                }
                else
                {
                    txtInput.Text = "";
                    txtOutput.Text = "无效输入";
                }
            }
            else
            {
                txtOutput.Text = "无效输入";
            }
        }
    }
}
