using MySql.Data.MySqlClient;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Bookmanager
{
	public partial class FRegis : UIForm
	{
		public FRegis()
		{
			InitializeComponent();
		}
		MySqlConnection conn = new MySqlConnection();
		MySqlCommand comm = new MySqlCommand();
		MySqlDataReader dr;
		private void uiLabel2_Click(object sender, EventArgs e)
		{

		}

		private void uiButton1_Click(object sender, EventArgs e)
		{

			try
			{
				string uname = txtUsername.Text.ToString();
				string nickname = txtNickname.Text.ToString();
				string pwd = txtPasswd.Text.ToString();
				string pwdconf = txtPasswdConf.Text.ToString();
				if (pwd != pwdconf)
				{
					//MessageBox.Show("两次输入的密码不一致");
					lbltips.Text = "两次输入的密码不一致";

                    return;
				}
				//注册前先在数据库中查找有没有值
				comm.CommandText = "select * from users where username = " + "'" + uname + "';";
				dr = comm.ExecuteReader();
				if (dr.HasRows)
				{
					lbltips.Text = "该账号已注册";
					dr.Close();
				}
				else
				{
					dr.Close();     //不关闭下面的dr会出错
					comm.CommandText = $"insert into users (username,passwd,nickname) values ('{uname}','{pwd}','{nickname}')";
					dr = comm.ExecuteReader();
					MessageBox.Show("注册成功，前去登录！", "提示", MessageBoxButtons.OK);
					FLogin frmlogin = new FLogin();
					frmlogin.Show();
					this.Hide();
					dr.Close();
				}
			}
			catch(Exception ex) { MessageBox.Show(ex.Message); }
		}

		private void FRegis_Load(object sender, EventArgs e)
		{
			try
			{
				conn.ConnectionString = "Database=library;Data Source=localhost;User Id=root;Password=REPLACE_LOCALLY";
				conn.Open();
				comm.Connection = conn;
				//MessageBox.Show("数据库连接成功！");
			}
			catch (Exception ex)
			{
				MessageBox.Show("数据库连接失败！" + ex.Message);
			}
		}

		private void uiButton2_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("确认退出吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
			{
				Environment.Exit(0); //用this.close不能退出，进程还在，用 Application.Exit();会点击退出多次，才能退出。
			}
			else
			{
				return;
			}
		}
	}
}
