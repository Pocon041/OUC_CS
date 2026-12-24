using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Experiment_Form
{
    public partial class Factorial : Form
    {
        public Factorial()
        {
            InitializeComponent();
        }

        private void Factorial_Load(object sender, EventArgs e)
        {

        }

        public static int Fact(int n)
        {
            if (n == 0) return 1;
            else return (n*Fact(n-1));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n;
            if(int.TryParse(txtNum.Text,out n)&&n>=0)
            {
                lblFactNum.Text = Convert.ToString(Fact(n));
            }
            else
            {
                MessageBox.Show("请输入有效正整数！");
            }
        }

        private void lblNum_Click(object sender, EventArgs e)
        {

        }

        private void lblFact_Click(object sender, EventArgs e)
        {

        }
    }
}
