using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
	public partial class formLogin : Form
	{
		public formLogin()
		{
			InitializeComponent();
			picInvisible.Hide();
		}

		private void label1_Click(object sender, EventArgs e)
		{

		}

		private void btnVisible_Click(object sender, EventArgs e)
		{
			txtPassWord.UseSystemPasswordChar = false;
		}
		
		private void btnLogin_Click(object sender, EventArgs e)
		{
			if (txtPassWord.Text == "" ) 
			{
				errorProvider1.SetError(txtPassWord, "密码不能为空");
			}
			else if(txtUserName.Text == "")
			{
				errorProvider1.SetError(txtUserName, "用户名不能为空"); 
			}
			else 
			{
				errorProvider1.Clear();
                this.Hide();
                Home home = new Home();
                home.Show();
            }
			
		}

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            txtPassWord.UseSystemPasswordChar = false;
			picVisible.Hide();
			picInvisible.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
			txtPassWord.UseSystemPasswordChar = true;
			picInvisible.Hide();
			picVisible.Show();
        }
    }
}
