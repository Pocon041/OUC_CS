using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enum_serial
{
    public partial class 输出枚举体序号 : Form
    {
        public 输出枚举体序号()
        {
            InitializeComponent();
        }

        private void 输出枚举体序号_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "a")
            {
                txtSerial.Text = "101";
            }
            else if (txtName.Text == "b")
            {
                txtSerial.Text = "102";
            }
            else if (txtName.Text == "c")
            {
                txtSerial.Text = "207";
            }
            else if (txtName.Text == "d")
            {
                txtSerial.Text = "208";
            }
            else if (txtName.Text == "e")
            {
                txtSerial.Text = "209";
            }
            else if (txtName.Text == "f")
            {
                txtSerial.Text = "210";
            }
            else if (txtName.Text == "g") { txtSerial.Text = "211"; }
            else { MessageBox.Show("请输入有效的半径值。", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }
    }
}
