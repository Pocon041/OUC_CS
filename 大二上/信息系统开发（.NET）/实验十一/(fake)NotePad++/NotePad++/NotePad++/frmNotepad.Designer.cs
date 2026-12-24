namespace NotePad__
{
    partial class FormNotePad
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormNotePad));
            mnsNotepad = new MenuStrip();
            tsmFile = new ToolStripMenuItem();
            tsmNew = new ToolStripMenuItem();
            tsmOpen = new ToolStripMenuItem();
            tsmSave = new ToolStripMenuItem();
            tsmSaveAs = new ToolStripMenuItem();
            tsmClose = new ToolStripMenuItem();
            tsmEdit = new ToolStripMenuItem();
            tsmCopy = new ToolStripMenuItem();
            tsmCut = new ToolStripMenuItem();
            tsmPaste = new ToolStripMenuItem();
            tsmSelectAll = new ToolStripMenuItem();
            tsmDate = new ToolStripMenuItem();
            tsmUndo = new ToolStripMenuItem();
            tsmPic = new ToolStripMenuItem();
            tsmFormat = new ToolStripMenuItem();
            tsmAuto = new ToolStripMenuItem();
            tsmFont = new ToolStripMenuItem();
            查看ToolStripMenuItem = new ToolStripMenuItem();
            tsmTool = new ToolStripMenuItem();
            tsmStatus = new ToolStripMenuItem();
            帮助ToolStripMenuItem = new ToolStripMenuItem();
            关于记事本ToolStripMenuItem = new ToolStripMenuItem();
            tsrNotepad = new ToolStrip();
            新建NToolStripButton = new ToolStripButton();
            打开OToolStripButton = new ToolStripButton();
            保存SToolStripButton = new ToolStripButton();
            toolStripSeparator = new ToolStripSeparator();
            剪切UToolStripButton = new ToolStripButton();
            复制CToolStripButton = new ToolStripButton();
            粘贴PToolStripButton = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            帮助LToolStripButton = new ToolStripButton();
            ssrNotepad = new StatusStrip();
            tssLbl1 = new ToolStripStatusLabel();
            tssLbl2 = new ToolStripStatusLabel();
            tssLbl3 = new ToolStripStatusLabel();
            tssLbl4 = new ToolStripStatusLabel();
            tssLblSave = new ToolStripStatusLabel();
            texText = new RichTextBox();
            tmrTime = new System.Windows.Forms.Timer(components);
            odlgNotepad = new OpenFileDialog();
            sdlgNotepad = new SaveFileDialog();
            fdlgNotepad = new FontDialog();
            odlgPic = new OpenFileDialog();
            mnsNotepad.SuspendLayout();
            tsrNotepad.SuspendLayout();
            ssrNotepad.SuspendLayout();
            SuspendLayout();
            // 
            // mnsNotepad
            // 
            mnsNotepad.ImageScalingSize = new Size(24, 24);
            mnsNotepad.Items.AddRange(new ToolStripItem[] { tsmFile, tsmEdit, tsmFormat, 查看ToolStripMenuItem, 帮助ToolStripMenuItem });
            mnsNotepad.Location = new Point(0, 0);
            mnsNotepad.Name = "mnsNotepad";
            mnsNotepad.Size = new Size(966, 32);
            mnsNotepad.TabIndex = 0;
            mnsNotepad.Text = "menuStrip1";
            // 
            // tsmFile
            // 
            tsmFile.DropDownItems.AddRange(new ToolStripItem[] { tsmNew, tsmOpen, tsmSave, tsmSaveAs, tsmClose });
            tsmFile.Name = "tsmFile";
            tsmFile.ShowShortcutKeys = false;
            tsmFile.Size = new Size(62, 28);
            tsmFile.Text = "文件";
            // 
            // tsmNew
            // 
            tsmNew.Name = "tsmNew";
            tsmNew.ShortcutKeyDisplayString = "Ctrl+N";
            tsmNew.ShortcutKeys = Keys.Control | Keys.N;
            tsmNew.Size = new Size(215, 34);
            tsmNew.Text = "新建";
            tsmNew.Click += tsmNew_Click;
            // 
            // tsmOpen
            // 
            tsmOpen.Name = "tsmOpen";
            tsmOpen.ShortcutKeyDisplayString = "Ctrl+O";
            tsmOpen.ShortcutKeys = Keys.Control | Keys.O;
            tsmOpen.Size = new Size(215, 34);
            tsmOpen.Text = "打开";
            tsmOpen.Click += tsmOpen_Click;
            // 
            // tsmSave
            // 
            tsmSave.Name = "tsmSave";
            tsmSave.ShortcutKeyDisplayString = "Ctrl+S";
            tsmSave.ShortcutKeys = Keys.Control | Keys.S;
            tsmSave.Size = new Size(215, 34);
            tsmSave.Text = "保存";
            tsmSave.Click += tsmSave_Click;
            // 
            // tsmSaveAs
            // 
            tsmSaveAs.Name = "tsmSaveAs";
            tsmSaveAs.Size = new Size(215, 34);
            tsmSaveAs.Text = "另存为";
            tsmSaveAs.Click += tsmSaveAs_Click;
            // 
            // tsmClose
            // 
            tsmClose.Name = "tsmClose";
            tsmClose.Size = new Size(215, 34);
            tsmClose.Text = "退出";
            tsmClose.Click += tsmClose_Click;
            // 
            // tsmEdit
            // 
            tsmEdit.DropDownItems.AddRange(new ToolStripItem[] { tsmCopy, tsmCut, tsmPaste, tsmSelectAll, tsmDate, tsmUndo, tsmPic });
            tsmEdit.Name = "tsmEdit";
            tsmEdit.Size = new Size(62, 28);
            tsmEdit.Text = "编辑";
            tsmEdit.Click += 编辑ToolStripMenuItem_Click;
            // 
            // tsmCopy
            // 
            tsmCopy.Name = "tsmCopy";
            tsmCopy.ShortcutKeyDisplayString = "Ctrl+C";
            tsmCopy.ShortcutKeys = Keys.Control | Keys.C;
            tsmCopy.Size = new Size(213, 34);
            tsmCopy.Text = "复制";
            tsmCopy.Click += tsmCopy_Click;
            // 
            // tsmCut
            // 
            tsmCut.Name = "tsmCut";
            tsmCut.ShortcutKeyDisplayString = "Ctrl+X";
            tsmCut.ShortcutKeys = Keys.Control | Keys.X;
            tsmCut.Size = new Size(213, 34);
            tsmCut.Text = "剪切";
            tsmCut.Click += tsmCut_Click;
            // 
            // tsmPaste
            // 
            tsmPaste.Name = "tsmPaste";
            tsmPaste.ShortcutKeys = Keys.Control | Keys.V;
            tsmPaste.Size = new Size(213, 34);
            tsmPaste.Text = "粘贴";
            tsmPaste.Click += tsmPaste_Click;
            // 
            // tsmSelectAll
            // 
            tsmSelectAll.Name = "tsmSelectAll";
            tsmSelectAll.ShortcutKeys = Keys.Control | Keys.A;
            tsmSelectAll.Size = new Size(213, 34);
            tsmSelectAll.Text = "全选";
            tsmSelectAll.Click += tsmSelectAll_Click;
            // 
            // tsmDate
            // 
            tsmDate.Name = "tsmDate";
            tsmDate.ShortcutKeys = Keys.F5;
            tsmDate.Size = new Size(213, 34);
            tsmDate.Text = "日期";
            tsmDate.Click += tsmDate_Click;
            // 
            // tsmUndo
            // 
            tsmUndo.Name = "tsmUndo";
            tsmUndo.ShortcutKeys = Keys.Control | Keys.Z;
            tsmUndo.Size = new Size(213, 34);
            tsmUndo.Text = "撤销";
            tsmUndo.Click += 撤销ToolStripMenuItem_Click;
            // 
            // tsmPic
            // 
            tsmPic.Name = "tsmPic";
            tsmPic.Size = new Size(213, 34);
            tsmPic.Text = "插入图片";
            tsmPic.Click += tsmPic_Click;
            // 
            // tsmFormat
            // 
            tsmFormat.DropDownItems.AddRange(new ToolStripItem[] { tsmAuto, tsmFont });
            tsmFormat.Name = "tsmFormat";
            tsmFormat.Size = new Size(62, 28);
            tsmFormat.Text = "格式";
            // 
            // tsmAuto
            // 
            tsmAuto.Checked = true;
            tsmAuto.CheckState = CheckState.Checked;
            tsmAuto.Name = "tsmAuto";
            tsmAuto.Size = new Size(182, 34);
            tsmAuto.Text = "自动换行";
            // 
            // tsmFont
            // 
            tsmFont.Name = "tsmFont";
            tsmFont.Size = new Size(182, 34);
            tsmFont.Text = "字体";
            tsmFont.Click += tsmFont_Click;
            // 
            // 查看ToolStripMenuItem
            // 
            查看ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tsmTool, tsmStatus });
            查看ToolStripMenuItem.Name = "查看ToolStripMenuItem";
            查看ToolStripMenuItem.Size = new Size(62, 28);
            查看ToolStripMenuItem.Text = "查看";
            查看ToolStripMenuItem.Click += 查看ToolStripMenuItem_Click;
            // 
            // tsmTool
            // 
            tsmTool.Checked = true;
            tsmTool.CheckState = CheckState.Checked;
            tsmTool.Name = "tsmTool";
            tsmTool.Size = new Size(164, 34);
            tsmTool.Text = "工具栏";
            tsmTool.CheckedChanged += tsmTool_CheckedChanged;
            tsmTool.Click += 工具栏ToolStripMenuItem_Click;
            // 
            // tsmStatus
            // 
            tsmStatus.Checked = true;
            tsmStatus.CheckState = CheckState.Checked;
            tsmStatus.Name = "tsmStatus";
            tsmStatus.Size = new Size(164, 34);
            tsmStatus.Text = "状态栏";
            tsmStatus.CheckedChanged += tsmStatus_CheckedChanged;
            tsmStatus.Click += tsmStatus_Click;
            // 
            // 帮助ToolStripMenuItem
            // 
            帮助ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 关于记事本ToolStripMenuItem });
            帮助ToolStripMenuItem.Name = "帮助ToolStripMenuItem";
            帮助ToolStripMenuItem.Size = new Size(62, 28);
            帮助ToolStripMenuItem.Text = "帮助";
            // 
            // 关于记事本ToolStripMenuItem
            // 
            关于记事本ToolStripMenuItem.Name = "关于记事本ToolStripMenuItem";
            关于记事本ToolStripMenuItem.Size = new Size(270, 34);
            关于记事本ToolStripMenuItem.Text = "关于记事本";
            关于记事本ToolStripMenuItem.Click += 关于记事本ToolStripMenuItem_Click;
            // 
            // tsrNotepad
            // 
            tsrNotepad.ImageScalingSize = new Size(24, 24);
            tsrNotepad.Items.AddRange(new ToolStripItem[] { 新建NToolStripButton, 打开OToolStripButton, 保存SToolStripButton, toolStripSeparator, 剪切UToolStripButton, 复制CToolStripButton, 粘贴PToolStripButton, toolStripSeparator1, 帮助LToolStripButton });
            tsrNotepad.Location = new Point(0, 32);
            tsrNotepad.Name = "tsrNotepad";
            tsrNotepad.Size = new Size(966, 33);
            tsrNotepad.TabIndex = 1;
            tsrNotepad.Text = "toolStrip1";
            tsrNotepad.ItemClicked += tsrNotepad_ItemClicked;
            // 
            // 新建NToolStripButton
            // 
            新建NToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            新建NToolStripButton.Image = (Image)resources.GetObject("新建NToolStripButton.Image");
            新建NToolStripButton.ImageTransparentColor = Color.Magenta;
            新建NToolStripButton.Name = "新建NToolStripButton";
            新建NToolStripButton.Size = new Size(34, 28);
            新建NToolStripButton.Text = "新建(&N)";
            新建NToolStripButton.Click += 新建NToolStripButton_Click;
            // 
            // 打开OToolStripButton
            // 
            打开OToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            打开OToolStripButton.Image = (Image)resources.GetObject("打开OToolStripButton.Image");
            打开OToolStripButton.ImageTransparentColor = Color.Magenta;
            打开OToolStripButton.Name = "打开OToolStripButton";
            打开OToolStripButton.Size = new Size(34, 28);
            打开OToolStripButton.Text = "打开(&O)";
            打开OToolStripButton.Click += 打开OToolStripButton_Click;
            // 
            // 保存SToolStripButton
            // 
            保存SToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            保存SToolStripButton.Image = (Image)resources.GetObject("保存SToolStripButton.Image");
            保存SToolStripButton.ImageTransparentColor = Color.Magenta;
            保存SToolStripButton.Name = "保存SToolStripButton";
            保存SToolStripButton.Size = new Size(34, 28);
            保存SToolStripButton.Text = "保存(&S)";
            保存SToolStripButton.Click += 保存SToolStripButton_Click;
            // 
            // toolStripSeparator
            // 
            toolStripSeparator.Name = "toolStripSeparator";
            toolStripSeparator.Size = new Size(6, 33);
            // 
            // 剪切UToolStripButton
            // 
            剪切UToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            剪切UToolStripButton.Image = (Image)resources.GetObject("剪切UToolStripButton.Image");
            剪切UToolStripButton.ImageTransparentColor = Color.Magenta;
            剪切UToolStripButton.Name = "剪切UToolStripButton";
            剪切UToolStripButton.Size = new Size(34, 28);
            剪切UToolStripButton.Text = "剪切(&U)";
            剪切UToolStripButton.Click += 剪切UToolStripButton_Click;
            // 
            // 复制CToolStripButton
            // 
            复制CToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            复制CToolStripButton.Image = (Image)resources.GetObject("复制CToolStripButton.Image");
            复制CToolStripButton.ImageTransparentColor = Color.Magenta;
            复制CToolStripButton.Name = "复制CToolStripButton";
            复制CToolStripButton.Size = new Size(34, 28);
            复制CToolStripButton.Text = "复制(&C)";
            复制CToolStripButton.Click += 复制CToolStripButton_Click;
            // 
            // 粘贴PToolStripButton
            // 
            粘贴PToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            粘贴PToolStripButton.Image = (Image)resources.GetObject("粘贴PToolStripButton.Image");
            粘贴PToolStripButton.ImageTransparentColor = Color.Magenta;
            粘贴PToolStripButton.Name = "粘贴PToolStripButton";
            粘贴PToolStripButton.Size = new Size(34, 28);
            粘贴PToolStripButton.Text = "粘贴(&P)";
            粘贴PToolStripButton.Click += 粘贴PToolStripButton_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 33);
            // 
            // 帮助LToolStripButton
            // 
            帮助LToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            帮助LToolStripButton.Image = (Image)resources.GetObject("帮助LToolStripButton.Image");
            帮助LToolStripButton.ImageTransparentColor = Color.Magenta;
            帮助LToolStripButton.Name = "帮助LToolStripButton";
            帮助LToolStripButton.Size = new Size(34, 28);
            帮助LToolStripButton.Text = "帮助(&L)";
            帮助LToolStripButton.Click += 帮助LToolStripButton_Click;
            // 
            // ssrNotepad
            // 
            ssrNotepad.ImageScalingSize = new Size(24, 24);
            ssrNotepad.Items.AddRange(new ToolStripItem[] { tssLbl1, tssLbl2, tssLbl3, tssLbl4, tssLblSave });
            ssrNotepad.Location = new Point(0, 633);
            ssrNotepad.Name = "ssrNotepad";
            ssrNotepad.Size = new Size(966, 31);
            ssrNotepad.TabIndex = 2;
            ssrNotepad.Text = "statusStrip1";
            // 
            // tssLbl1
            // 
            tssLbl1.Name = "tssLbl1";
            tssLbl1.Size = new Size(141, 24);
            tssLbl1.Text = "就绪                   ";
            // 
            // tssLbl2
            // 
            tssLbl2.Name = "tssLbl2";
            tssLbl2.Size = new Size(51, 24);
            tssLbl2.Text = "Date";
            tssLbl2.Click += tssLbl2_Click;
            // 
            // tssLbl3
            // 
            tssLbl3.Name = "tssLbl3";
            tssLbl3.Size = new Size(185, 24);
            tssLbl3.Text = "                           字数:";
            tssLbl3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tssLbl4
            // 
            tssLbl4.Name = "tssLbl4";
            tssLbl4.Size = new Size(59, 24);
            tssLbl4.Text = "count";
            tssLbl4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tssLblSave
            // 
            tssLblSave.Name = "tssLblSave";
            tssLblSave.Size = new Size(145, 24);
            tssLblSave.Text = "                           ";
            // 
            // texText
            // 
            texText.Dock = DockStyle.Fill;
            texText.Location = new Point(0, 65);
            texText.Name = "texText";
            texText.Size = new Size(966, 568);
            texText.TabIndex = 3;
            texText.Text = "";
            texText.TextChanged += texText_TextChanged;
            // 
            // tmrTime
            // 
            tmrTime.Tick += tmrTime_Tick;
            // 
            // odlgNotepad
            // 
            odlgNotepad.FileName = "openFileDialog1";
            // 
            // sdlgNotepad
            // 
            sdlgNotepad.DefaultExt = "rtf";
            sdlgNotepad.Filter = "RTF文件(*.rtf)|*.rtf";
            // 
            // fdlgNotepad
            // 
            fdlgNotepad.Apply += fdlgNotepad_Apply;
            // 
            // odlgPic
            // 
            odlgPic.FileName = "openFileDialog1";
            // 
            // FormNotePad
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(966, 664);
            Controls.Add(texText);
            Controls.Add(ssrNotepad);
            Controls.Add(tsrNotepad);
            Controls.Add(mnsNotepad);
            MainMenuStrip = mnsNotepad;
            Name = "FormNotePad";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NotePad++";
            FormClosing += FormNotePad_FormClosing;
            Load += FormNotePad_Load;
            mnsNotepad.ResumeLayout(false);
            mnsNotepad.PerformLayout();
            tsrNotepad.ResumeLayout(false);
            tsrNotepad.PerformLayout();
            ssrNotepad.ResumeLayout(false);
            ssrNotepad.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mnsNotepad;
        private ToolStripMenuItem tsmFile;
        private ToolStripMenuItem tsmEdit;
        private ToolStripMenuItem tsmFormat;
        private ToolStripMenuItem 查看ToolStripMenuItem;
        private ToolStripMenuItem 帮助ToolStripMenuItem;
        private ToolStripMenuItem tsmNew;
        private ToolStripMenuItem tsmOpen;
        private ToolStripMenuItem tsmSave;
        private ToolStripMenuItem tsmSaveAs;
        private ToolStripMenuItem tsmClose;
        private ToolStripMenuItem tsmCopy;
        private ToolStripMenuItem tsmCut;
        private ToolStripMenuItem tsmPaste;
        private ToolStripMenuItem tsmSelectAll;
        private ToolStripMenuItem tsmDate;
        private ToolStripMenuItem tsmAuto;
        private ToolStripMenuItem tsmFont;
        private ToolStripMenuItem tsmTool;
        private ToolStripMenuItem tsmStatus;
        private ToolStripMenuItem 关于记事本ToolStripMenuItem;
        private ToolStripMenuItem tsmUndo;
        private ToolStrip tsrNotepad;
        private ToolStripButton 新建NToolStripButton;
        private ToolStripButton 打开OToolStripButton;
        private ToolStripButton 保存SToolStripButton;
        private ToolStripSeparator toolStripSeparator;
        private ToolStripButton 剪切UToolStripButton;
        private ToolStripButton 复制CToolStripButton;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton 帮助LToolStripButton;
        private StatusStrip ssrNotepad;
        private RichTextBox texText;
        private ToolStripStatusLabel tssLbl1;
        private ToolStripStatusLabel tssLbl2;
        private System.Windows.Forms.Timer tmrTime;
        private OpenFileDialog odlgNotepad;
        private SaveFileDialog sdlgNotepad;
        private FontDialog fdlgNotepad;
        private ToolStripStatusLabel tssLbl3;
        private ToolStripStatusLabel tssLbl4;
        private ToolStripButton 粘贴PToolStripButton;
        private ToolStripStatusLabel tssLblSave;
        private ToolStripMenuItem tsmPic;
        private OpenFileDialog odlgPic;
    }
}
