namespace Bookmanager
{
    partial class FLogin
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
            txtUsername = new Sunny.UI.UITextBox();
            txtPasswd = new Sunny.UI.UITextBox();
            lblusername = new Sunny.UI.UILabel();
            lblpasswd = new Sunny.UI.UILabel();
            btnLogin = new Sunny.UI.UIButton();
            uiStyleManager1 = new Sunny.UI.UIStyleManager(components);
            btnExit = new Sunny.UI.UIButton();
            uiAvatar1 = new Sunny.UI.UIAvatar();
            lblTitle = new Sunny.UI.UILabel();
            uiLinkLabel1 = new Sunny.UI.UILinkLabel();
            avaPasswdVis = new Sunny.UI.UIAvatar();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txtUsername.Location = new Point(286, 170);
            txtUsername.Margin = new Padding(4, 5, 4, 5);
            txtUsername.MinimumSize = new Size(1, 16);
            txtUsername.Name = "txtUsername";
            txtUsername.Padding = new Padding(5);
            txtUsername.Radius = 15;
            txtUsername.ShowText = false;
            txtUsername.Size = new Size(305, 44);
            txtUsername.TabIndex = 0;
            txtUsername.TextAlignment = ContentAlignment.MiddleLeft;
            txtUsername.Watermark = "";
            // 
            // txtPasswd
            // 
            txtPasswd.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txtPasswd.Location = new Point(286, 268);
            txtPasswd.Margin = new Padding(4, 5, 4, 5);
            txtPasswd.MinimumSize = new Size(1, 16);
            txtPasswd.Name = "txtPasswd";
            txtPasswd.Padding = new Padding(5);
            txtPasswd.PasswordChar = '*';
            txtPasswd.Radius = 15;
            txtPasswd.ShowText = false;
            txtPasswd.Size = new Size(305, 44);
            txtPasswd.TabIndex = 1;
            txtPasswd.TextAlignment = ContentAlignment.MiddleLeft;
            txtPasswd.Watermark = "";
            // 
            // lblusername
            // 
            lblusername.BackColor = Color.Transparent;
            lblusername.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblusername.ForeColor = Color.FromArgb(48, 48, 48);
            lblusername.Location = new Point(190, 180);
            lblusername.Name = "lblusername";
            lblusername.Size = new Size(70, 34);
            lblusername.TabIndex = 2;
            lblusername.Text = "账号";
            // 
            // lblpasswd
            // 
            lblpasswd.BackColor = Color.Transparent;
            lblpasswd.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblpasswd.ForeColor = Color.FromArgb(48, 48, 48);
            lblpasswd.Location = new Point(190, 278);
            lblpasswd.Name = "lblpasswd";
            lblpasswd.Size = new Size(70, 34);
            lblpasswd.TabIndex = 3;
            lblpasswd.Text = "密码";
            lblpasswd.Click += uiLabel2_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Transparent;
            btnLogin.FillColor = Color.FromArgb(110, 190, 40);
            btnLogin.FillColor2 = Color.FromArgb(110, 190, 40);
            btnLogin.FillHoverColor = Color.FromArgb(139, 203, 83);
            btnLogin.FillPressColor = Color.FromArgb(88, 152, 32);
            btnLogin.FillSelectedColor = Color.FromArgb(88, 152, 32);
            btnLogin.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btnLogin.LightColor = Color.FromArgb(245, 251, 241);
            btnLogin.Location = new Point(180, 423);
            btnLogin.MinimumSize = new Size(1, 1);
            btnLogin.Name = "btnLogin";
            btnLogin.Radius = 40;
            btnLogin.RectColor = Color.FromArgb(110, 190, 40);
            btnLogin.RectHoverColor = Color.FromArgb(139, 203, 83);
            btnLogin.RectPressColor = Color.FromArgb(88, 152, 32);
            btnLogin.RectSelectedColor = Color.FromArgb(88, 152, 32);
            btnLogin.Size = new Size(150, 52);
            btnLogin.Style = Sunny.UI.UIStyle.Custom;
            btnLogin.TabIndex = 4;
            btnLogin.Text = "登录";
            btnLogin.TipsFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btnLogin.Click += btnLogin_Click;
            // 
            // uiStyleManager1
            // 
            uiStyleManager1.MultiLanguageSupport = true;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Transparent;
            btnExit.FillColor = Color.FromArgb(110, 190, 40);
            btnExit.FillColor2 = Color.FromArgb(110, 190, 40);
            btnExit.FillHoverColor = Color.FromArgb(139, 203, 83);
            btnExit.FillPressColor = Color.FromArgb(88, 152, 32);
            btnExit.FillSelectedColor = Color.FromArgb(88, 152, 32);
            btnExit.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btnExit.LightColor = Color.FromArgb(245, 251, 241);
            btnExit.Location = new Point(487, 423);
            btnExit.MinimumSize = new Size(1, 1);
            btnExit.Name = "btnExit";
            btnExit.Radius = 40;
            btnExit.RectColor = Color.FromArgb(110, 190, 40);
            btnExit.RectHoverColor = Color.FromArgb(139, 203, 83);
            btnExit.RectPressColor = Color.FromArgb(88, 152, 32);
            btnExit.RectSelectedColor = Color.FromArgb(88, 152, 32);
            btnExit.Size = new Size(150, 52);
            btnExit.Style = Sunny.UI.UIStyle.Custom;
            btnExit.TabIndex = 5;
            btnExit.Text = "退出";
            btnExit.TipsFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            btnExit.Click += btnExit_Click;
            // 
            // uiAvatar1
            // 
            uiAvatar1.BackColor = Color.Transparent;
            uiAvatar1.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiAvatar1.Location = new Point(249, 57);
            uiAvatar1.MinimumSize = new Size(1, 1);
            uiAvatar1.Name = "uiAvatar1";
            uiAvatar1.Size = new Size(90, 90);
            uiAvatar1.TabIndex = 6;
            uiAvatar1.Text = "uiAvatar1";
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("微软雅黑", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(48, 48, 48);
            lblTitle.Location = new Point(345, 72);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(278, 53);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "欢迎登录";
            lblTitle.Click += uiLabel3_Click;
            // 
            // uiLinkLabel1
            // 
            uiLinkLabel1.ActiveLinkColor = Color.FromArgb(80, 160, 255);
            uiLinkLabel1.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiLinkLabel1.ForeColor = Color.DodgerBlue;
            uiLinkLabel1.ImageAlign = ContentAlignment.MiddleLeft;
            uiLinkLabel1.LinkBehavior = LinkBehavior.AlwaysUnderline;
            uiLinkLabel1.Location = new Point(286, 355);
            uiLinkLabel1.Name = "uiLinkLabel1";
            uiLinkLabel1.Size = new Size(265, 34);
            uiLinkLabel1.TabIndex = 8;
            uiLinkLabel1.TabStop = true;
            uiLinkLabel1.Text = "还没有账号，点击注册";
            uiLinkLabel1.VisitedLinkColor = Color.FromArgb(230, 80, 80);
            uiLinkLabel1.Click += uiLinkLabel1_Click;
            // 
            // avaPasswdVis
            // 
            avaPasswdVis.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            avaPasswdVis.Location = new Point(598, 268);
            avaPasswdVis.MinimumSize = new Size(1, 1);
            avaPasswdVis.Name = "avaPasswdVis";
            avaPasswdVis.Radius = 20;
            avaPasswdVis.Size = new Size(39, 44);
            avaPasswdVis.Symbol = 261550;
            avaPasswdVis.SymbolOffset = new Point(-6, 0);
            avaPasswdVis.TabIndex = 9;
            avaPasswdVis.MouseEnter += avaPasswdVis_MouseEnter;
            avaPasswdVis.MouseLeave += avaPasswdVis_MouseLeave;
            // 
            // FLogin
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 251, 241);
            ClientSize = new Size(798, 570);
            ControlBox = false;
            ControlBoxFillHoverColor = Color.FromArgb(139, 203, 83);
            Controls.Add(avaPasswdVis);
            Controls.Add(uiLinkLabel1);
            Controls.Add(lblTitle);
            Controls.Add(uiAvatar1);
            Controls.Add(btnExit);
            Controls.Add(btnLogin);
            Controls.Add(lblpasswd);
            Controls.Add(lblusername);
            Controls.Add(txtPasswd);
            Controls.Add(txtUsername);
            ExtendBox = true;
            ExtendSymbol = 65513;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FLogin";
            RectColor = Color.FromArgb(110, 190, 40);
            Style = Sunny.UI.UIStyle.Custom;
            Text = "登录界面";
            TitleColor = Color.FromArgb(110, 190, 40);
            ZoomScaleRect = new Rectangle(22, 22, 800, 450);
            Load += FLogin_Load;
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UITextBox txtUsername;
        private Sunny.UI.UITextBox txtPasswd;
        private Sunny.UI.UILabel lblusername;
        private Sunny.UI.UILabel lblpasswd;
        private Sunny.UI.UIButton btnLogin;
        private Sunny.UI.UIStyleManager uiStyleManager1;
        private Sunny.UI.UIButton btnExit;
        private Sunny.UI.UIAvatar uiAvatar1;
        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UILinkLabel uiLinkLabel1;
        private Sunny.UI.UIAvatar avaPasswdVis;
    }
}
