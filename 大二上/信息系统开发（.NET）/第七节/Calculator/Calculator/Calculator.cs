namespace Calculator
{
	public partial class Calculator : Form
	{
		static public class StartCalculator
		{
            //栈外优先级
            public static int icp(char ch)
            {
                switch (ch)
                {
                    case '#':
                        return 0;
                    case '(':
                        return 10;
                    case '+':
                    case '-':
                        return 2;
                    case '*':
                    case '/':
                    case '%':
                        return 4;
                    case '√':
                    case 't':
                    case 's':
                    case 'c':
                    case 'L':
                    case '^':
                        return 8;
                    case ')':
                        return 1;
                }
                return -1;
            }

            //栈内优先级
            public static int isp(char ch)
            {
                switch (ch)
                {
                    case '#':
                        return 0;
                    case '(':
                        return 1;
                    case '+':
                    case '-':
                        return 3;
                    case '*':
                    case '/':
                    case '%':
                        return 5;
                    case '√':
                    case 't':
                    case 's':
                    case 'c':
                    case 'L':
                    case '^':
                        return 9;
                    case ')':
                        return 10;
                }
                return -1;
            }
            //判断操作符
            public static bool isOperator(char op)
            {
                switch (op)
                {
                    case '+':
                    case '-':
                    case '*':
                    case '/':
                    case '%':
                    case '(':
                    case ')':
                    case '√':
                    case 't':
                    case 's':
                    case 'c':
                    case 'L':
                    case '^':
                        return true;
                    default:
                        return false;
                }
            }
            //中缀转后缀
            public static void postfix(string e, char[] post)
            {
                int i = 0;
                int j = 0;
                Stack<char> st = new Stack<char>();
                st.Push('#');
                while (e[i] != '#')
                {
                    if ((e[i] >= '0' && e[i] <= '9') || e[i] == '.')
                    {
                        post[j++] = e[i];
                    }
                    else if (isOperator(e[i]))
                    {
                        post[j++] = ' ';
                        while (isp(st.Peek()) > icp(e[i]))
                        {
                            post[j++] = st.Pop();
                        }
                        if (isp(st.Peek()) == icp(e[i]))
                        {
                            st.Pop();
                        }
                        else
                        {
                            st.Push(e[i]);
                        }
                    }
                    i++;
                }
                while (!st.Count().Equals(0))
                {
                    post[j++] = st.Pop();
                }
            }
            //获取数字
            public static double readNumber(char[] str, ref int i)
            {
                double x = 0.0;
                int k = 0;
                while (str[i] >= '0' && str[i] <= '9')
                {
                    x = x * 10 + (str[i] - '0');
                    i++;
                }
                if (str[i] == '.')
                {
                    i++;
                    while (str[i] >= '0' && str[i] <= '9')
                    {
                        x = x * 10 + (str[i] - '0');
                        k++;
                        i++;
                    }
                }
                while (k != 0)
                {
                    x /= 10;
                    k--;
                }
                return x;
            }
            //计算
            public static double postfixValue(char[] post)
            {
                Stack<double> num = new Stack<double>();
                int i = 0;
                double x1, x2;

                while (post[i] != '#')
                {
                    if (post[i] >= '0' && post[i] <= '9')
                        num.Push(readNumber(post, ref i));
                    else if (post[i] == ' ')
                        i++;
                    else if (post[i] == '+')
                    {
                        x2 = num.Pop();
                        x1 = num.Pop();
                        num.Push(x1 + x2);
                        i++;
                    }
                    else if (post[i] == '-')
                    {
                        x2 = num.Pop();
                        x1 = num.Pop();
                        num.Push(x1 - x2);
                        i++;
                    }
                    else if (post[i] == '*')
                    {
                        x2 = num.Pop();
                        x1 = num.Pop();
                        num.Push(x1 * x2);
                        i++;
                    }
                    else if (post[i] == '/')
                    {
                        x2 = num.Pop();
                        x1 = num.Pop();
                        try
                        {
                            if (x2 == 0) throw new System.DivideByZeroException();
                            num.Push(x1 / x2);
                        }
                        catch (DivideByZeroException)
                        {
                            MessageBox.Show("被除数不能为0", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return 0;
                        }
                        i++;
                    }
                    else if (post[i] == '%')
                    {
                        x2 = num.Pop();
                        x1 = num.Pop();
                        try
                        {
                            if (x2 == 0) throw new System.DivideByZeroException();
                            num.Push(x1 % x2);
                        }
                        catch (DivideByZeroException e)
                        {
                            MessageBox.Show("被除数不能为0", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        i++;
                    }
                    else if (post[i] == '^')
                    {
                        x2 = num.Pop();
                        x1 = num.Pop();
                        num.Push(Math.Pow(x1, x2));
                        i++;
                    }
                    else if (post[i] == 'L')
                    {
                        x1 = num.Pop();
                        num.Push(Math.Log(x1));
                        i++;
                    }
                    else if (post[i] == 'c')
                    {
                        x1 = num.Pop();
                        num.Push(Math.Cos(x1));
                        i++;
                    }
                    else if (post[i] == 't')
                    {
                        x1 = num.Pop();
                        num.Push(Math.Tan(x1));
                        i++;
                    }
                    else if (post[i] == 's')
                    {
                        x1 = num.Pop();
                        num.Push(Math.Sin(x1));
                        i++;
                    }
                    else if (post[i] == '√')
                    {
                        x1 = num.Pop();
                        try
                        {
                            if (x1 < 0) throw new System.DivideByZeroException();
                            num.Push(Math.Pow(x1, 0.5));
                        }
                        catch (DivideByZeroException)
                        {
                            MessageBox.Show("请输入正数", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return 0;
                        }

                        i++;
                    }
                    else
                    {
                        MessageBox.Show("请仔细检查表达式，如：括号对应等", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return 0;
                    }
                }
                try
                {
                    return num.Peek();
                }
                catch (Exception)
                {
                    MessageBox.Show("请仔细检查表达式，如：括号对应等", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return 0;
                }
            }
        }
		public Calculator()
		{
			InitializeComponent();
		}
		private void button2_Click(object sender, EventArgs e)
		{
		}
		private void button3_Click(object sender, EventArgs e)
		{
		}
		private void button12_Click(object sender, EventArgs e)
		{
		}
		private void btn1_Click(object sender, EventArgs e)
		{
		}
		private void btn0_Click(object sender, EventArgs e)
		{
		}
		private void btn2_Click(object sender, EventArgs e)
		{
		}
		private void btn3_Click(object sender, EventArgs e)
		{
		}
		private void btn4_Click(object sender, EventArgs e)
		{
		}
		private void btn5_Click(object sender, EventArgs e)
		{
		}
		private void btn6_Click(object sender, EventArgs e)
		{
		}
		private void btn8_Click(object sender, EventArgs e)
		{
		}
		private void btn9_Click(object sender, EventArgs e)
		{
		}
		private bool addOP(string str)
		{
			return (str != "+" && str != "-" && str != "*" && str != "/" && str != "%" && str != ".");

		}
		private void btnAdd_Click(object sender, EventArgs e)
		{
		}
		private void btnSub_Click(object sender, EventArgs e)
		{
		}
		private void btnPercent_Click(object sender, EventArgs e)
		{
		}
		private void btnMul_Click(object sender, EventArgs e)
		{
		}
		private void btnSqrt_Click(object sender, EventArgs e)
		{
		}
		private void btnDiv_Click(object sender, EventArgs e)
		{
		}
		private void btnDel_Click(object sender, EventArgs e)
		{
		}
		private void btnDoc_Click(object sender, EventArgs e)
		{
		}
		private void btnBracketLeft_Click(object sender, EventArgs e)
		{
			textInput.Text += "(";
		}
		private void btnBracketRight_Click(object sender, EventArgs e)
		{
			textInput.Text += ")";
		}
		private void btnEqual_Click(object sender, EventArgs e)
		{
		}
		private void btnBottom_Click(object sender, EventArgs e)
		{
		}
		private void btnTan_Click(object sender, EventArgs e)
		{
		}
		private void btnSin_Click(object sender, EventArgs e)
		{
		}
		private void btnCos_Click(object sender, EventArgs e)
		{
		}
		private void btnlnx_Click(object sender, EventArgs e)
		{
		}
		private void btnPow_Click(object sender, EventArgs e)
		{
		}
		private void Form1_Load(object sender, EventArgs e)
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

			btnAdd.Click += new EventHandler(btnOP_Click);
			btnDiv.Click += new EventHandler(btnOP_Click);
			btnMul.Click += new EventHandler(btnOP_Click);
			btnSub.Click += new EventHandler(btnOP_Click);
			btnMod.Click += new EventHandler(btnOP_Click);
			btnDoc.Click += new EventHandler(btnOP_Click);
			btnNeg.Click += new EventHandler(btnOP_Click);
			btnDel.Click += new EventHandler(btnOP_Click);
			btnC.Click += new EventHandler(btnOP_Click);
			btnCE.Click += new EventHandler(btnOP_Click);
			btnSqrt.Click += new EventHandler(btnOP_Click);
			btnBracketLeft.Click += new EventHandler(btnOP_Click);
			btnBracketRight.Click += new EventHandler(btnOP_Click);
			btnEqual.Click += new EventHandler(btnOP_Click);
			btnBottom.Click += new EventHandler(btnOP_Click);
			btnTan.Click += new EventHandler(btnOP_Click);
			btnCos.Click += new EventHandler(btnOP_Click);
			btnSin.Click += new EventHandler(btnOP_Click);
			btnlnx.Click += new EventHandler(btnOP_Click);
			btnPow.Click += new EventHandler(btnOP_Click);
		}

		private void btnOP_Click(object sender, EventArgs e)
		{
			string str = this.textInput.Text.Substring(textInput.Text.Length - 1);
			Button btn = (Button)sender;
			string op = btn.Text;
			switch (op)
			{
				case "+":
				case "-":
				case "*":
				case "/":
				case "%":
					if (addOP(str))
					{
						textInput.Text += op;
					}
					break;
				case ".":
					if (textInput.Text.Length == 0)
					{
						textInput.Text += "0.";
					}
					if (textInput.Text.Length > 0)
					{
						if (addOP(str))
						{
							textInput.Text += ".";
						}
						else
						{
							textInput.Text += "0.";
						}
					}
					break;
				case "NEG":
					double num;
					if (double.TryParse(this.textInput.Text, out num))
					{
						num = -num;
						textInput.Text = num.ToString();
					}
					else
					{
						MessageBox.Show("当前表达式不为一个数字，无法取反!");
					}
					break;
				case "DEL":
					if (textInput.Text.Length > 0)
						textInput.Text = textInput.Text.Substring(0, textInput.Text.Length - 1);
					break;
				case "C":
                    textAns.Text = "";
                    textInput.Text = "0";
					lblHistory.Text = "";
					break;
                case "CE":
					textAns.Text = "";
					textInput.Text = "0";
					break;
				case "√":
					if (textInput.Text.Length == 0)
						textInput.Text += "√";
					if (textInput.Text.Length > 0)
					{
						if (str != "√")
							textInput.Text += "√";
					}
					break;
				case "(":
					textInput.Text += "(";
					break;
				case ")":
					textInput.Text += ")";
					break;
				case "=":
					//StartCalculator mycalculator = new StartCalculator();
					char[] post = new char[100];
					if (textInput.Text.Length > 0)
					{
						if (str == "+" || str == "-" || str == "*" || str == "/" || str == "(" || str == "%" || str == "√" || str == "t" || str == "s" || str == "c" || str == "L" || str == "^")
							textInput.Text = textInput.Text.Substring(0, textInput.Text.Length - 1);
					}
					string s = textInput.Text;
					StartCalculator.postfix(s + '#', post);
					textAns.Text = StartCalculator.postfixValue(post).ToString();
					lblHistory.Text += this.textInput.Text + "=" + textAns.Text + "\n"; 
					break;
				case "1/X":
					textInput.Text += "1/";
					break;
				case "tan":
					textInput.Text += "t";
					break;
				case "sin":
					textInput.Text += "s";
					break;
				case "cos":
					textInput.Text += "c";
					break;
				case "lnx":
					textInput.Text += "L";
					break;
				case "^":
					textInput.Text += "^";
					break;
			}
		}

		private bool _IsFirst = true;    //判断是否是输入得第一个数字

		private void btnVal_Click(object sender, EventArgs e)
		{
			string number = this.textInput.Text;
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
				textInput.Text = btn.Text;
			}
			textInput.Text = number;
		}

		private void btnNeg_Click(object sender, EventArgs e)
		{

		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (this.Size.Width < 1387)
			{
                this.Size = new Size(1387, 1057);
				button1.Text = "Contract";
            }
			else
			{
                this.Size = new Size(870, 1057);
                button1.Text = "Expand";
            }
			
		}
	}
}