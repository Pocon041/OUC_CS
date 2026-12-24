using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

namespace new_FileServer
{
	
	public partial class FormFileServer : Form
	{
        public class MyFile
        {
            public float FileLength { get; set; }
            public string FileName { get; set; }
            public string FilePath { get; set; }
            public string FileType { get; set; }

        }
        public FormFileServer()
		{
			InitializeComponent();
			lvwFile.SmallImageList = imageIcon;
			tvwFile.ImageList = imageIcon;
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			DriveInfo[] di = DriveInfo.GetDrives();   //得到盘
			foreach(DriveInfo item in di)
			{
				TreeNode tn = new TreeNode(item.Name);
				tn.ImageIndex = 0;
				tn.Tag = item.Name;
				tvwFile.Nodes.Add(tn);
			}
		}

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
			TreeNode node=this.tvwFile.SelectedNode;
			this.BindInfo(node);
        }

		private void BindInfo(TreeNode node)
		{
			lvwFile.Items.Clear();
			DirectoryInfo dir = new DirectoryInfo(node.Tag.ToString());		//虎躯当前选中的文件夹的示例
			DirectoryInfo[] dirs = dir.GetDirectories();					//获取当前文件夹的子文件夹
			foreach (DirectoryInfo di in dirs)								//循环为每个子文件夹创立结点
			{
				TreeNode temp = new TreeNode();
				temp.Text = di.Name;
				temp.Tag = di.FullName;
				temp.ImageIndex = 1;
				node.Nodes.Add(temp);
			}

			FileInfo[] fi = dir.GetFiles();//返回文件夹中所有子文件

			List<MyFile> files = new List<MyFile>();
			foreach(FileInfo myfile in fi)  //循环储存每个子文件的文件信息
			{
				MyFile mf = new MyFile();
				mf.FileName=myfile.Name;
				mf.FileLength = myfile.Length;
				mf.FileType=myfile.Extension;
				mf.FilePath=myfile.FullName;
				files.Add(mf); //添加到list容器中
			}
			foreach (MyFile em in files)//为每个LIst中的文件创造ListView中的项
            {
				ListViewItem lv = new ListViewItem(em.FileName);
				lv.ImageIndex = 2;
				lv.SubItems.Add(em.FileLength.ToString());
				lv.SubItems.Add(em.FileType);
				lv.SubItems.Add(em.FilePath);
				lvwFile.Items.Add(lv);
			}
		}

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
			string openpath=lvwFile.SelectedItems[0].SubItems[3].Text;
			try
			{
				Process.Start(openpath);
			}
			catch (Exception ex) 
			{
				MessageBox.Show(ex.Message,"错误",MessageBoxButtons.OK);
			}
        }

        private void lvwFile_DoubleClick(object sender, EventArgs e)
        {
            string openpath = lvwFile.SelectedItems[0].SubItems[3].Text;
            try
            {
                Process.Start(openpath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误", MessageBoxButtons.OK);
            }
        }

        private void lvwFile_DockChanged(object sender, EventArgs e)
        {

        }
    }
}
