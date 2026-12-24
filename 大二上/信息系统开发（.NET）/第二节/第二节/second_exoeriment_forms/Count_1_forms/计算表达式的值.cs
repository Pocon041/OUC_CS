using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NCalc; // 引入 NCalc 命名空间

namespace Count_1_forms
{
	public partial class 输出表达式的值 : Form
	{
		public 输出表达式的值()
		{
			InitializeComponent();
		}

		private void txtExpression_TextChanged(object sender, EventArgs e)
		{

		}

		private void btnCalculate_Click(object sender, EventArgs e)
		{
			int.TryParse(txtM.Text, out int a);
			int.TryParse(txtM.Text, out int b);
			int.TryParse(txtM.Text, out int c);
			int.TryParse(txtM.Text, out int m);
			int.TryParse(txtM.Text, out int n);
			string expression = txtExpression.Text;
			if (expression.Contains("m--"))
			{
				expression = expression.Replace("m--", "(m)");
				m = m - 1;
			}
            if (expression.Contains("--m"))
            {
                expression = expression.Replace("--m", "(m-1)");
            }
            if (expression.Contains("m++"))
            {
                expression = expression.Replace("m++", "(m)");
                m = m + 1;
            }
            if (expression.Contains("++m"))
            {
                expression = expression.Replace("++m", "(m+1)");
            }

            if (expression.Contains("n--"))
            {
                expression = expression.Replace("n--", "(n)");
                n = n - 1;
            }
            if (expression.Contains("--n"))
            {
                expression = expression.Replace("--n", "(n-1)");
            }
            if (expression.Contains("n++"))
            {
                expression = expression.Replace("n++", "(n)");
                n = n + 1;
            }
            if (expression.Contains("++n"))
            {
                expression = expression.Replace("++n", "(n+1)");
            }

            if (expression.Contains("a--"))
            {
                expression = expression.Replace("a--", "(a)");
                a = a - 1;
            }
            if (expression.Contains("--a"))
            {
                expression = expression.Replace("--a", "(a-1)");
            }
            if (expression.Contains("a++"))
            {
                expression = expression.Replace("a++", "(a)");
                a = a + 1;
            }
            if (expression.Contains("++a"))
            {
                expression = expression.Replace("++a", "(a+1)");
            }

            if (expression.Contains("b--"))
            {
                expression = expression.Replace("b--", "(b)");
                b = b - 1;
            }
            if (expression.Contains("--b"))
            {
                expression = expression.Replace("--b", "(b-1)");
            }
            if (expression.Contains("b++"))
            {
                expression = expression.Replace("b++", "(b)");
                b = b + 1;
            }
            if (expression.Contains("++b"))
            {
                expression = expression.Replace("++b", "(b+1)");
            }

            if (expression.Contains("c--"))
            {
                expression = expression.Replace("c--", "(c)");
                c = c - 1;
            }
            if (expression.Contains("--c"))
            {
                expression = expression.Replace("--c", "(c-1)");
            }
            if (expression.Contains("c++"))
            {
                expression = expression.Replace("c++", "(c)");
                c = c + 1;
            }
            if (expression.Contains("++c"))
            {
                expression = expression.Replace("++c", "(c+1)");
            }

            // 创建 NCalc 表达式
            if (string.IsNullOrEmpty(txtExpression.Text)) { MessageBox.Show("表达式为空！"); return; }
            Expression e1 = new Expression(expression);
			e1.Parameters["m"] = m;
			e1.Parameters["n"] = n;
            e1.Parameters["a"] = a;
            e1.Parameters["b"] = b;
            e1.Parameters["c"] = c;

            try
			{
				// 计算表达式的值
				var result = e1.Evaluate();
				txtResult.Text = $"{result}";

                txtM.Text=m.ToString();
                txtN.Text=n.ToString();
                txtA.Text=a.ToString();
                txtB.Text=b.ToString();
                txtC.Text=c.ToString();
			}
			catch (Exception ex)
			{
				txtResult.Text = $"错误:{ex.Message}";
			}
		}
    }
}
