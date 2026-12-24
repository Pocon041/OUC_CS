using System.Diagnostics;
using System.Windows.Forms;

namespace newFileServer
{
	public partial class FormMain : Form
	{
		public FormMain()
		{
			InitializeComponent();
		}

		public void viewDisk(TreeNode root, DirectoryInfo directorys)
		{
			try
			{
				DirectoryInfo[] ds = directorys.GetDirectories();
				FileInfo[] fs = directorys.GetFiles();

				foreach (DirectoryInfo d in ds)
				{
					TreeNode tn = new TreeNode();
					tn.Text = d.Name;
					tn.Nodes.Add("");
					if (tn.Text.Contains(":\\"))
					{
						tn.ImageIndex = 0;
					}
					else
					{
						tn.ImageIndex = 1;
					}
					root.Nodes.Add(tn);

					ListViewItem ls = lvwFile.Items.Add(d.Name);
					ls.Tag = d.FullName;
					string str = ls.Tag.ToString();
					string ext=d.Extension.ToString();
					if (ext!=null)
					{
						ls.ImageIndex = 1;
                    }
                    else ls.ImageIndex = 0;
				}

				foreach (FileInfo f in fs)
				{
					ListViewItem ls = lvwFile.Items.Add(f.Name, 1);
					ls.Tag = f.FullName;
					ls.ImageIndex = 2;
				}
			}
			catch { }
		}



		private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
		{

		}

		private void treeView1_BeforeExpand(object sender, TreeViewCancelEventArgs e)
		{

		}

		private void treeView1_AfterExpand(object sender, TreeViewEventArgs e)
		{
			TreeNode tn = e.Node;

			tn.Nodes.Clear();
			this.lvwFile.Items.Clear();
			viewDisk(tn, new DirectoryInfo(tn.FullPath));
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			DriveInfo[] drives = DriveInfo.GetDrives();
			foreach (DriveInfo d in drives)
			{
				TreeNode root = new TreeNode();
				root.Text = d.Name;
				this.tvwFile.Nodes.Add(root);

				DirectoryInfo directorys = new DirectoryInfo(d.Name);

				viewDisk(root, directorys);
			}

		}

		private void listView1_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void listView1_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				string newpath = lvwFile.SelectedItems[0].Tag.ToString();
				if (Directory.Exists(newpath))
				{
					cc(new DirectoryInfo(newpath));
				}
				else
				{
					//MessageBox.Show(newpath);
                    Process process = new Process();
                    ProcessStartInfo processStartInfo = new ProcessStartInfo(newpath);
                    process.StartInfo = processStartInfo;
                    process.StartInfo.UseShellExecute = true;
                    process.Start();

                    //System.Diagnostics.Process.Start(@"1.pdf");
                }
			}
			catch (Exception ex) { MessageBox.Show(ex.ToString()); }
		}

		private void cc(DirectoryInfo n)
		{
			DirectoryInfo[] dir = n.GetDirectories();
			FileInfo[] fs = n.GetFiles();
			lvwFile .Items.Clear();
			foreach(DirectoryInfo d in dir)
			{
				ListViewItem ls = lvwFile.Items.Add(d.Name);

				ls.SubItems.Add("未知");
                ls.SubItems.Add("文件夹");
                ls.SubItems.Add(d.CreationTime.ToString());
                ls.Tag = d.FullName;
                ls.ImageIndex = 1;
            }
            foreach (FileInfo f in fs)
            {
                ListViewItem ls = lvwFile.Items.Add(f.Name);
                //Icon cc = GetSystemico.GetSystemico.GetIconByFileName(f.FullName);
                ls.SubItems.Add(f.Length.ToString());
                ls.SubItems.Add(f.Extension.ToString() + "文件");
                ls.SubItems.Add(f.CreationTime.ToString());
                //imageList2.Images.Add(f.Name, cc);
                ls.ImageIndex = 2;
                ls.Tag = f.FullName;
            }
        }
	}
}
