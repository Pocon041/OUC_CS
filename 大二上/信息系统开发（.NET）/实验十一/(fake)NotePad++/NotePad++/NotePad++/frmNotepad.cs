using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace NotePad__
{
    public partial class FormNotePad : Form
    {

        public Notepad notepad = new Notepad();


        public FormNotePad()
        {
            InitializeComponent();
            tmrTime.Start();

        }
        private void 查看ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void 编辑ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        public void AddImage(System.Drawing.Image img)
        {
            var obj = Clipboard.GetDataObject();

            Clipboard.SetDataObject(img);
            DataFormats.Format format = DataFormats.GetFormat(DataFormats.Bitmap);
            if (texText.CanPaste(format))
                texText.Paste();

            Clipboard.SetDataObject(obj);

            //this.Rtf = this.InsertImage(img);
        }

        //撤销
        private void 撤销ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //撤销上一步行为
            texText.Undo();
        }

        private void tmrTime_Tick(object sender, EventArgs e)
        {
            tssLbl2.Text = DateTime.Now.ToString();
            notepad.CountWord(texText.Text);
            tssLbl4.Text = notepad.count.ToString();
            tssLblSave.Text = notepad.isSaved ? "            已保存          " : "            未保存          ";
            //if (texText.Modified) {notepad.isSaved = false;}
        }

        private void FormNotePad_Load(object sender, EventArgs e)
        {

        }

        //新建
        private void tsmNew_Click(object sender, EventArgs e)
        {
            notepad.isSaved = false;
            notepad.openinDrive = false;
            if (notepad.isSaved)
            {
                notepad.isSaved = false;
                texText.Clear();
                return;
            }
            else
            {
                DialogResult dr = MessageBox.Show("文件还未保存，是否保存？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (dr == DialogResult.Yes)
                {
                    //保存文件
                    texText.SaveFile(sdlgNotepad.FileName, RichTextBoxStreamType.RichText);
                    notepad.isSaved = true;
                }
                else
                {
                    texText.Clear();
                    return;
                }
            }
        }

        //打开
        private void tsmOpen_Click(object sender, EventArgs e)
        {
            if (notepad.isSaved)
            {
                //打开文件
                notepad.openinDrive = true;
                notepad.isSaved = true;
                this.odlgNotepad.ShowDialog();
                texText.LoadFile(odlgNotepad.FileName);
            }
            else
            {
                DialogResult dr = MessageBox.Show("文件还未保存，是否保存？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (dr == DialogResult.Yes)
                {
                    //保存文件
                    if (notepad.openinDrive == true && texText.Modified == true)
                    {
                        texText.SaveFile(odlgNotepad.FileName);
                        notepad.isSaved = true;
                    }
                    else if (notepad.openinDrive == false && texText.Text.Trim() != "" &&
                        sdlgNotepad.ShowDialog() == DialogResult.OK)
                    {
                        texText.SaveFile(sdlgNotepad.FileName);
                        notepad.isSaved = true;
                        notepad.openinDrive = true;
                        odlgNotepad.FileName = sdlgNotepad.FileName;
                    }
                }
                else
                {
                    //打开文件
                    notepad.openinDrive = true;
                    this.odlgNotepad.ShowDialog();
                    texText.LoadFile(odlgNotepad.FileName);
                }
            }
        }

        //保存
        private void tsmSave_Click(object sender, EventArgs e)
        {
            if (notepad.openinDrive == true && texText.Modified == true)
            {
                texText.SaveFile(odlgNotepad.FileName);
                notepad.isSaved = true;
            }
            else if (notepad.openinDrive == false && texText.Text.Trim() != "" &&
                sdlgNotepad.ShowDialog() == DialogResult.OK)
            {
                texText.SaveFile(sdlgNotepad.FileName);//保存语句
                notepad.isSaved = true;
                notepad.openinDrive = true;
                odlgNotepad.FileName = sdlgNotepad.FileName;
            }
        }

        //另存为
        private void tsmSaveAs_Click(object sender, EventArgs e)
        {
            //保存到所选路径
            if (sdlgNotepad.ShowDialog() == DialogResult.OK)
            {
                sdlgNotepad.Filter = "RTF文件(*.rtf)|*.rtf"; sdlgNotepad.DefaultExt = "rtf";//默认的文件扩展名
                sdlgNotepad.ShowDialog();
                texText.SaveFile(sdlgNotepad.FileName, RichTextBoxStreamType.RichText);
                notepad.isSaved = true;
            }
            return;
        }

        //退出
        private void tsmClose_Click(object sender, EventArgs e)
        {
            if (!notepad.isSaved)
            {
                DialogResult dr = MessageBox.Show("文件还未保存，是否退出？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (dr == DialogResult.Yes)
                {
                    this.Close();
                }
                else
                {
                    return;
                }
            }
            this.Close();
        }

        //字体
        private void tsmFont_Click(object sender, EventArgs e)
        {
            this.fdlgNotepad.ShowDialog();
            //将所选字体替换为对应字体
            if (texText.SelectedText != null)
            {
                texText.SelectionFont = this.fdlgNotepad.Font;

            }
            //后续输入的字体变为输入的字体
            else
            {
                texText.Font = this.fdlgNotepad.Font;
            }
        }



        private void fdlgNotepad_Apply(object sender, EventArgs e)
        {

        }

        //日期
        private void tsmDate_Click(object sender, EventArgs e)
        {
            texText.AppendText(DateTime.Now.ToString());
        }

        //复制
        private void tsmCopy_Click(object sender, EventArgs e)
        {
            texText.Copy();

        }

        //剪切
        private void tsmCut_Click(object sender, EventArgs e)
        {
            texText.Cut();
        }

        //粘贴
        private void tsmPaste_Click(object sender, EventArgs e)
        {
            texText.Paste();
        }

        //全选
        private void tsmSelectAll_Click(object sender, EventArgs e)
        {
            texText.SelectAll();
        }

        private void FormNotePad_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void 工具栏ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tsmTool.Checked = !tsmTool.Checked;
        }

        private void tsmTool_CheckedChanged(object sender, EventArgs e)
        {
            if (tsmTool.Checked)
            {
                tsrNotepad.Show();
            }
            else
            {
                tsrNotepad.Hide();
            }
        }

        private void tsmStatus_Click(object sender, EventArgs e)
        {
            tsmStatus.Checked = !tsmStatus.Checked;
        }

        private void tsmStatus_CheckedChanged(object sender, EventArgs e)
        {
            if (tsmStatus.Checked)
            {
                ssrNotepad.Show();
            }
            else
            {
                ssrNotepad.Hide();
            }
        }

        private void 新建NToolStripButton_Click(object sender, EventArgs e)
        {
            notepad.isSaved = false;
            notepad.openinDrive = false;
            if (notepad.isSaved)
            {
                notepad.isSaved = false;
                texText.Clear();
                return;
            }
            else
            {
                DialogResult dr = MessageBox.Show("文件还未保存，是否保存？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (dr == DialogResult.Yes)
                {
                    //保存文件
                    texText.SaveFile(sdlgNotepad.FileName, RichTextBoxStreamType.RichText);
                    notepad.isSaved = true;
                }
                else
                {
                    texText.Clear();
                    return;
                }
            }
        }

        private void texText_TextChanged(object sender, EventArgs e)
        {
            if (texText.Modified)
            {
                notepad.isSaved = false;
            }

        }

        private void tsmPic_Click(object sender, EventArgs e)
        {
            odlgPic.Filter = "图片文件|*.jpg|所有文件|*.*";
            if (odlgPic.ShowDialog() == DialogResult.OK)
            {
                Clipboard.SetDataObject(System.Drawing.Image.FromFile(odlgPic.FileName), false);
                texText.Paste();
            }
        }

        private void tsrNotepad_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void 保存SToolStripButton_Click(object sender, EventArgs e)
        {
            if (notepad.openinDrive == true && texText.Modified == true)
            {
                texText.SaveFile(odlgNotepad.FileName);
                notepad.isSaved = true;
            }
            else if (notepad.openinDrive == false && texText.Text.Trim() != "" &&
                sdlgNotepad.ShowDialog() == DialogResult.OK)
            {
                texText.SaveFile(sdlgNotepad.FileName);//保存语句
                notepad.isSaved = true;
                notepad.openinDrive = true;
                odlgNotepad.FileName = sdlgNotepad.FileName;
            }
        }

        private void 打开OToolStripButton_Click(object sender, EventArgs e)
        {
            if (notepad.isSaved)
            {
                //打开文件
                notepad.openinDrive = true;
                notepad.isSaved = true;
                this.odlgNotepad.ShowDialog();
                texText.LoadFile(odlgNotepad.FileName);
            }
            else
            {
                DialogResult dr = MessageBox.Show("文件还未保存，是否保存？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (dr == DialogResult.Yes)
                {
                    //保存文件
                    if (notepad.openinDrive == true && texText.Modified == true)
                    {
                        texText.SaveFile(odlgNotepad.FileName);
                        notepad.isSaved = true;
                    }
                    else if (notepad.openinDrive == false && texText.Text.Trim() != "" &&
                        sdlgNotepad.ShowDialog() == DialogResult.OK)
                    {
                        texText.SaveFile(sdlgNotepad.FileName);
                        notepad.isSaved = true;
                        notepad.openinDrive = true;
                        odlgNotepad.FileName = sdlgNotepad.FileName;
                    }
                }
                else
                {
                    //打开文件
                    notepad.openinDrive = true;
                    this.odlgNotepad.ShowDialog();
                    texText.LoadFile(odlgNotepad.FileName);
                }
            }
        }

        private void 剪切UToolStripButton_Click(object sender, EventArgs e)
        {
            texText.Cut();
        }

        private void 复制CToolStripButton_Click(object sender, EventArgs e)
        {
            texText.Copy();
        }

        private void 粘贴PToolStripButton_Click(object sender, EventArgs e)
        {
            texText.Paste();
        }

        private void 帮助LToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("explorer.exe", "https://pocon041.github.io/");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void tssLbl2_Click(object sender, EventArgs e)
        {

        }

        private void 关于记事本ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("explorer.exe", "https://pocon041.github.io/");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
