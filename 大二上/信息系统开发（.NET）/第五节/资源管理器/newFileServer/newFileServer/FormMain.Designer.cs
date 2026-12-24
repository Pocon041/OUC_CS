namespace newFileServer
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            splitContainer1 = new SplitContainer();
            tvwFile = new TreeView();
            imageList1 = new ImageList(components);
            lvwFile = new ListView();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(tvwFile);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(lvwFile);
            splitContainer1.Size = new Size(1123, 768);
            splitContainer1.SplitterDistance = 374;
            splitContainer1.TabIndex = 0;
            // 
            // tvwFile
            // 
            tvwFile.Dock = DockStyle.Fill;
            tvwFile.ImageIndex = 0;
            tvwFile.ImageList = imageList1;
            tvwFile.Location = new Point(0, 0);
            tvwFile.Name = "tvwFile";
            tvwFile.SelectedImageIndex = 0;
            tvwFile.Size = new Size(374, 768);
            tvwFile.TabIndex = 0;
            tvwFile.BeforeExpand += treeView1_BeforeExpand;
            tvwFile.AfterExpand += treeView1_AfterExpand;
            tvwFile.AfterSelect += treeView1_AfterSelect;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "disk.png");
            imageList1.Images.SetKeyName(1, "folder.png");
            imageList1.Images.SetKeyName(2, "thread.png");
            // 
            // lvwFile
            // 
            lvwFile.Dock = DockStyle.Fill;
            lvwFile.LargeImageList = imageList1;
            lvwFile.Location = new Point(0, 0);
            lvwFile.Name = "lvwFile";
            lvwFile.Size = new Size(745, 768);
            lvwFile.TabIndex = 0;
            lvwFile.UseCompatibleStateImageBehavior = false;
            lvwFile.SelectedIndexChanged += listView1_SelectedIndexChanged;
            lvwFile.DoubleClick += listView1_DoubleClick;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1123, 768);
            Controls.Add(splitContainer1);
            Name = "FormMain";
            Text = "FileServer";
            Load += Form1_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private TreeView tvwFile;
        private ListView lvwFile;
        private ImageList imageList1;
    }
}
