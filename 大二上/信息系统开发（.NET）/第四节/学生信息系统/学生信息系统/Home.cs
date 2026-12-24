using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace WindowsFormsApp1
{

	public partial class Home : Form
	{
        public Home()
        {
            InitializeComponent();

            DisableControls();
            chkBasketBall.Checked = true;
            chkDance.Checked = true;
            chkRap.Checked = true;
            chkSing.Checked = true;
            cklIntro.SetItemChecked(1, true);
            ListBoxDrop(lstClass, lstStuClass);
			ListBoxDrop(lstInterestClass, lstStuInterestClass);
        }
        private void DisableControls()
		{
			rdoMale.Enabled = false;
			rdoFemale.Enabled = false;
			chkBasketBall.Enabled = false;
			chkDance.Enabled = false;
			chkRap.Enabled = false;
			chkSing.Enabled = false;
			txtStuName.Enabled = false;
			txtStuHome.Enabled = false;
			txtStuAge.Enabled = false;
			dtpBirthday.Enabled = false;
			btnPicture.Enabled = false;
			cklIntro.Enabled = false;
		}

		private void EnableControls()
		{
			rdoMale.Enabled=true;
			rdoFemale.Enabled=true;
			chkBasketBall.Enabled=true;
			chkDance.Enabled=true;
			chkRap.Enabled=true;
			chkSing.Enabled=true;
			txtStuName.Enabled=true;
			txtStuHome.Enabled=true;
			txtStuAge.Enabled=true;
			dtpBirthday.Enabled=true;
			btnPicture.Enabled=true;
			cklIntro.Enabled=true;
		}
		

		private void ListBoxDrop(params ListBox[] listBoxs)
		{
            foreach (var lst in listBoxs)
            {
                lst.AllowDrop = true;
                lst.MouseDown += new MouseEventHandler(lst_MouseDown);
                lst.DragOver += new DragEventHandler(lst_DragOver);
                lst.DragDrop += new DragEventHandler(lst_DragDrop);
            }
        }


        void lst_DragDrop(object sender, DragEventArgs e)
        {
            ListBox lst = (ListBox)sender;
            if (e.Data.GetDataPresent(DataFormats.StringFormat))
            {
                object item = (object)e.Data.GetData(DataFormats.StringFormat);
                lst.Items.Add(item);
            }
        }

        void lst_DragOver(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.All;
        }

        void lst_MouseDown(object sender, MouseEventArgs e)
        {
            ListBox lst = (ListBox)sender;
            if (lst.Items.Count == 0 || e.Button != MouseButtons.Left || lst.SelectedIndex == -1)
            {
                return;
            }
            int index = lst.SelectedIndex;
            object item = lst.Items[index];
            DragDropEffects dde = DoDragDrop(item, DragDropEffects.All);
            if (dde == DragDropEffects.All)
            {
                lst.Items.RemoveAt(lst.IndexFromPoint(e.X, e.Y));
            }
        }

        private void tabStuInfo_Click(object sender, EventArgs e)
		{

		}

		private void tabPage2_Click(object sender, EventArgs e)
		{

		}

		private void pictureBox1_Click(object sender, EventArgs e)
		{

		}

		private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void cmbMajor_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cmbMajor.SelectedIndex == 0)
			{
				lstClass.Items.Clear();
				lstClass.Items.Add("逻辑电路");
				lstClass.Items.Add("计算机组成原理");
				lstClass.Items.Add("计算机网络");
				lstClass.Items.Add("数据结构与算法");
				lstClass.Items.Add("高级语言程序设计");
			}
			else if (cmbMajor.SelectedIndex == 1) 
			{
				lstClass.Items.Clear();
				lstClass.Items.Add("软件开发先导实践");
				lstClass.Items.Add("计算机工程伦理");
				lstClass.Items.Add("计算机组成原理");
				lstClass.Items.Add("QT软件开发应用");
				lstClass.Items.Add("数据结构与算法");
				lstClass.Items.Add("面向对象的程序设计");
			}
			else if (cmbMajor.SelectedIndex == 2)
			{
				lstClass.Items.Clear();
				lstClass.Items.Add("计算机网络");
				lstClass.Items.Add("数据结构与算法");
				lstClass.Items.Add("计算机组成原理");
				lstClass.Items.Add("网络攻防先导实践");
				lstClass.Items.Add("信息安全数学基础");
			}
			else if(cmbMajor.SelectedIndex == 3)
			{
				lstClass.Items.Clear();
				lstClass.Items.Add("计算机组成原理");
				lstClass.Items.Add("数据结构与算法");
				lstClass.Items.Add("高级语言程序设计");
				lstClass.Items.Add("人工智能先导实践");
			}
			else if(cmbMajor.SelectedIndex == 4)
			{
				lstClass.Items.Clear ();
				lstClass.Items.Add("铁山靠");
                lstClass.Items.Add("霸王别鸡");
				lstClass.Items.Add("贵妃醉酒");
				lstClass.Items.Add("闪电五连鞭");
				lstClass.Items.Add("吉尼太美");
            }
		}

		private void cklIntro_SelectedIndexChanged(object sender, EventArgs e)
		{
			
		}

		private void btnConfirm_Click(object sender, EventArgs e)
		{
			int age;
			if (txtStuAge.Text == "")
			{
				errorNull.SetError(txtStuAge, "年龄不能为空");
			}
			else if (txtStuHome.Text == "")
			{
				errorNull.SetError(txtStuHome, "籍贯不能为空");
			}
			else if (txtStuName.Text == "")
			{
				errorNull.SetError(txtStuName, "姓名不能为空");
			}
			else if (!int.TryParse(txtStuAge.Text, out age))
			{
				errorNull.SetError(txtStuAge, "请输入一个有效整数");
			}
			else if (age < 1 || age > 100)
			{
				errorNull.SetError(txtStuAge, "你是草履虫还是幽灵？");
			}
			else
			{
				errorNull.Clear();
				DisableControls();
			}
		}

		private void textBox4_TextChanged(object sender, EventArgs e)
		{

		}

		private void btnModify_Click(object sender, EventArgs e)
		{
			EnableControls();
		}

		private void btnExit2_Click(object sender, EventArgs e)
		{
			this.Close();
			Application.Exit();
		}

		private void btnExit_Click(object sender, EventArgs e)
		{
			this.Close();
			Application.Exit();
		}

		private void btnConfirm2_Click(object sender, EventArgs e)
		{
			string gender;
			if (rdoFemale.Checked) gender = "女";
			else if (rdoMale.Checked) gender = "男";
			else gender = "未知";
			
			string interest="";
			if (chkSing.Checked) interest += "唱 ";
			if (chkDance.Checked) interest += "跳 ";
			if (chkRap.Checked) interest += "Rap ";
			if (chkBasketBall.Checked) interest += "篮球 ";

			string intro = "";
			foreach (var item in cklIntro.CheckedItems)
			{
				intro += item.ToString()+" ";
			}

			string major = "";
			major=cmbMajor.Text;

			string selectedclass = "";
			foreach (var item in lstStuClass.Items)
			{
				selectedclass += item.ToString() + " ";
			}
			foreach(var item in lstStuInterestClass.Items)
			{
				selectedclass+= item.ToString() + " ";
			}

			MessageBox.Show("姓名：" + txtStuName.Text + "\n" + "年龄：" + txtStuAge.Text + "\n" + "性别：" + gender + "\n" + "生日：" +
				dtpBirthday.Text + "\n" + "爱好：" + interest + "\n" + "简介：" + intro + "\n"+"专业："+major+"\n"+"课程："+selectedclass+"\n");
		}

		private void lstStuClass_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			
		}

        private void btnPicture_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfile = new OpenFileDialog();

            if (openfile.ShowDialog() == DialogResult.OK && (openFileDialog1.FileName != ""))
            {
                ptbStu.ImageLocation = openfile.FileName;
                //txtPic.Text = openfile.FileName;
            }
            openfile.Dispose();
        }
    }
}
