namespace WindowsFormsApp1
{
    partial class Home
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.TabPage tabPageStuInfo;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            this.label1 = new System.Windows.Forms.Label();
            this.cklIntro = new System.Windows.Forms.CheckedListBox();
            this.btnPicture = new System.Windows.Forms.Button();
            this.lblBirthday = new System.Windows.Forms.Label();
            this.dtpBirthday = new System.Windows.Forms.DateTimePicker();
            this.btnModify = new System.Windows.Forms.Button();
            this.rdoFemale = new System.Windows.Forms.RadioButton();
            this.rdoMale = new System.Windows.Forms.RadioButton();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.ptbStu = new System.Windows.Forms.PictureBox();
            this.gbInterest = new System.Windows.Forms.GroupBox();
            this.chkBasketBall = new System.Windows.Forms.CheckBox();
            this.chkRap = new System.Windows.Forms.CheckBox();
            this.chkDance = new System.Windows.Forms.CheckBox();
            this.chkSing = new System.Windows.Forms.CheckBox();
            this.txtStuHome = new System.Windows.Forms.TextBox();
            this.txtStuAge = new System.Windows.Forms.TextBox();
            this.txtStuName = new System.Windows.Forms.TextBox();
            this.lblHome = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblStuGender = new System.Windows.Forms.Label();
            this.lblStuName = new System.Windows.Forms.Label();
            this.tabInfo = new System.Windows.Forms.TabControl();
            this.tabPageClassInfo = new System.Windows.Forms.TabPage();
            this.lblInterestClass = new System.Windows.Forms.Label();
            this.lstStuInterestClass = new System.Windows.Forms.ListBox();
            this.lstInterestClass = new System.Windows.Forms.ListBox();
            this.lblSelectedClass = new System.Windows.Forms.Label();
            this.lblAvailableClass = new System.Windows.Forms.Label();
            this.lstStuClass = new System.Windows.Forms.ListBox();
            this.btnExit2 = new System.Windows.Forms.Button();
            this.btnConfirm2 = new System.Windows.Forms.Button();
            this.lstClass = new System.Windows.Forms.ListBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.cmbMajor = new System.Windows.Forms.ComboBox();
            this.lblMajor = new System.Windows.Forms.Label();
            this.errorNull = new System.Windows.Forms.ErrorProvider(this.components);
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.tabStuFamily = new System.Windows.Forms.TabPage();
            this.tabStuContact = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.名字 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.关系 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.职位 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.出生日期 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTel = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblQQ = new System.Windows.Forms.Label();
            this.lblWechat = new System.Windows.Forms.Label();
            this.txtTel = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtQQ = new System.Windows.Forms.TextBox();
            this.txtWechat = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.tabConfirm = new System.Windows.Forms.TabPage();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            tabPageStuInfo = new System.Windows.Forms.TabPage();
            tabPageStuInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbStu)).BeginInit();
            this.gbInterest.SuspendLayout();
            this.tabInfo.SuspendLayout();
            this.tabPageClassInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorNull)).BeginInit();
            this.tabStuFamily.SuspendLayout();
            this.tabStuContact.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabConfirm.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabPageStuInfo
            // 
            tabPageStuInfo.BackColor = System.Drawing.Color.Transparent;
            tabPageStuInfo.Controls.Add(this.label1);
            tabPageStuInfo.Controls.Add(this.cklIntro);
            tabPageStuInfo.Controls.Add(this.btnPicture);
            tabPageStuInfo.Controls.Add(this.lblBirthday);
            tabPageStuInfo.Controls.Add(this.dtpBirthday);
            tabPageStuInfo.Controls.Add(this.btnModify);
            tabPageStuInfo.Controls.Add(this.rdoFemale);
            tabPageStuInfo.Controls.Add(this.rdoMale);
            tabPageStuInfo.Controls.Add(this.btnExit);
            tabPageStuInfo.Controls.Add(this.btnConfirm);
            tabPageStuInfo.Controls.Add(this.ptbStu);
            tabPageStuInfo.Controls.Add(this.gbInterest);
            tabPageStuInfo.Controls.Add(this.txtStuHome);
            tabPageStuInfo.Controls.Add(this.txtStuAge);
            tabPageStuInfo.Controls.Add(this.txtStuName);
            tabPageStuInfo.Controls.Add(this.lblHome);
            tabPageStuInfo.Controls.Add(this.lblAge);
            tabPageStuInfo.Controls.Add(this.lblStuGender);
            tabPageStuInfo.Controls.Add(this.lblStuName);
            tabPageStuInfo.Location = new System.Drawing.Point(4, 28);
            tabPageStuInfo.Name = "tabPageStuInfo";
            tabPageStuInfo.Padding = new System.Windows.Forms.Padding(3);
            tabPageStuInfo.Size = new System.Drawing.Size(815, 613);
            tabPageStuInfo.TabIndex = 0;
            tabPageStuInfo.Text = "学生信息";
            tabPageStuInfo.Click += new System.EventHandler(this.tabStuInfo_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(415, 273);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 28);
            this.label1.TabIndex = 19;
            this.label1.Text = "简介";
            // 
            // cklIntro
            // 
            this.cklIntro.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cklIntro.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cklIntro.FormattingEnabled = true;
            this.cklIntro.Items.AddRange(new object[] {
            "党员",
            "练习时长两年半",
            "优秀共青团员",
            "优秀班干部"});
            this.cklIntro.Location = new System.Drawing.Point(420, 315);
            this.cklIntro.Name = "cklIntro";
            this.cklIntro.Size = new System.Drawing.Size(306, 150);
            this.cklIntro.TabIndex = 18;
            // 
            // btnPicture
            // 
            this.btnPicture.Location = new System.Drawing.Point(664, 269);
            this.btnPicture.Name = "btnPicture";
            this.btnPicture.Size = new System.Drawing.Size(100, 32);
            this.btnPicture.TabIndex = 17;
            this.btnPicture.Text = "选择图片";
            this.btnPicture.UseVisualStyleBackColor = true;
            this.btnPicture.Click += new System.EventHandler(this.btnPicture_Click);
            // 
            // lblBirthday
            // 
            this.lblBirthday.AutoSize = true;
            this.lblBirthday.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblBirthday.Location = new System.Drawing.Point(101, 215);
            this.lblBirthday.Name = "lblBirthday";
            this.lblBirthday.Size = new System.Drawing.Size(54, 28);
            this.lblBirthday.TabIndex = 16;
            this.lblBirthday.Text = "生日";
            // 
            // dtpBirthday
            // 
            this.dtpBirthday.Location = new System.Drawing.Point(169, 215);
            this.dtpBirthday.Name = "dtpBirthday";
            this.dtpBirthday.Size = new System.Drawing.Size(200, 28);
            this.dtpBirthday.TabIndex = 15;
            // 
            // btnModify
            // 
            this.btnModify.Location = new System.Drawing.Point(194, 510);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(94, 33);
            this.btnModify.TabIndex = 14;
            this.btnModify.Text = "修改";
            this.btnModify.UseVisualStyleBackColor = true;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // rdoFemale
            // 
            this.rdoFemale.AutoSize = true;
            this.rdoFemale.Location = new System.Drawing.Point(505, 104);
            this.rdoFemale.Name = "rdoFemale";
            this.rdoFemale.Size = new System.Drawing.Size(51, 22);
            this.rdoFemale.TabIndex = 13;
            this.rdoFemale.TabStop = true;
            this.rdoFemale.Text = "女";
            this.rdoFemale.UseVisualStyleBackColor = true;
            // 
            // rdoMale
            // 
            this.rdoMale.AutoSize = true;
            this.rdoMale.Location = new System.Drawing.Point(438, 104);
            this.rdoMale.Name = "rdoMale";
            this.rdoMale.Size = new System.Drawing.Size(51, 22);
            this.rdoMale.TabIndex = 12;
            this.rdoMale.TabStop = true;
            this.rdoMale.Text = "男";
            this.rdoMale.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(524, 510);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(94, 33);
            this.btnExit.TabIndex = 11;
            this.btnExit.Text = "退出";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnConfirm
            // 
            this.btnConfirm.Location = new System.Drawing.Point(359, 511);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(94, 32);
            this.btnConfirm.TabIndex = 10;
            this.btnConfirm.Text = "保存";
            this.btnConfirm.UseVisualStyleBackColor = true;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // ptbStu
            // 
            this.ptbStu.Image = ((System.Drawing.Image)(resources.GetObject("ptbStu.Image")));
            this.ptbStu.Location = new System.Drawing.Point(591, 66);
            this.ptbStu.Name = "ptbStu";
            this.ptbStu.Size = new System.Drawing.Size(173, 197);
            this.ptbStu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ptbStu.TabIndex = 9;
            this.ptbStu.TabStop = false;
            this.ptbStu.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // gbInterest
            // 
            this.gbInterest.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gbInterest.Controls.Add(this.chkBasketBall);
            this.gbInterest.Controls.Add(this.chkRap);
            this.gbInterest.Controls.Add(this.chkDance);
            this.gbInterest.Controls.Add(this.chkSing);
            this.gbInterest.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.gbInterest.Location = new System.Drawing.Point(106, 269);
            this.gbInterest.Name = "gbInterest";
            this.gbInterest.Size = new System.Drawing.Size(253, 195);
            this.gbInterest.TabIndex = 8;
            this.gbInterest.TabStop = false;
            this.gbInterest.Text = "爱好";
            // 
            // chkBasketBall
            // 
            this.chkBasketBall.AutoSize = true;
            this.chkBasketBall.Location = new System.Drawing.Point(30, 113);
            this.chkBasketBall.Name = "chkBasketBall";
            this.chkBasketBall.Size = new System.Drawing.Size(77, 32);
            this.chkBasketBall.TabIndex = 3;
            this.chkBasketBall.Text = "Rap";
            this.chkBasketBall.UseVisualStyleBackColor = true;
            // 
            // chkRap
            // 
            this.chkRap.AutoSize = true;
            this.chkRap.Location = new System.Drawing.Point(130, 113);
            this.chkRap.Name = "chkRap";
            this.chkRap.Size = new System.Drawing.Size(80, 32);
            this.chkRap.TabIndex = 2;
            this.chkRap.Text = "篮球";
            this.chkRap.UseVisualStyleBackColor = true;
            // 
            // chkDance
            // 
            this.chkDance.AutoSize = true;
            this.chkDance.Location = new System.Drawing.Point(130, 46);
            this.chkDance.Name = "chkDance";
            this.chkDance.Size = new System.Drawing.Size(59, 32);
            this.chkDance.TabIndex = 1;
            this.chkDance.Text = "跳";
            this.chkDance.UseVisualStyleBackColor = true;
            // 
            // chkSing
            // 
            this.chkSing.AutoSize = true;
            this.chkSing.Location = new System.Drawing.Point(30, 46);
            this.chkSing.Name = "chkSing";
            this.chkSing.Size = new System.Drawing.Size(59, 32);
            this.chkSing.TabIndex = 0;
            this.chkSing.Text = "唱";
            this.chkSing.UseVisualStyleBackColor = true;
            // 
            // txtStuHome
            // 
            this.txtStuHome.BackColor = System.Drawing.SystemColors.Info;
            this.txtStuHome.Location = new System.Drawing.Point(438, 166);
            this.txtStuHome.Name = "txtStuHome";
            this.txtStuHome.Size = new System.Drawing.Size(100, 28);
            this.txtStuHome.TabIndex = 7;
            this.txtStuHome.Text = "美国洛杉矶";
            this.txtStuHome.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // txtStuAge
            // 
            this.txtStuAge.BackColor = System.Drawing.SystemColors.Info;
            this.txtStuAge.Location = new System.Drawing.Point(169, 162);
            this.txtStuAge.Name = "txtStuAge";
            this.txtStuAge.Size = new System.Drawing.Size(100, 28);
            this.txtStuAge.TabIndex = 6;
            // 
            // txtStuName
            // 
            this.txtStuName.BackColor = System.Drawing.SystemColors.Info;
            this.txtStuName.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtStuName.Location = new System.Drawing.Point(169, 104);
            this.txtStuName.Name = "txtStuName";
            this.txtStuName.Size = new System.Drawing.Size(100, 28);
            this.txtStuName.TabIndex = 4;
            this.txtStuName.Text = "蔡徐坤";
            // 
            // lblHome
            // 
            this.lblHome.AutoSize = true;
            this.lblHome.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblHome.Location = new System.Drawing.Point(354, 165);
            this.lblHome.Name = "lblHome";
            this.lblHome.Size = new System.Drawing.Size(54, 28);
            this.lblHome.TabIndex = 3;
            this.lblHome.Text = "籍贯";
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblAge.Location = new System.Drawing.Point(101, 162);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(54, 28);
            this.lblAge.TabIndex = 2;
            this.lblAge.Text = "年龄";
            // 
            // lblStuGender
            // 
            this.lblStuGender.AutoSize = true;
            this.lblStuGender.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStuGender.Location = new System.Drawing.Point(354, 100);
            this.lblStuGender.Name = "lblStuGender";
            this.lblStuGender.Size = new System.Drawing.Size(54, 28);
            this.lblStuGender.TabIndex = 1;
            this.lblStuGender.Text = "性别";
            // 
            // lblStuName
            // 
            this.lblStuName.AutoSize = true;
            this.lblStuName.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStuName.Location = new System.Drawing.Point(101, 99);
            this.lblStuName.Name = "lblStuName";
            this.lblStuName.Size = new System.Drawing.Size(54, 28);
            this.lblStuName.TabIndex = 0;
            this.lblStuName.Text = "姓名";
            // 
            // tabInfo
            // 
            this.tabInfo.Controls.Add(tabPageStuInfo);
            this.tabInfo.Controls.Add(this.tabPageClassInfo);
            this.tabInfo.Controls.Add(this.tabStuFamily);
            this.tabInfo.Controls.Add(this.tabStuContact);
            this.tabInfo.Controls.Add(this.tabConfirm);
            this.tabInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabInfo.Location = new System.Drawing.Point(0, 0);
            this.tabInfo.Name = "tabInfo";
            this.tabInfo.SelectedIndex = 0;
            this.tabInfo.Size = new System.Drawing.Size(823, 645);
            this.tabInfo.TabIndex = 0;
            // 
            // tabPageClassInfo
            // 
            this.tabPageClassInfo.Controls.Add(this.lblInterestClass);
            this.tabPageClassInfo.Controls.Add(this.lstStuInterestClass);
            this.tabPageClassInfo.Controls.Add(this.lstInterestClass);
            this.tabPageClassInfo.Controls.Add(this.lblSelectedClass);
            this.tabPageClassInfo.Controls.Add(this.lblAvailableClass);
            this.tabPageClassInfo.Controls.Add(this.lstStuClass);
            this.tabPageClassInfo.Controls.Add(this.btnExit2);
            this.tabPageClassInfo.Controls.Add(this.btnConfirm2);
            this.tabPageClassInfo.Controls.Add(this.lstClass);
            this.tabPageClassInfo.Controls.Add(this.lblClass);
            this.tabPageClassInfo.Controls.Add(this.cmbMajor);
            this.tabPageClassInfo.Controls.Add(this.lblMajor);
            this.tabPageClassInfo.Location = new System.Drawing.Point(4, 28);
            this.tabPageClassInfo.Name = "tabPageClassInfo";
            this.tabPageClassInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageClassInfo.Size = new System.Drawing.Size(815, 613);
            this.tabPageClassInfo.TabIndex = 1;
            this.tabPageClassInfo.Text = "课程信息";
            this.tabPageClassInfo.UseVisualStyleBackColor = true;
            this.tabPageClassInfo.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // lblInterestClass
            // 
            this.lblInterestClass.AutoSize = true;
            this.lblInterestClass.Location = new System.Drawing.Point(103, 351);
            this.lblInterestClass.Name = "lblInterestClass";
            this.lblInterestClass.Size = new System.Drawing.Size(80, 18);
            this.lblInterestClass.TabIndex = 15;
            this.lblInterestClass.Text = "通识课程";
            // 
            // lstStuInterestClass
            // 
            this.lstStuInterestClass.AllowDrop = true;
            this.lstStuInterestClass.FormattingEnabled = true;
            this.lstStuInterestClass.ItemHeight = 18;
            this.lstStuInterestClass.Location = new System.Drawing.Point(474, 351);
            this.lstStuInterestClass.Name = "lstStuInterestClass";
            this.lstStuInterestClass.Size = new System.Drawing.Size(216, 130);
            this.lstStuInterestClass.TabIndex = 14;
            // 
            // lstInterestClass
            // 
            this.lstInterestClass.AllowDrop = true;
            this.lstInterestClass.BackColor = System.Drawing.SystemColors.Info;
            this.lstInterestClass.ForeColor = System.Drawing.SystemColors.InfoText;
            this.lstInterestClass.FormattingEnabled = true;
            this.lstInterestClass.ItemHeight = 18;
            this.lstInterestClass.Items.AddRange(new object[] {
            "西方戏剧鉴赏",
            "当代政府与市场",
            "中国古代书法",
            "给海洋做CT",
            "食品安全与健康",
            "关于乳制品你所不知道的",
            "恋爱与婚姻",
            "论语导读",
            "微生物科技与生活"});
            this.lstInterestClass.Location = new System.Drawing.Point(219, 351);
            this.lstInterestClass.Name = "lstInterestClass";
            this.lstInterestClass.Size = new System.Drawing.Size(206, 130);
            this.lstInterestClass.TabIndex = 13;
            // 
            // lblSelectedClass
            // 
            this.lblSelectedClass.AutoSize = true;
            this.lblSelectedClass.Location = new System.Drawing.Point(532, 144);
            this.lblSelectedClass.Name = "lblSelectedClass";
            this.lblSelectedClass.Size = new System.Drawing.Size(80, 18);
            this.lblSelectedClass.TabIndex = 12;
            this.lblSelectedClass.Text = "已选课程";
            // 
            // lblAvailableClass
            // 
            this.lblAvailableClass.AutoSize = true;
            this.lblAvailableClass.Location = new System.Drawing.Point(279, 144);
            this.lblAvailableClass.Name = "lblAvailableClass";
            this.lblAvailableClass.Size = new System.Drawing.Size(80, 18);
            this.lblAvailableClass.TabIndex = 11;
            this.lblAvailableClass.Text = "可选课程";
            // 
            // lstStuClass
            // 
            this.lstStuClass.AllowDrop = true;
            this.lstStuClass.FormattingEnabled = true;
            this.lstStuClass.ItemHeight = 18;
            this.lstStuClass.Location = new System.Drawing.Point(474, 168);
            this.lstStuClass.Name = "lstStuClass";
            this.lstStuClass.Size = new System.Drawing.Size(216, 130);
            this.lstStuClass.TabIndex = 8;
            this.lstStuClass.SelectedIndexChanged += new System.EventHandler(this.lstStuClass_SelectedIndexChanged);
            // 
            // btnExit2
            // 
            this.btnExit2.Location = new System.Drawing.Point(486, 533);
            this.btnExit2.Name = "btnExit2";
            this.btnExit2.Size = new System.Drawing.Size(88, 38);
            this.btnExit2.TabIndex = 7;
            this.btnExit2.Text = "退出";
            this.btnExit2.UseVisualStyleBackColor = true;
            this.btnExit2.Click += new System.EventHandler(this.btnExit2_Click);
            // 
            // btnConfirm2
            // 
            this.btnConfirm2.Location = new System.Drawing.Point(282, 534);
            this.btnConfirm2.Name = "btnConfirm2";
            this.btnConfirm2.Size = new System.Drawing.Size(100, 37);
            this.btnConfirm2.TabIndex = 6;
            this.btnConfirm2.Text = "确认";
            this.btnConfirm2.UseVisualStyleBackColor = true;
            this.btnConfirm2.Click += new System.EventHandler(this.btnConfirm2_Click);
            // 
            // lstClass
            // 
            this.lstClass.AllowDrop = true;
            this.lstClass.BackColor = System.Drawing.SystemColors.Info;
            this.lstClass.ForeColor = System.Drawing.SystemColors.InfoText;
            this.lstClass.FormattingEnabled = true;
            this.lstClass.ItemHeight = 18;
            this.lstClass.Location = new System.Drawing.Point(219, 168);
            this.lstClass.Name = "lstClass";
            this.lstClass.Size = new System.Drawing.Size(206, 130);
            this.lstClass.TabIndex = 3;
            this.lstClass.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.Location = new System.Drawing.Point(100, 168);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(80, 18);
            this.lblClass.TabIndex = 2;
            this.lblClass.Text = "专业课程";
            // 
            // cmbMajor
            // 
            this.cmbMajor.AllowDrop = true;
            this.cmbMajor.BackColor = System.Drawing.SystemColors.Info;
            this.cmbMajor.FormattingEnabled = true;
            this.cmbMajor.Items.AddRange(new object[] {
            "计算机科学与技术",
            "软件工程",
            "网络空间安全",
            "智能科学与技术",
            "偶像练习生"});
            this.cmbMajor.Location = new System.Drawing.Point(219, 75);
            this.cmbMajor.Name = "cmbMajor";
            this.cmbMajor.Size = new System.Drawing.Size(297, 26);
            this.cmbMajor.TabIndex = 1;
            this.cmbMajor.SelectedIndexChanged += new System.EventHandler(this.cmbMajor_SelectedIndexChanged);
            // 
            // lblMajor
            // 
            this.lblMajor.AutoSize = true;
            this.lblMajor.Location = new System.Drawing.Point(136, 78);
            this.lblMajor.Name = "lblMajor";
            this.lblMajor.Size = new System.Drawing.Size(44, 18);
            this.lblMajor.TabIndex = 0;
            this.lblMajor.Text = "专业";
            // 
            // errorNull
            // 
            this.errorNull.ContainerControl = this;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // tabStuFamily
            // 
            this.tabStuFamily.Controls.Add(this.button2);
            this.tabStuFamily.Controls.Add(this.button1);
            this.tabStuFamily.Controls.Add(this.dataGridView1);
            this.tabStuFamily.Location = new System.Drawing.Point(4, 28);
            this.tabStuFamily.Name = "tabStuFamily";
            this.tabStuFamily.Padding = new System.Windows.Forms.Padding(3);
            this.tabStuFamily.Size = new System.Drawing.Size(815, 613);
            this.tabStuFamily.TabIndex = 2;
            this.tabStuFamily.Text = "家庭关系";
            this.tabStuFamily.UseVisualStyleBackColor = true;
            // 
            // tabStuContact
            // 
            this.tabStuContact.Controls.Add(this.button4);
            this.tabStuContact.Controls.Add(this.button3);
            this.tabStuContact.Controls.Add(this.txtWechat);
            this.tabStuContact.Controls.Add(this.txtQQ);
            this.tabStuContact.Controls.Add(this.txtEmail);
            this.tabStuContact.Controls.Add(this.txtTel);
            this.tabStuContact.Controls.Add(this.lblWechat);
            this.tabStuContact.Controls.Add(this.lblQQ);
            this.tabStuContact.Controls.Add(this.lblEmail);
            this.tabStuContact.Controls.Add(this.lblTel);
            this.tabStuContact.Location = new System.Drawing.Point(4, 28);
            this.tabStuContact.Name = "tabStuContact";
            this.tabStuContact.Padding = new System.Windows.Forms.Padding(3);
            this.tabStuContact.Size = new System.Drawing.Size(815, 613);
            this.tabStuContact.TabIndex = 3;
            this.tabStuContact.Text = "联系方式";
            this.tabStuContact.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.名字,
            this.关系,
            this.职位,
            this.出生日期});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 30;
            this.dataGridView1.Size = new System.Drawing.Size(809, 607);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // 名字
            // 
            this.名字.HeaderText = "姓名";
            this.名字.MinimumWidth = 8;
            this.名字.Name = "名字";
            this.名字.Width = 70;
            // 
            // 关系
            // 
            this.关系.HeaderText = "关系";
            this.关系.MinimumWidth = 8;
            this.关系.Name = "关系";
            this.关系.Width = 50;
            // 
            // 职位
            // 
            this.职位.HeaderText = "职位";
            this.职位.MinimumWidth = 8;
            this.职位.Name = "职位";
            this.职位.Width = 150;
            // 
            // 出生日期
            // 
            this.出生日期.HeaderText = "出生日期";
            this.出生日期.MinimumWidth = 8;
            this.出生日期.Name = "出生日期";
            this.出生日期.Width = 200;
            // 
            // lblTel
            // 
            this.lblTel.AutoSize = true;
            this.lblTel.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTel.Location = new System.Drawing.Point(147, 118);
            this.lblTel.Name = "lblTel";
            this.lblTel.Size = new System.Drawing.Size(134, 31);
            this.lblTel.TabIndex = 0;
            this.lblTel.Text = "电话号码：";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblEmail.Location = new System.Drawing.Point(195, 209);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(86, 31);
            this.lblEmail.TabIndex = 1;
            this.lblEmail.Text = "邮箱：";
            // 
            // lblQQ
            // 
            this.lblQQ.AutoSize = true;
            this.lblQQ.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblQQ.Location = new System.Drawing.Point(203, 287);
            this.lblQQ.Name = "lblQQ";
            this.lblQQ.Size = new System.Drawing.Size(78, 31);
            this.lblQQ.TabIndex = 2;
            this.lblQQ.Text = "QQ：";
            // 
            // lblWechat
            // 
            this.lblWechat.AutoSize = true;
            this.lblWechat.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblWechat.Location = new System.Drawing.Point(195, 378);
            this.lblWechat.Name = "lblWechat";
            this.lblWechat.Size = new System.Drawing.Size(86, 31);
            this.lblWechat.TabIndex = 3;
            this.lblWechat.Text = "微信：";
            // 
            // txtTel
            // 
            this.txtTel.BackColor = System.Drawing.SystemColors.Info;
            this.txtTel.Location = new System.Drawing.Point(326, 118);
            this.txtTel.Name = "txtTel";
            this.txtTel.Size = new System.Drawing.Size(275, 28);
            this.txtTel.TabIndex = 4;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.SystemColors.Info;
            this.txtEmail.Location = new System.Drawing.Point(326, 216);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(275, 28);
            this.txtEmail.TabIndex = 5;
            // 
            // txtQQ
            // 
            this.txtQQ.BackColor = System.Drawing.SystemColors.Info;
            this.txtQQ.Location = new System.Drawing.Point(326, 294);
            this.txtQQ.Name = "txtQQ";
            this.txtQQ.Size = new System.Drawing.Size(275, 28);
            this.txtQQ.TabIndex = 6;
            // 
            // txtWechat
            // 
            this.txtWechat.BackColor = System.Drawing.SystemColors.Info;
            this.txtWechat.Location = new System.Drawing.Point(326, 378);
            this.txtWechat.Name = "txtWechat";
            this.txtWechat.Size = new System.Drawing.Size(275, 28);
            this.txtWechat.TabIndex = 7;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(458, 524);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 37);
            this.button1.TabIndex = 7;
            this.button1.Text = "确认";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(249, 524);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(109, 37);
            this.button2.TabIndex = 15;
            this.button2.Text = "修改";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // tabConfirm
            // 
            this.tabConfirm.Controls.Add(this.button6);
            this.tabConfirm.Controls.Add(this.button5);
            this.tabConfirm.Controls.Add(this.lblInfo);
            this.tabConfirm.Location = new System.Drawing.Point(4, 28);
            this.tabConfirm.Name = "tabConfirm";
            this.tabConfirm.Padding = new System.Windows.Forms.Padding(3);
            this.tabConfirm.Size = new System.Drawing.Size(815, 613);
            this.tabConfirm.TabIndex = 4;
            this.tabConfirm.Text = "信息确认";
            this.tabConfirm.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(209, 507);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(109, 37);
            this.button3.TabIndex = 16;
            this.button3.Text = "修改";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(472, 507);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(100, 37);
            this.button4.TabIndex = 17;
            this.button4.Text = "确认";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // lblInfo
            // 
            this.lblInfo.BackColor = System.Drawing.SystemColors.Info;
            this.lblInfo.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblInfo.Location = new System.Drawing.Point(92, 27);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(617, 429);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "label2";
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(234, 513);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(100, 37);
            this.button5.TabIndex = 18;
            this.button5.Text = "更新";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(469, 513);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(100, 37);
            this.button6.TabIndex = 19;
            this.button6.Text = "提交";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(823, 645);
            this.Controls.Add(this.tabInfo);
            this.Name = "Home";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "学生基本档案";
            tabPageStuInfo.ResumeLayout(false);
            tabPageStuInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbStu)).EndInit();
            this.gbInterest.ResumeLayout(false);
            this.gbInterest.PerformLayout();
            this.tabInfo.ResumeLayout(false);
            this.tabPageClassInfo.ResumeLayout(false);
            this.tabPageClassInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorNull)).EndInit();
            this.tabStuFamily.ResumeLayout(false);
            this.tabStuContact.ResumeLayout(false);
            this.tabStuContact.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabConfirm.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabInfo;
        private System.Windows.Forms.TabPage tabPageClassInfo;
        private System.Windows.Forms.Label lblHome;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblStuGender;
        private System.Windows.Forms.Label lblStuName;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.PictureBox ptbStu;
        private System.Windows.Forms.GroupBox gbInterest;
        private System.Windows.Forms.TextBox txtStuHome;
        private System.Windows.Forms.TextBox txtStuAge;
        private System.Windows.Forms.TextBox txtStuName;
        private System.Windows.Forms.RadioButton rdoFemale;
        private System.Windows.Forms.RadioButton rdoMale;
        private System.Windows.Forms.CheckBox chkBasketBall;
        private System.Windows.Forms.CheckBox chkRap;
        private System.Windows.Forms.CheckBox chkDance;
        private System.Windows.Forms.CheckBox chkSing;
        private System.Windows.Forms.ListBox lstClass;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ComboBox cmbMajor;
        private System.Windows.Forms.Label lblMajor;
        private System.Windows.Forms.ErrorProvider errorNull;
        private System.Windows.Forms.Button btnExit2;
        private System.Windows.Forms.Button btnConfirm2;
        private System.Windows.Forms.Button btnModify;
        private System.Windows.Forms.ListBox lstStuClass;
        private System.Windows.Forms.Label lblBirthday;
        private System.Windows.Forms.DateTimePicker dtpBirthday;
        private System.Windows.Forms.Label lblSelectedClass;
        private System.Windows.Forms.Label lblAvailableClass;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btnPicture;
        private System.Windows.Forms.CheckedListBox cklIntro;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblInterestClass;
        private System.Windows.Forms.ListBox lstStuInterestClass;
        private System.Windows.Forms.ListBox lstInterestClass;
        private System.Windows.Forms.TabPage tabStuFamily;
        private System.Windows.Forms.TabPage tabStuContact;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn 名字;
        private System.Windows.Forms.DataGridViewTextBoxColumn 关系;
        private System.Windows.Forms.DataGridViewTextBoxColumn 职位;
        private System.Windows.Forms.DataGridViewTextBoxColumn 出生日期;
        private System.Windows.Forms.TextBox txtWechat;
        private System.Windows.Forms.TextBox txtQQ;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtTel;
        private System.Windows.Forms.Label lblWechat;
        private System.Windows.Forms.Label lblQQ;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblTel;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TabPage tabConfirm;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
    }
}