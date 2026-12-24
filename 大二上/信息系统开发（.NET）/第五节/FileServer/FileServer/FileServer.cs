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

namespace FileServer
{
    public partial class FormFileServer : Form
    {
        public FormFileServer()
        {
            InitializeComponent();
            TreeNode myComputerNode = new TreeNode("我的电脑");
            tvwFile.Nodes.Add(myComputerNode);
            //listViewShow(myComputerNode);
        }
        private void listViewShow(TreeNode dirNode)
        {
            lvwFile.Clear();
            if (dirNode.Parent == null)
            {
                foreach(string DrvName in Directory.GetLogicalDrives())
                {
                    ListViewItem aItem = new ListViewItem(DrvName);
                    lvwFile.Items.Add(aItem);
                }
            }
            else
            {
                foreach(string DrvName in Directory.GetDirectories((string)dirNode.Tag))
                {
                    ListViewItem aItem = new ListViewItem(DrvName);
                    lvwFile.Items.Add(aItem);
                }
                foreach(string filename in Directory.GetFiles((string)dirNode.Tag))
                {
                    ListViewItem aItem = new ListViewItem(filename);
                    lvwFile.Items.Add(aItem);
                }
            }
        }
        private void listViewShow(string dirName)
        {
            lvwFile.Clear();
            try
            {
                foreach(string DirName  in Directory.GetDirectories((string)dirName))
                {
                    ListViewItem aItem = new ListViewItem(DirName);
                    lvwFile.Items.Add(aItem);
                }
                foreach(string fileName in Directory.GetFiles((string)dirName))
                {
                    ListViewItem aItem = new ListViewItem(fileName);
                    lvwFile.Items.Add(aItem);
                }
            }
            catch { }
        }
        private void DirTreeShow(TreeNode dirNode)
        {
            try
            {
                if(dirNode.Nodes.Count == 0)
                {
                    if(dirNode.Parent == null)
                    {
                        foreach(string DrvName in Directory.GetLogicalDrives())
                        {
                            TreeNode aNode = new TreeNode(DrvName);
                            aNode.Tag = DrvName;
                            dirNode.Nodes.Add(aNode);
                        }
                    }
                }
                else
                {
                    foreach(string DirName in Directory.GetDirectories((string)dirNode.Tag))
                    {
                        TreeNode aNode = new TreeNode(DirName);
                        aNode.Tag = DirName;
                        dirNode.Nodes.Add(aNode);
                    }
                }
            }
            catch { }
        }

        //private void tvwFile_AfterSelect_1(object sender, TreeViewEventArgs e)
        //{
        //    listViewShow(e.Node);
        //    DirTreeShow(e.Node);
        //}
        //private void lvwFile_DoubleClick_1(object sender, EventArgs e)
        //{
        //    foreach(int listIndex in lvwFile.SelectedIndices)
        //    {
        //        listViewShow(lvwFile.Items[listIndex].Text);
        //    }
        //}
        private void FormFileServer_Load(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lvwFile_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach(int listIndex in lvwFile.SelectedIndices)
            {
                listViewShow(lvwFile.Items[listIndex].Text);
            }
        }

        private void tvwFile_AfterSelect(object sender, TreeViewEventArgs e)
        {
            listViewShow(e.Node);
            DirTreeShow(e.Node);
        }
    }
}
