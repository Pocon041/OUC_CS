namespace new_FileServer
{
    partial class FormFileServer
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormFileServer));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tvwFile = new System.Windows.Forms.TreeView();
            this.btnOpen = new System.Windows.Forms.Button();
            this.lvwFile = new System.Windows.Forms.ListView();
            this.imageIcon = new System.Windows.Forms.ImageList(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tvwFile);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.btnOpen);
            this.splitContainer1.Panel2.Controls.Add(this.lvwFile);
            this.splitContainer1.Size = new System.Drawing.Size(1370, 910);
            this.splitContainer1.SplitterDistance = 456;
            this.splitContainer1.TabIndex = 0;
            // 
            // tvwFile
            // 
            this.tvwFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvwFile.Location = new System.Drawing.Point(0, 0);
            this.tvwFile.Name = "tvwFile";
            this.tvwFile.Size = new System.Drawing.Size(456, 910);
            this.tvwFile.TabIndex = 0;
            this.tvwFile.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            // 
            // btnOpen
            // 
            this.btnOpen.Location = new System.Drawing.Point(750, 815);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(89, 33);
            this.btnOpen.TabIndex = 1;
            this.btnOpen.Text = "打开";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.button1_Click);
            // 
            // lvwFile
            // 
            this.lvwFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwFile.HideSelection = false;
            this.lvwFile.Location = new System.Drawing.Point(0, 0);
            this.lvwFile.MultiSelect = false;
            this.lvwFile.Name = "lvwFile";
            this.lvwFile.Size = new System.Drawing.Size(910, 910);
            this.lvwFile.TabIndex = 0;
            this.lvwFile.UseCompatibleStateImageBehavior = false;
            this.lvwFile.View = System.Windows.Forms.View.List;
            this.lvwFile.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            this.lvwFile.DockChanged += new System.EventHandler(this.lvwFile_DockChanged);
            this.lvwFile.DoubleClick += new System.EventHandler(this.lvwFile_DoubleClick);
            // 
            // imageIcon
            // 
            this.imageIcon.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageIcon.ImageStream")));
            this.imageIcon.TransparentColor = System.Drawing.Color.Transparent;
            this.imageIcon.Images.SetKeyName(0, "disk.png");
            this.imageIcon.Images.SetKeyName(1, "folder.png");
            this.imageIcon.Images.SetKeyName(2, "thread.png");
            // 
            // FormFileServer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1370, 910);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormFileServer";
            this.Text = "FileServer";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TreeView tvwFile;
        private System.Windows.Forms.ListView lvwFile;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.ImageList imageIcon;
    }
}

