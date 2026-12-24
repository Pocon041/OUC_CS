namespace newnewFileServer
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
			treeView1.ImageList = imgIcon;
			listView1.SmallImageList = imgIcon;
		}

		private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
		{
			TreeNode node = this.treeView1.SelectedNode;
			this.BindInfo(node);
		}

		private void BindInfo(TreeNode node)
		{
			//clear
			listView1.Items.Clear();
			//bind child contents
			DirectoryInfo dir = new DirectoryInfo(node.Tag.ToString());//获取当前选中文件夹的实例
			DirectoryInfo[] dirs = dir.GetDirectories();//获取当前文件夹的子文件夹
			foreach (DirectoryInfo di in dirs)//循环为每个子文件夹创立结点
			{
				TreeNode temp = new TreeNode();
				temp.Text = di.Name;
				temp.Tag = di.FullName;
				temp.ImageIndex = 0;
				node.Nodes.Add(temp);//添加到树中
			}

			FileInfo[] fi = dir.GetFiles();//返回文件夹中的所有子文件

			List<MyFile> files = new List<MyFile>();//files'message
			foreach (FileInfo myFile in fi)//循环存储每个子文件的文件信息
			{
				MyFile mf = new MyFile();
				mf.FileName = myFile.Name;
				mf.FileLength = myFile.Length;
				mf.FileType = myFile.Extension;
				mf.FilePath = myFile.FullName;
				files.Add(mf);//存到List容器中
			}
			foreach (MyFile em in files)//为每个List中的文件创造ListVIew中的项
			{
				ListViewItem lv = new ListViewItem(em.FileName);
				lv.ImageIndex = 2;

				lv.SubItems.Add(em.FileLength.ToString());//添加列中的具体内容
				lv.SubItems.Add(em.FileType);
				lv.SubItems.Add(em.FilePath);

				listView1.Items.Add(lv);
			}

		}



		private void Form1_Load(object sender, EventArgs e)
		{
			DriveInfo[] di = DriveInfo.GetDrives();
			foreach (DriveInfo item in di)
			{
				TreeNode tn = new TreeNode(item.Name);
				tn.Tag = item.Name;
				tn.ImageIndex = 1;
				treeView1.Nodes.Add(tn);
			}
		}

		private void listView1_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		public class MyFile
		{
			public float FileLength { get; set; }//文件长度（KB）
			public string FileName { get; set; }//文件名
			public string FilePath { get; set; }//文件路径
			public string FileType { get; set; }//文件类型
		}
	}
}
