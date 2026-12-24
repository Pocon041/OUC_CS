using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class form_Welcome : Form
    {
        public form_Welcome()
        {
            InitializeComponent();
        }

        private void btn_OK_Click(object sender, EventArgs e)
        {
            string s;
            s = txt_Name.Text;
            if (rdo_male.Checked) { MessageBox.Show("欢迎您，" + s + "先生!", "欢迎界面"); }
            else if (rdo_famale.Checked) { MessageBox.Show("欢迎您，" + s + "女士!", "欢迎界面"); }
            else { MessageBox.Show("欢迎您，" + s + "!", "欢迎界面"); }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void rdo_male_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void radio_famale_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
