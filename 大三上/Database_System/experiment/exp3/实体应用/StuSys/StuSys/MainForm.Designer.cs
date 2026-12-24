namespace StuSys
{
    partial class MainForm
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
            Sunny.UI.UISmoothLabel lbl_stu_sno;
            Sunny.UI.UISmoothLabel lbl_sname;
            Sunny.UI.UISmoothLabel lbl_sdept;
            Sunny.UI.UISmoothLabel lbl_ssex;
            Sunny.UI.UISmoothLabel lbl_ssage;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            pageSetupDialog1 = new PageSetupDialog();
            tcm_system = new Sunny.UI.UITabControlMenu();
            tpg_stu = new TabPage();
            pnl_stu = new Sunny.UI.UIPanel();
            rdb_ssex_female = new Sunny.UI.UIRadioButton();
            rdb_ssex_male = new Sunny.UI.UIRadioButton();
            btn_update = new Sunny.UI.UIButton();
            btn_select = new Sunny.UI.UIButton();
            txt_sage = new Sunny.UI.UITextBox();
            txt_sdept = new Sunny.UI.UITextBox();
            txt_sname = new Sunny.UI.UITextBox();
            txt_stu_sno = new Sunny.UI.UITextBox();
            cbg_stu = new Sunny.UI.UICheckBoxGroup();
            rbt_stu_grade = new Sunny.UI.UIRadioButton();
            chb_like = new Sunny.UI.UICheckBox();
            rbt_stuinfo = new Sunny.UI.UIRadioButton();
            dgv_stu = new Sunny.UI.UIDataGridView();
            tbg_course = new TabPage();
            uiSplitContainer1 = new Sunny.UI.UISplitContainer();
            uiPanel3 = new Sunny.UI.UIPanel();
            uiBarChart1 = new Sunny.UI.UIBarChart();
            uiPanel5 = new Sunny.UI.UIPanel();
            cbg_course_select_option = new Sunny.UI.UICheckBoxGroup();
            uiPanel6 = new Sunny.UI.UIPanel();
            btn_cour_update = new Sunny.UI.UIButton();
            btn_cour_select = new Sunny.UI.UIButton();
            uiPanel4 = new Sunny.UI.UIPanel();
            cbb_credit = new Sunny.UI.UIComboBox();
            lbl_credit = new Sunny.UI.UISmoothLabel();
            uiPanel2 = new Sunny.UI.UIPanel();
            txt_cpno = new Sunny.UI.UITextBox();
            lbl_cpno = new Sunny.UI.UISmoothLabel();
            uiPanel1 = new Sunny.UI.UIPanel();
            txt_cname = new Sunny.UI.UITextBox();
            lbl_cname = new Sunny.UI.UISmoothLabel();
            pnl_option1 = new Sunny.UI.UIPanel();
            txt_cno = new Sunny.UI.UITextBox();
            lbl_cno = new Sunny.UI.UISmoothLabel();
            dgv_course = new Sunny.UI.UIDataGridView();
            lbl_stu_sno = new Sunny.UI.UISmoothLabel();
            lbl_sname = new Sunny.UI.UISmoothLabel();
            lbl_sdept = new Sunny.UI.UISmoothLabel();
            lbl_ssex = new Sunny.UI.UISmoothLabel();
            lbl_ssage = new Sunny.UI.UISmoothLabel();
            tcm_system.SuspendLayout();
            tpg_stu.SuspendLayout();
            pnl_stu.SuspendLayout();
            cbg_stu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_stu).BeginInit();
            tbg_course.SuspendLayout();
            (uiSplitContainer1).BeginInit();
            uiSplitContainer1.Panel1.SuspendLayout();
            uiSplitContainer1.Panel2.SuspendLayout();
            uiSplitContainer1.SuspendLayout();
            uiPanel3.SuspendLayout();
            cbg_course_select_option.SuspendLayout();
            uiPanel6.SuspendLayout();
            uiPanel4.SuspendLayout();
            uiPanel2.SuspendLayout();
            uiPanel1.SuspendLayout();
            pnl_option1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_course).BeginInit();
            SuspendLayout();
            // 
            // lbl_stu_sno
            // 
            lbl_stu_sno.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lbl_stu_sno.Location = new Point(61, 60);
            lbl_stu_sno.Name = "lbl_stu_sno";
            lbl_stu_sno.RectColor = Color.FromArgb(230, 80, 80);
            lbl_stu_sno.Size = new Size(56, 39);
            lbl_stu_sno.Style = Sunny.UI.UIStyle.Custom;
            lbl_stu_sno.TabIndex = 3;
            lbl_stu_sno.Text = "学号";
            // 
            // lbl_sname
            // 
            lbl_sname.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lbl_sname.Location = new Point(61, 133);
            lbl_sname.Name = "lbl_sname";
            lbl_sname.RectColor = Color.FromArgb(230, 80, 80);
            lbl_sname.Size = new Size(56, 39);
            lbl_sname.Style = Sunny.UI.UIStyle.Custom;
            lbl_sname.TabIndex = 5;
            lbl_sname.Text = "姓名";
            // 
            // lbl_sdept
            // 
            lbl_sdept.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lbl_sdept.Location = new Point(75, 210);
            lbl_sdept.Name = "lbl_sdept";
            lbl_sdept.RectColor = Color.FromArgb(230, 80, 80);
            lbl_sdept.Size = new Size(42, 39);
            lbl_sdept.Style = Sunny.UI.UIStyle.Custom;
            lbl_sdept.TabIndex = 7;
            lbl_sdept.Text = "系";
            // 
            // lbl_ssex
            // 
            lbl_ssex.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lbl_ssex.Location = new Point(372, 60);
            lbl_ssex.Name = "lbl_ssex";
            lbl_ssex.RectColor = Color.FromArgb(230, 80, 80);
            lbl_ssex.Size = new Size(56, 39);
            lbl_ssex.Style = Sunny.UI.UIStyle.Custom;
            lbl_ssex.TabIndex = 9;
            lbl_ssex.Text = "性别";
            // 
            // lbl_ssage
            // 
            lbl_ssage.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lbl_ssage.Location = new Point(372, 133);
            lbl_ssage.Name = "lbl_ssage";
            lbl_ssage.RectColor = Color.FromArgb(230, 80, 80);
            lbl_ssage.Size = new Size(56, 39);
            lbl_ssage.Style = Sunny.UI.UIStyle.Custom;
            lbl_ssage.TabIndex = 11;
            lbl_ssage.Text = "年龄";
            // 
            // tcm_system
            // 
            tcm_system.Alignment = TabAlignment.Left;
            tcm_system.Controls.Add(tpg_stu);
            tcm_system.Controls.Add(tbg_course);
            tcm_system.Dock = DockStyle.Fill;
            tcm_system.DrawMode = TabDrawMode.OwnerDrawFixed;
            tcm_system.FillColor = Color.FromArgb(253, 243, 243);
            tcm_system.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            tcm_system.Location = new Point(0, 35);
            tcm_system.Multiline = true;
            tcm_system.Name = "tcm_system";
            tcm_system.SelectedIndex = 0;
            tcm_system.Size = new Size(1217, 662);
            tcm_system.SizeMode = TabSizeMode.Fixed;
            tcm_system.Style = Sunny.UI.UIStyle.Custom;
            tcm_system.TabIndex = 0;
            tcm_system.TabSelectedForeColor = Color.FromArgb(230, 80, 80);
            tcm_system.TabSelectedHighColor = Color.FromArgb(230, 80, 80);
            // 
            // tpg_stu
            // 
            tpg_stu.BackColor = Color.FromArgb(253, 243, 243);
            tpg_stu.Controls.Add(pnl_stu);
            tpg_stu.Controls.Add(cbg_stu);
            tpg_stu.Controls.Add(dgv_stu);
            tpg_stu.Location = new Point(201, 0);
            tpg_stu.Name = "tpg_stu";
            tpg_stu.Size = new Size(1016, 662);
            tpg_stu.TabIndex = 0;
            tpg_stu.Text = "学生查询";
            // 
            // pnl_stu
            // 
            pnl_stu.Controls.Add(rdb_ssex_female);
            pnl_stu.Controls.Add(rdb_ssex_male);
            pnl_stu.Controls.Add(btn_update);
            pnl_stu.Controls.Add(btn_select);
            pnl_stu.Controls.Add(txt_sage);
            pnl_stu.Controls.Add(lbl_ssage);
            pnl_stu.Controls.Add(lbl_ssex);
            pnl_stu.Controls.Add(txt_sdept);
            pnl_stu.Controls.Add(lbl_sdept);
            pnl_stu.Controls.Add(txt_sname);
            pnl_stu.Controls.Add(lbl_sname);
            pnl_stu.Controls.Add(txt_stu_sno);
            pnl_stu.Controls.Add(lbl_stu_sno);
            pnl_stu.Dock = DockStyle.Fill;
            pnl_stu.FillColor = Color.FromArgb(253, 243, 243);
            pnl_stu.FillColor2 = Color.FromArgb(253, 243, 243);
            pnl_stu.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            pnl_stu.Location = new Point(0, 0);
            pnl_stu.Margin = new Padding(4, 5, 4, 5);
            pnl_stu.MinimumSize = new Size(1, 1);
            pnl_stu.Name = "pnl_stu";
            pnl_stu.RectColor = Color.FromArgb(230, 80, 80);
            pnl_stu.Size = new Size(675, 274);
            pnl_stu.Style = Sunny.UI.UIStyle.Custom;
            pnl_stu.TabIndex = 4;
            pnl_stu.Text = null;
            pnl_stu.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // rdb_ssex_female
            // 
            rdb_ssex_female.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            rdb_ssex_female.Location = new Point(530, 51);
            rdb_ssex_female.MinimumSize = new Size(1, 1);
            rdb_ssex_female.Name = "rdb_ssex_female";
            rdb_ssex_female.RadioButtonColor = Color.FromArgb(230, 80, 80);
            rdb_ssex_female.Size = new Size(59, 44);
            rdb_ssex_female.Style = Sunny.UI.UIStyle.Custom;
            rdb_ssex_female.TabIndex = 16;
            rdb_ssex_female.Text = "女";
            // 
            // rdb_ssex_male
            // 
            rdb_ssex_male.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            rdb_ssex_male.Location = new Point(447, 51);
            rdb_ssex_male.MinimumSize = new Size(1, 1);
            rdb_ssex_male.Name = "rdb_ssex_male";
            rdb_ssex_male.RadioButtonColor = Color.FromArgb(230, 80, 80);
            rdb_ssex_male.Size = new Size(59, 44);
            rdb_ssex_male.Style = Sunny.UI.UIStyle.Custom;
            rdb_ssex_male.TabIndex = 15;
            rdb_ssex_male.Text = "男";
            // 
            // btn_update
            // 
            btn_update.FillColor = Color.FromArgb(230, 80, 80);
            btn_update.FillColor2 = Color.FromArgb(230, 80, 80);
            btn_update.FillHoverColor = Color.FromArgb(235, 115, 115);
            btn_update.FillPressColor = Color.FromArgb(184, 64, 64);
            btn_update.FillSelectedColor = Color.FromArgb(184, 64, 64);
            btn_update.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btn_update.LightColor = Color.FromArgb(253, 243, 243);
            btn_update.Location = new Point(505, 205);
            btn_update.MinimumSize = new Size(1, 1);
            btn_update.Name = "btn_update";
            btn_update.Radius = 35;
            btn_update.RectColor = Color.FromArgb(230, 80, 80);
            btn_update.RectHoverColor = Color.FromArgb(235, 115, 115);
            btn_update.RectPressColor = Color.FromArgb(184, 64, 64);
            btn_update.RectSelectedColor = Color.FromArgb(184, 64, 64);
            btn_update.Size = new Size(84, 52);
            btn_update.Style = Sunny.UI.UIStyle.Custom;
            btn_update.TabIndex = 14;
            btn_update.Text = "修改";
            btn_update.TipsFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btn_update.Click += btn_update_Click;
            // 
            // btn_select
            // 
            btn_select.FillColor = Color.FromArgb(230, 80, 80);
            btn_select.FillColor2 = Color.FromArgb(230, 80, 80);
            btn_select.FillHoverColor = Color.FromArgb(235, 115, 115);
            btn_select.FillPressColor = Color.FromArgb(184, 64, 64);
            btn_select.FillSelectedColor = Color.FromArgb(184, 64, 64);
            btn_select.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btn_select.LightColor = Color.FromArgb(253, 243, 243);
            btn_select.Location = new Point(372, 205);
            btn_select.MinimumSize = new Size(1, 1);
            btn_select.Name = "btn_select";
            btn_select.Radius = 35;
            btn_select.RectColor = Color.FromArgb(230, 80, 80);
            btn_select.RectHoverColor = Color.FromArgb(235, 115, 115);
            btn_select.RectPressColor = Color.FromArgb(184, 64, 64);
            btn_select.RectSelectedColor = Color.FromArgb(184, 64, 64);
            btn_select.Size = new Size(84, 52);
            btn_select.Style = Sunny.UI.UIStyle.Custom;
            btn_select.TabIndex = 13;
            btn_select.Text = "查询";
            btn_select.TipsFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btn_select.Click += btn_select_Click;
            // 
            // txt_sage
            // 
            txt_sage.FillColor2 = Color.FromArgb(253, 243, 243);
            txt_sage.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txt_sage.Location = new Point(435, 124);
            txt_sage.Margin = new Padding(4, 5, 4, 5);
            txt_sage.MinimumSize = new Size(1, 16);
            txt_sage.Name = "txt_sage";
            txt_sage.Padding = new Padding(5);
            txt_sage.Radius = 20;
            txt_sage.RectColor = Color.FromArgb(230, 80, 80);
            txt_sage.ShowText = false;
            txt_sage.Size = new Size(154, 39);
            txt_sage.Style = Sunny.UI.UIStyle.Custom;
            txt_sage.TabIndex = 12;
            txt_sage.TextAlignment = ContentAlignment.MiddleLeft;
            txt_sage.Watermark = "";
            // 
            // txt_sdept
            // 
            txt_sdept.FillColor2 = Color.FromArgb(253, 243, 243);
            txt_sdept.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txt_sdept.Location = new Point(124, 205);
            txt_sdept.Margin = new Padding(4, 5, 4, 5);
            txt_sdept.MinimumSize = new Size(1, 16);
            txt_sdept.Name = "txt_sdept";
            txt_sdept.Padding = new Padding(5);
            txt_sdept.Radius = 20;
            txt_sdept.RectColor = Color.FromArgb(230, 80, 80);
            txt_sdept.ShowText = false;
            txt_sdept.Size = new Size(154, 39);
            txt_sdept.Style = Sunny.UI.UIStyle.Custom;
            txt_sdept.TabIndex = 8;
            txt_sdept.TextAlignment = ContentAlignment.MiddleLeft;
            txt_sdept.Watermark = "";
            // 
            // txt_sname
            // 
            txt_sname.FillColor2 = Color.FromArgb(253, 243, 243);
            txt_sname.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txt_sname.Location = new Point(124, 124);
            txt_sname.Margin = new Padding(4, 5, 4, 5);
            txt_sname.MinimumSize = new Size(1, 16);
            txt_sname.Name = "txt_sname";
            txt_sname.Padding = new Padding(5);
            txt_sname.Radius = 20;
            txt_sname.RectColor = Color.FromArgb(230, 80, 80);
            txt_sname.ShowText = false;
            txt_sname.Size = new Size(154, 39);
            txt_sname.Style = Sunny.UI.UIStyle.Custom;
            txt_sname.TabIndex = 6;
            txt_sname.TextAlignment = ContentAlignment.MiddleLeft;
            txt_sname.Watermark = "";
            // 
            // txt_stu_sno
            // 
            txt_stu_sno.ButtonFillColor = Color.FromArgb(230, 80, 80);
            txt_stu_sno.ButtonFillHoverColor = Color.FromArgb(235, 115, 115);
            txt_stu_sno.ButtonFillPressColor = Color.FromArgb(184, 64, 64);
            txt_stu_sno.ButtonRectColor = Color.FromArgb(230, 80, 80);
            txt_stu_sno.ButtonRectHoverColor = Color.FromArgb(235, 115, 115);
            txt_stu_sno.ButtonRectPressColor = Color.FromArgb(184, 64, 64);
            txt_stu_sno.ButtonStyleInherited = false;
            txt_stu_sno.FillColor2 = Color.FromArgb(253, 243, 243);
            txt_stu_sno.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txt_stu_sno.Location = new Point(124, 51);
            txt_stu_sno.Margin = new Padding(4, 5, 4, 5);
            txt_stu_sno.MinimumSize = new Size(1, 16);
            txt_stu_sno.Name = "txt_stu_sno";
            txt_stu_sno.Padding = new Padding(5);
            txt_stu_sno.Radius = 20;
            txt_stu_sno.RectColor = Color.FromArgb(230, 80, 80);
            txt_stu_sno.ScrollBarColor = Color.FromArgb(230, 80, 80);
            txt_stu_sno.ScrollBarStyleInherited = false;
            txt_stu_sno.ShowText = false;
            txt_stu_sno.Size = new Size(154, 39);
            txt_stu_sno.Style = Sunny.UI.UIStyle.Custom;
            txt_stu_sno.TabIndex = 4;
            txt_stu_sno.TextAlignment = ContentAlignment.MiddleLeft;
            txt_stu_sno.Watermark = "";
            // 
            // cbg_stu
            // 
            cbg_stu.CheckBoxColor = Color.FromArgb(230, 80, 80);
            cbg_stu.Controls.Add(rbt_stu_grade);
            cbg_stu.Controls.Add(chb_like);
            cbg_stu.Controls.Add(rbt_stuinfo);
            cbg_stu.Dock = DockStyle.Right;
            cbg_stu.FillColor = Color.FromArgb(253, 243, 243);
            cbg_stu.FillColor2 = Color.FromArgb(253, 243, 243);
            cbg_stu.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            cbg_stu.HoverColor = Color.FromArgb(250, 220, 220);
            cbg_stu.Location = new Point(675, 0);
            cbg_stu.Margin = new Padding(4, 5, 4, 5);
            cbg_stu.MinimumSize = new Size(1, 1);
            cbg_stu.Name = "cbg_stu";
            cbg_stu.Padding = new Padding(0, 32, 0, 0);
            cbg_stu.RectColor = Color.FromArgb(230, 80, 80);
            cbg_stu.SelectedIndexes = (List<int>)resources.GetObject("cbg_stu.SelectedIndexes");
            cbg_stu.Size = new Size(341, 274);
            cbg_stu.Style = Sunny.UI.UIStyle.Custom;
            cbg_stu.TabIndex = 1;
            cbg_stu.Text = "查询选项";
            cbg_stu.TextAlignment = ContentAlignment.MiddleLeft;
            // 
            // rbt_stu_grade
            // 
            rbt_stu_grade.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            rbt_stu_grade.Location = new Point(59, 200);
            rbt_stu_grade.MinimumSize = new Size(1, 1);
            rbt_stu_grade.Name = "rbt_stu_grade";
            rbt_stu_grade.RadioButtonColor = Color.FromArgb(230, 80, 80);
            rbt_stu_grade.Size = new Size(225, 44);
            rbt_stu_grade.Style = Sunny.UI.UIStyle.Custom;
            rbt_stu_grade.TabIndex = 2;
            rbt_stu_grade.Text = "查询学生成绩";
            // 
            // chb_like
            // 
            chb_like.CheckBoxColor = Color.FromArgb(230, 80, 80);
            chb_like.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            chb_like.ForeColor = Color.FromArgb(48, 48, 48);
            chb_like.Location = new Point(59, 60);
            chb_like.MinimumSize = new Size(1, 1);
            chb_like.Name = "chb_like";
            chb_like.Size = new Size(225, 44);
            chb_like.Style = Sunny.UI.UIStyle.Custom;
            chb_like.TabIndex = 1;
            chb_like.Text = "模糊搜索";
            // 
            // rbt_stuinfo
            // 
            rbt_stuinfo.Checked = true;
            rbt_stuinfo.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            rbt_stuinfo.Location = new Point(59, 133);
            rbt_stuinfo.MinimumSize = new Size(1, 1);
            rbt_stuinfo.Name = "rbt_stuinfo";
            rbt_stuinfo.RadioButtonColor = Color.FromArgb(230, 80, 80);
            rbt_stuinfo.Size = new Size(225, 44);
            rbt_stuinfo.Style = Sunny.UI.UIStyle.Custom;
            rbt_stuinfo.TabIndex = 0;
            rbt_stuinfo.Text = "查询学生信息";
            // 
            // dgv_stu
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(253, 243, 243);
            dgv_stu.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgv_stu.BackgroundColor = Color.FromArgb(253, 243, 243);
            dgv_stu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(230, 80, 80);
            dataGridViewCellStyle2.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(230, 80, 80);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgv_stu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgv_stu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(250, 220, 220);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgv_stu.DefaultCellStyle = dataGridViewCellStyle3;
            dgv_stu.Dock = DockStyle.Bottom;
            dgv_stu.EnableHeadersVisualStyles = false;
            dgv_stu.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dgv_stu.GridColor = Color.FromArgb(233, 104, 104);
            dgv_stu.Location = new Point(0, 274);
            dgv_stu.Name = "dgv_stu";
            dgv_stu.RectColor = Color.FromArgb(230, 80, 80);
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(253, 243, 243);
            dataGridViewCellStyle4.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(230, 80, 80);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgv_stu.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgv_stu.RowHeadersWidth = 62;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(250, 220, 220);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(48, 48, 48);
            dgv_stu.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgv_stu.ScrollBarBackColor = Color.FromArgb(253, 243, 243);
            dgv_stu.ScrollBarColor = Color.FromArgb(230, 80, 80);
            dgv_stu.ScrollBarRectColor = Color.FromArgb(230, 80, 80);
            dgv_stu.ScrollBarStyleInherited = false;
            dgv_stu.SelectedIndex = -1;
            dgv_stu.Size = new Size(1016, 388);
            dgv_stu.StripeOddColor = Color.FromArgb(253, 243, 243);
            dgv_stu.Style = Sunny.UI.UIStyle.Custom;
            dgv_stu.TabIndex = 0;
            // 
            // tbg_course
            // 
            tbg_course.BackColor = Color.FromArgb(253, 243, 243);
            tbg_course.Controls.Add(uiSplitContainer1);
            tbg_course.Location = new Point(201, 0);
            tbg_course.Name = "tbg_course";
            tbg_course.Size = new Size(1016, 662);
            tbg_course.TabIndex = 1;
            tbg_course.Text = "课程查询";
            // 
            // uiSplitContainer1
            // 
            uiSplitContainer1.Dock = DockStyle.Fill;
            uiSplitContainer1.Location = new Point(0, 0);
            uiSplitContainer1.MinimumSize = new Size(20, 20);
            uiSplitContainer1.Name = "uiSplitContainer1";
            uiSplitContainer1.Orientation = Orientation.Horizontal;
            // 
            // uiSplitContainer1.Panel1
            // 
            uiSplitContainer1.Panel1.Controls.Add(uiPanel3);
            uiSplitContainer1.Panel1.Controls.Add(cbg_course_select_option);
            // 
            // uiSplitContainer1.Panel2
            // 
            uiSplitContainer1.Panel2.Controls.Add(dgv_course);
            uiSplitContainer1.Size = new Size(1016, 662);
            uiSplitContainer1.SplitterDistance = 336;
            uiSplitContainer1.SplitterWidth = 11;
            uiSplitContainer1.TabIndex = 0;
            uiSplitContainer1.SplitterMoved += uiSplitContainer1_SplitterMoved;
            // 
            // uiPanel3
            // 
            uiPanel3.Controls.Add(uiBarChart1);
            uiPanel3.Controls.Add(uiPanel5);
            uiPanel3.Dock = DockStyle.Fill;
            uiPanel3.FillColor = Color.FromArgb(253, 243, 243);
            uiPanel3.FillColor2 = Color.FromArgb(253, 243, 243);
            uiPanel3.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiPanel3.Location = new Point(389, 0);
            uiPanel3.Margin = new Padding(4, 5, 4, 5);
            uiPanel3.MinimumSize = new Size(1, 1);
            uiPanel3.Name = "uiPanel3";
            uiPanel3.RectColor = Color.FromArgb(230, 80, 80);
            uiPanel3.Size = new Size(627, 336);
            uiPanel3.Style = Sunny.UI.UIStyle.Custom;
            uiPanel3.TabIndex = 1;
            uiPanel3.Text = null;
            uiPanel3.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiBarChart1
            // 
            uiBarChart1.Dock = DockStyle.Fill;
            uiBarChart1.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiBarChart1.LegendFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiBarChart1.Location = new Point(0, 0);
            uiBarChart1.MinimumSize = new Size(1, 1);
            uiBarChart1.Name = "uiBarChart1";
            uiBarChart1.RectColor = Color.FromArgb(230, 80, 80);
            uiBarChart1.Size = new Size(627, 336);
            uiBarChart1.Style = Sunny.UI.UIStyle.Custom;
            uiBarChart1.SubFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiBarChart1.TabIndex = 1;
            uiBarChart1.Text = "uiBarChart1";
            // 
            // uiPanel5
            // 
            uiPanel5.Dock = DockStyle.Fill;
            uiPanel5.FillColor = Color.FromArgb(253, 243, 243);
            uiPanel5.FillColor2 = Color.FromArgb(253, 243, 243);
            uiPanel5.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiPanel5.Location = new Point(0, 0);
            uiPanel5.Margin = new Padding(4, 5, 4, 5);
            uiPanel5.MinimumSize = new Size(1, 1);
            uiPanel5.Name = "uiPanel5";
            uiPanel5.RectColor = Color.FromArgb(230, 80, 80);
            uiPanel5.Size = new Size(627, 336);
            uiPanel5.Style = Sunny.UI.UIStyle.Custom;
            uiPanel5.TabIndex = 0;
            uiPanel5.Text = null;
            uiPanel5.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // cbg_course_select_option
            // 
            cbg_course_select_option.CheckBoxColor = Color.FromArgb(230, 80, 80);
            cbg_course_select_option.Controls.Add(uiPanel6);
            cbg_course_select_option.Controls.Add(uiPanel4);
            cbg_course_select_option.Controls.Add(uiPanel2);
            cbg_course_select_option.Controls.Add(uiPanel1);
            cbg_course_select_option.Controls.Add(pnl_option1);
            cbg_course_select_option.Dock = DockStyle.Left;
            cbg_course_select_option.FillColor = Color.FromArgb(253, 243, 243);
            cbg_course_select_option.FillColor2 = Color.FromArgb(253, 243, 243);
            cbg_course_select_option.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            cbg_course_select_option.HoverColor = Color.FromArgb(250, 220, 220);
            cbg_course_select_option.Location = new Point(0, 0);
            cbg_course_select_option.Margin = new Padding(4, 5, 4, 5);
            cbg_course_select_option.MinimumSize = new Size(1, 1);
            cbg_course_select_option.Name = "cbg_course_select_option";
            cbg_course_select_option.Padding = new Padding(0, 32, 0, 0);
            cbg_course_select_option.RectColor = Color.FromArgb(230, 80, 80);
            cbg_course_select_option.SelectedIndexes = (List<int>)resources.GetObject("cbg_course_select_option.SelectedIndexes");
            cbg_course_select_option.Size = new Size(389, 336);
            cbg_course_select_option.Style = Sunny.UI.UIStyle.Custom;
            cbg_course_select_option.TabIndex = 0;
            cbg_course_select_option.Text = "课程查询选项";
            cbg_course_select_option.TextAlignment = ContentAlignment.MiddleLeft;
            // 
            // uiPanel6
            // 
            uiPanel6.Controls.Add(btn_cour_update);
            uiPanel6.Controls.Add(btn_cour_select);
            uiPanel6.Dock = DockStyle.Top;
            uiPanel6.FillColor = Color.FromArgb(253, 243, 243);
            uiPanel6.FillColor2 = Color.FromArgb(253, 243, 243);
            uiPanel6.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiPanel6.Location = new Point(0, 284);
            uiPanel6.Margin = new Padding(4, 5, 4, 5);
            uiPanel6.MinimumSize = new Size(1, 1);
            uiPanel6.Name = "uiPanel6";
            uiPanel6.RectColor = Color.FromArgb(230, 80, 80);
            uiPanel6.Size = new Size(389, 56);
            uiPanel6.Style = Sunny.UI.UIStyle.Custom;
            uiPanel6.TabIndex = 4;
            uiPanel6.Text = null;
            uiPanel6.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btn_cour_update
            // 
            btn_cour_update.Dock = DockStyle.Right;
            btn_cour_update.FillColor = Color.FromArgb(230, 80, 80);
            btn_cour_update.FillColor2 = Color.FromArgb(230, 80, 80);
            btn_cour_update.FillHoverColor = Color.FromArgb(235, 115, 115);
            btn_cour_update.FillPressColor = Color.FromArgb(184, 64, 64);
            btn_cour_update.FillSelectedColor = Color.FromArgb(184, 64, 64);
            btn_cour_update.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btn_cour_update.LightColor = Color.FromArgb(253, 243, 243);
            btn_cour_update.Location = new Point(199, 0);
            btn_cour_update.MinimumSize = new Size(1, 1);
            btn_cour_update.Name = "btn_cour_update";
            btn_cour_update.Radius = 0;
            btn_cour_update.RectColor = Color.FromArgb(230, 80, 80);
            btn_cour_update.RectHoverColor = Color.FromArgb(235, 115, 115);
            btn_cour_update.RectPressColor = Color.FromArgb(184, 64, 64);
            btn_cour_update.RectSelectedColor = Color.FromArgb(184, 64, 64);
            btn_cour_update.Size = new Size(190, 56);
            btn_cour_update.Style = Sunny.UI.UIStyle.Custom;
            btn_cour_update.TabIndex = 2;
            btn_cour_update.Text = "更新";
            btn_cour_update.TipsFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btn_cour_update.Click += btn_cour_update_Click;
            // 
            // btn_cour_select
            // 
            btn_cour_select.Dock = DockStyle.Left;
            btn_cour_select.FillColor = Color.FromArgb(230, 80, 80);
            btn_cour_select.FillColor2 = Color.FromArgb(230, 80, 80);
            btn_cour_select.FillHoverColor = Color.FromArgb(235, 115, 115);
            btn_cour_select.FillPressColor = Color.FromArgb(184, 64, 64);
            btn_cour_select.FillSelectedColor = Color.FromArgb(184, 64, 64);
            btn_cour_select.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btn_cour_select.LightColor = Color.FromArgb(253, 243, 243);
            btn_cour_select.Location = new Point(0, 0);
            btn_cour_select.MinimumSize = new Size(1, 1);
            btn_cour_select.Name = "btn_cour_select";
            btn_cour_select.Radius = 0;
            btn_cour_select.RectColor = Color.FromArgb(230, 80, 80);
            btn_cour_select.RectHoverColor = Color.FromArgb(235, 115, 115);
            btn_cour_select.RectPressColor = Color.FromArgb(184, 64, 64);
            btn_cour_select.RectSelectedColor = Color.FromArgb(184, 64, 64);
            btn_cour_select.Size = new Size(190, 56);
            btn_cour_select.Style = Sunny.UI.UIStyle.Custom;
            btn_cour_select.TabIndex = 1;
            btn_cour_select.Text = "查询";
            btn_cour_select.TipsFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btn_cour_select.Click += btn_cour_select_Click;
            // 
            // uiPanel4
            // 
            uiPanel4.Controls.Add(cbb_credit);
            uiPanel4.Controls.Add(lbl_credit);
            uiPanel4.Dock = DockStyle.Top;
            uiPanel4.FillColor = Color.FromArgb(253, 243, 243);
            uiPanel4.FillColor2 = Color.FromArgb(253, 243, 243);
            uiPanel4.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiPanel4.Location = new Point(0, 221);
            uiPanel4.Margin = new Padding(4, 5, 4, 5);
            uiPanel4.MinimumSize = new Size(1, 1);
            uiPanel4.Name = "uiPanel4";
            uiPanel4.RectColor = Color.FromArgb(230, 80, 80);
            uiPanel4.Size = new Size(389, 63);
            uiPanel4.Style = Sunny.UI.UIStyle.Custom;
            uiPanel4.TabIndex = 3;
            uiPanel4.Text = null;
            uiPanel4.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // cbb_credit
            // 
            cbb_credit.DataSource = null;
            cbb_credit.Dock = DockStyle.Right;
            cbb_credit.FillColor = Color.White;
            cbb_credit.FillColor2 = Color.FromArgb(253, 243, 243);
            cbb_credit.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            cbb_credit.ItemHoverColor = Color.FromArgb(250, 220, 220);
            cbb_credit.ItemRectColor = Color.FromArgb(230, 80, 80);
            cbb_credit.Items.AddRange(new object[] { "0.5", "1", "1.5", "2", "2.5", "3", "3.5", "4", "4.5", "5", "5.5", "6" });
            cbb_credit.ItemSelectBackColor = Color.FromArgb(230, 80, 80);
            cbb_credit.ItemSelectForeColor = Color.FromArgb(253, 243, 243);
            cbb_credit.Location = new Point(150, 0);
            cbb_credit.Margin = new Padding(4, 5, 4, 5);
            cbb_credit.MinimumSize = new Size(63, 0);
            cbb_credit.Name = "cbb_credit";
            cbb_credit.Padding = new Padding(0, 0, 30, 2);
            cbb_credit.RectColor = Color.FromArgb(230, 80, 80);
            cbb_credit.Size = new Size(239, 63);
            cbb_credit.Style = Sunny.UI.UIStyle.Custom;
            cbb_credit.StyleDropDown = Sunny.UI.UIStyle.Red;
            cbb_credit.SymbolSize = 24;
            cbb_credit.TabIndex = 3;
            cbb_credit.TextAlignment = ContentAlignment.MiddleLeft;
            cbb_credit.Watermark = "";
            // 
            // lbl_credit
            // 
            lbl_credit.Font = new Font("宋体", 14F);
            lbl_credit.Location = new Point(56, 14);
            lbl_credit.Name = "lbl_credit";
            lbl_credit.RectColor = Color.FromArgb(230, 80, 80);
            lbl_credit.Size = new Size(55, 34);
            lbl_credit.Style = Sunny.UI.UIStyle.Custom;
            lbl_credit.TabIndex = 3;
            lbl_credit.Text = "学分";
            // 
            // uiPanel2
            // 
            uiPanel2.Controls.Add(txt_cpno);
            uiPanel2.Controls.Add(lbl_cpno);
            uiPanel2.Dock = DockStyle.Top;
            uiPanel2.FillColor = Color.FromArgb(253, 243, 243);
            uiPanel2.FillColor2 = Color.FromArgb(253, 243, 243);
            uiPanel2.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiPanel2.Location = new Point(0, 158);
            uiPanel2.Margin = new Padding(4, 5, 4, 5);
            uiPanel2.MinimumSize = new Size(1, 1);
            uiPanel2.Name = "uiPanel2";
            uiPanel2.RectColor = Color.FromArgb(230, 80, 80);
            uiPanel2.Size = new Size(389, 63);
            uiPanel2.Style = Sunny.UI.UIStyle.Custom;
            uiPanel2.TabIndex = 2;
            uiPanel2.Text = null;
            uiPanel2.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // txt_cpno
            // 
            txt_cpno.Dock = DockStyle.Right;
            txt_cpno.FillColor2 = Color.FromArgb(253, 243, 243);
            txt_cpno.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txt_cpno.Location = new Point(150, 0);
            txt_cpno.Margin = new Padding(4, 5, 4, 5);
            txt_cpno.MinimumSize = new Size(1, 16);
            txt_cpno.Name = "txt_cpno";
            txt_cpno.Padding = new Padding(5);
            txt_cpno.RectColor = Color.FromArgb(230, 80, 80);
            txt_cpno.ShowText = false;
            txt_cpno.Size = new Size(239, 63);
            txt_cpno.Style = Sunny.UI.UIStyle.Custom;
            txt_cpno.TabIndex = 3;
            txt_cpno.TextAlignment = ContentAlignment.MiddleLeft;
            txt_cpno.Watermark = "";
            // 
            // lbl_cpno
            // 
            lbl_cpno.Font = new Font("宋体", 14F);
            lbl_cpno.Location = new Point(36, 15);
            lbl_cpno.Name = "lbl_cpno";
            lbl_cpno.RectColor = Color.FromArgb(230, 80, 80);
            lbl_cpno.Size = new Size(95, 34);
            lbl_cpno.Style = Sunny.UI.UIStyle.Custom;
            lbl_cpno.TabIndex = 2;
            lbl_cpno.Text = "先修课";
            // 
            // uiPanel1
            // 
            uiPanel1.Controls.Add(txt_cname);
            uiPanel1.Controls.Add(lbl_cname);
            uiPanel1.Dock = DockStyle.Top;
            uiPanel1.FillColor = Color.FromArgb(253, 243, 243);
            uiPanel1.FillColor2 = Color.FromArgb(253, 243, 243);
            uiPanel1.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiPanel1.Location = new Point(0, 95);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.RectColor = Color.FromArgb(230, 80, 80);
            uiPanel1.Size = new Size(389, 63);
            uiPanel1.Style = Sunny.UI.UIStyle.Custom;
            uiPanel1.TabIndex = 1;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // txt_cname
            // 
            txt_cname.Dock = DockStyle.Right;
            txt_cname.FillColor2 = Color.FromArgb(253, 243, 243);
            txt_cname.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txt_cname.Location = new Point(150, 0);
            txt_cname.Margin = new Padding(4, 5, 4, 5);
            txt_cname.MinimumSize = new Size(1, 16);
            txt_cname.Name = "txt_cname";
            txt_cname.Padding = new Padding(5);
            txt_cname.RectColor = Color.FromArgb(230, 80, 80);
            txt_cname.ShowText = false;
            txt_cname.Size = new Size(239, 63);
            txt_cname.Style = Sunny.UI.UIStyle.Custom;
            txt_cname.TabIndex = 2;
            txt_cname.TextAlignment = ContentAlignment.MiddleLeft;
            txt_cname.Watermark = "";
            // 
            // lbl_cname
            // 
            lbl_cname.Font = new Font("宋体", 14F);
            lbl_cname.Location = new Point(36, 15);
            lbl_cname.Name = "lbl_cname";
            lbl_cname.RectColor = Color.FromArgb(230, 80, 80);
            lbl_cname.Size = new Size(95, 34);
            lbl_cname.Style = Sunny.UI.UIStyle.Custom;
            lbl_cname.TabIndex = 1;
            lbl_cname.Text = "课程名";
            lbl_cname.Click += uiSmoothLabel2_Click;
            // 
            // pnl_option1
            // 
            pnl_option1.Controls.Add(txt_cno);
            pnl_option1.Controls.Add(lbl_cno);
            pnl_option1.Dock = DockStyle.Top;
            pnl_option1.FillColor = Color.FromArgb(253, 243, 243);
            pnl_option1.FillColor2 = Color.FromArgb(253, 243, 243);
            pnl_option1.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            pnl_option1.Location = new Point(0, 32);
            pnl_option1.Margin = new Padding(4, 5, 4, 5);
            pnl_option1.MinimumSize = new Size(1, 1);
            pnl_option1.Name = "pnl_option1";
            pnl_option1.RectColor = Color.FromArgb(230, 80, 80);
            pnl_option1.Size = new Size(389, 63);
            pnl_option1.Style = Sunny.UI.UIStyle.Custom;
            pnl_option1.TabIndex = 0;
            pnl_option1.Text = null;
            pnl_option1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // txt_cno
            // 
            txt_cno.ButtonFillColor = Color.FromArgb(230, 80, 80);
            txt_cno.ButtonFillHoverColor = Color.FromArgb(235, 115, 115);
            txt_cno.ButtonFillPressColor = Color.FromArgb(184, 64, 64);
            txt_cno.ButtonRectColor = Color.FromArgb(230, 80, 80);
            txt_cno.ButtonRectHoverColor = Color.FromArgb(235, 115, 115);
            txt_cno.ButtonRectPressColor = Color.FromArgb(184, 64, 64);
            txt_cno.ButtonStyleInherited = false;
            txt_cno.Dock = DockStyle.Right;
            txt_cno.FillColor2 = Color.FromArgb(253, 243, 243);
            txt_cno.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txt_cno.Location = new Point(150, 0);
            txt_cno.Margin = new Padding(4, 5, 4, 5);
            txt_cno.MinimumSize = new Size(1, 16);
            txt_cno.Name = "txt_cno";
            txt_cno.Padding = new Padding(5);
            txt_cno.RectColor = Color.FromArgb(230, 80, 80);
            txt_cno.ScrollBarColor = Color.FromArgb(230, 80, 80);
            txt_cno.ScrollBarStyleInherited = false;
            txt_cno.ShowText = false;
            txt_cno.Size = new Size(239, 63);
            txt_cno.Style = Sunny.UI.UIStyle.Custom;
            txt_cno.TabIndex = 1;
            txt_cno.TextAlignment = ContentAlignment.MiddleLeft;
            txt_cno.Watermark = "";
            // 
            // lbl_cno
            // 
            lbl_cno.Font = new Font("宋体", 14F);
            lbl_cno.Location = new Point(17, 24);
            lbl_cno.Name = "lbl_cno";
            lbl_cno.RectColor = Color.FromArgb(230, 80, 80);
            lbl_cno.Size = new Size(128, 34);
            lbl_cno.Style = Sunny.UI.UIStyle.Custom;
            lbl_cno.TabIndex = 0;
            lbl_cno.Text = "课程编号";
            // 
            // dgv_course
            // 
            dataGridViewCellStyle6.BackColor = Color.FromArgb(253, 243, 243);
            dgv_course.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            dgv_course.BackgroundColor = Color.FromArgb(253, 243, 243);
            dgv_course.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(230, 80, 80);
            dataGridViewCellStyle7.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(230, 80, 80);
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgv_course.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgv_course.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.White;
            dataGridViewCellStyle8.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(250, 220, 220);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgv_course.DefaultCellStyle = dataGridViewCellStyle8;
            dgv_course.Dock = DockStyle.Fill;
            dgv_course.EnableHeadersVisualStyles = false;
            dgv_course.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dgv_course.GridColor = Color.FromArgb(233, 104, 104);
            dgv_course.Location = new Point(0, 0);
            dgv_course.Name = "dgv_course";
            dgv_course.RectColor = Color.FromArgb(230, 80, 80);
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(253, 243, 243);
            dataGridViewCellStyle9.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(230, 80, 80);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dgv_course.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgv_course.RowHeadersWidth = 62;
            dataGridViewCellStyle10.BackColor = Color.White;
            dataGridViewCellStyle10.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dataGridViewCellStyle10.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(250, 220, 220);
            dataGridViewCellStyle10.SelectionForeColor = Color.FromArgb(48, 48, 48);
            dgv_course.RowsDefaultCellStyle = dataGridViewCellStyle10;
            dgv_course.ScrollBarBackColor = Color.FromArgb(253, 243, 243);
            dgv_course.ScrollBarColor = Color.FromArgb(230, 80, 80);
            dgv_course.ScrollBarRectColor = Color.FromArgb(230, 80, 80);
            dgv_course.ScrollBarStyleInherited = false;
            dgv_course.SelectedIndex = -1;
            dgv_course.Size = new Size(1016, 315);
            dgv_course.StripeOddColor = Color.FromArgb(253, 243, 243);
            dgv_course.Style = Sunny.UI.UIStyle.Custom;
            dgv_course.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1217, 697);
            ControlBoxFillHoverColor = Color.FromArgb(235, 115, 115);
            Controls.Add(tcm_system);
            MaximumSize = new Size(2560, 1600);
            Name = "MainForm";
            RectColor = Color.FromArgb(230, 80, 80);
            ShowFullScreen = true;
            Style = Sunny.UI.UIStyle.Custom;
            Text = "教务查询系统";
            TextAlignment = StringAlignment.Center;
            TitleColor = Color.FromArgb(230, 80, 80);
            TitleFont = new Font("宋体", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            ZoomScaleRect = new Rectangle(22, 22, 800, 450);
            Load += MainForm_Load;
            tcm_system.ResumeLayout(false);
            tpg_stu.ResumeLayout(false);
            pnl_stu.ResumeLayout(false);
            cbg_stu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_stu).EndInit();
            tbg_course.ResumeLayout(false);
            uiSplitContainer1.Panel1.ResumeLayout(false);
            uiSplitContainer1.Panel2.ResumeLayout(false);
            (uiSplitContainer1).EndInit();
            uiSplitContainer1.ResumeLayout(false);
            uiPanel3.ResumeLayout(false);
            cbg_course_select_option.ResumeLayout(false);
            uiPanel6.ResumeLayout(false);
            uiPanel4.ResumeLayout(false);
            uiPanel2.ResumeLayout(false);
            uiPanel1.ResumeLayout(false);
            pnl_option1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_course).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PageSetupDialog pageSetupDialog1;
        private Sunny.UI.UITabControlMenu tcm_system;
        private TabPage tpg_stu;
        private TabPage tbg_course;
        private Sunny.UI.UICheckBoxGroup cbg_stu;
        private Sunny.UI.UIDataGridView dgv_stu;
        private Sunny.UI.UISmoothLabel lbl_stu_sno;
        private Sunny.UI.UIPanel pnl_stu;
        private Sunny.UI.UITextBox txt_stu_sno;
        private Sunny.UI.UITextBox txt_sdept;
        private Sunny.UI.UITextBox txt_sname;
        private Sunny.UI.UIButton btn_update;
        private Sunny.UI.UIButton btn_select;
        private Sunny.UI.UITextBox txt_sage;
        private Sunny.UI.UIRadioButton rbt_stuinfo;
        private Sunny.UI.UICheckBox chb_like;
        private Sunny.UI.UIRadioButton rbt_stu_grade;
        private Sunny.UI.UIRadioButton rdb_ssex_female;
        private Sunny.UI.UIRadioButton rdb_ssex_male;
        private Sunny.UI.UISplitContainer uiSplitContainer1;
        private Sunny.UI.UIDataGridView dgv_course;
        private Sunny.UI.UICheckBoxGroup cbg_course_select_option;
        private Sunny.UI.UIPanel uiPanel2;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UIPanel pnl_option1;
        private Sunny.UI.UIPanel uiPanel3;
        private Sunny.UI.UIPanel uiPanel4;
        private Sunny.UI.UISmoothLabel lbl_credit;
        private Sunny.UI.UISmoothLabel lbl_cpno;
        private Sunny.UI.UISmoothLabel lbl_cname;
        private Sunny.UI.UISmoothLabel lbl_cno;
        private Sunny.UI.UIComboBox cbb_credit;
        private Sunny.UI.UITextBox txt_cpno;
        private Sunny.UI.UITextBox txt_cname;
        private Sunny.UI.UITextBox txt_cno;
        private Sunny.UI.UIButton btn_cour_update;
        private Sunny.UI.UIButton btn_cour_select;
        private Sunny.UI.UIPanel uiPanel6;
        private Sunny.UI.UIBarChart uiBarChart1;
        private Sunny.UI.UIPanel uiPanel5;
    }
}
