namespace Bookmanager
{
    partial class FRegis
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
            txtUsername = new Sunny.UI.UITextBox();
            txtPasswd = new Sunny.UI.UITextBox();
            txtNickname = new Sunny.UI.UITextBox();
            uiLabel1 = new Sunny.UI.UILabel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel3 = new Sunny.UI.UILabel();
            uiButton1 = new Sunny.UI.UIButton();
            uiButton2 = new Sunny.UI.UIButton();
            uiLabel4 = new Sunny.UI.UILabel();
            txtPasswdConf = new Sunny.UI.UITextBox();
            lbltips = new Sunny.UI.UISmoothLabel();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txtUsername.Location = new Point(247, 114);
            txtUsername.Margin = new Padding(4, 5, 4, 5);
            txtUsername.MinimumSize = new Size(1, 16);
            txtUsername.Name = "txtUsername";
            txtUsername.Padding = new Padding(5);
            txtUsername.Radius = 40;
            txtUsername.ShowText = false;
            txtUsername.Size = new Size(225, 44);
            txtUsername.TabIndex = 0;
            txtUsername.TextAlignment = ContentAlignment.MiddleLeft;
            txtUsername.Watermark = "";
            // 
            // txtPasswd
            // 
            txtPasswd.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txtPasswd.Location = new Point(247, 192);
            txtPasswd.Margin = new Padding(4, 5, 4, 5);
            txtPasswd.MinimumSize = new Size(1, 16);
            txtPasswd.Name = "txtPasswd";
            txtPasswd.Padding = new Padding(5);
            txtPasswd.Radius = 40;
            txtPasswd.ShowText = false;
            txtPasswd.Size = new Size(225, 44);
            txtPasswd.TabIndex = 1;
            txtPasswd.TextAlignment = ContentAlignment.MiddleLeft;
            txtPasswd.Watermark = "";
            // 
            // txtNickname
            // 
            txtNickname.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txtNickname.Location = new Point(247, 340);
            txtNickname.Margin = new Padding(4, 5, 4, 5);
            txtNickname.MinimumSize = new Size(1, 16);
            txtNickname.Name = "txtNickname";
            txtNickname.Padding = new Padding(5);
            txtNickname.Radius = 40;
            txtNickname.ShowText = false;
            txtNickname.Size = new Size(225, 44);
            txtNickname.TabIndex = 2;
            txtNickname.TextAlignment = ContentAlignment.MiddleLeft;
            txtNickname.Watermark = "";
            // 
            // uiLabel1
            // 
            uiLabel1.BackColor = Color.Transparent;
            uiLabel1.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiLabel1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel1.Location = new Point(138, 124);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(61, 34);
            uiLabel1.TabIndex = 4;
            uiLabel1.Text = "账号";
            // 
            // uiLabel2
            // 
            uiLabel2.BackColor = Color.Transparent;
            uiLabel2.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiLabel2.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel2.Location = new Point(138, 202);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(61, 34);
            uiLabel2.TabIndex = 5;
            uiLabel2.Text = "密码";
            uiLabel2.Click += uiLabel2_Click;
            // 
            // uiLabel3
            // 
            uiLabel3.BackColor = Color.Transparent;
            uiLabel3.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiLabel3.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel3.Location = new Point(138, 350);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(61, 34);
            uiLabel3.TabIndex = 6;
            uiLabel3.Text = "昵称";
            // 
            // uiButton1
            // 
            uiButton1.FillColor = Color.FromArgb(110, 190, 40);
            uiButton1.FillColor2 = Color.FromArgb(110, 190, 40);
            uiButton1.FillHoverColor = Color.FromArgb(139, 203, 83);
            uiButton1.FillPressColor = Color.FromArgb(88, 152, 32);
            uiButton1.FillSelectedColor = Color.FromArgb(88, 152, 32);
            uiButton1.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiButton1.LightColor = Color.FromArgb(245, 251, 241);
            uiButton1.Location = new Point(140, 469);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.Radius = 45;
            uiButton1.RectColor = Color.FromArgb(110, 190, 40);
            uiButton1.RectHoverColor = Color.FromArgb(139, 203, 83);
            uiButton1.RectPressColor = Color.FromArgb(88, 152, 32);
            uiButton1.RectSelectedColor = Color.FromArgb(88, 152, 32);
            uiButton1.Size = new Size(150, 52);
            uiButton1.Style = Sunny.UI.UIStyle.Custom;
            uiButton1.TabIndex = 7;
            uiButton1.Text = "注册";
            uiButton1.TipsFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiButton1.Click += uiButton1_Click;
            // 
            // uiButton2
            // 
            uiButton2.FillColor = Color.FromArgb(110, 190, 40);
            uiButton2.FillColor2 = Color.FromArgb(110, 190, 40);
            uiButton2.FillHoverColor = Color.FromArgb(139, 203, 83);
            uiButton2.FillPressColor = Color.FromArgb(88, 152, 32);
            uiButton2.FillSelectedColor = Color.FromArgb(88, 152, 32);
            uiButton2.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiButton2.LightColor = Color.FromArgb(245, 251, 241);
            uiButton2.Location = new Point(380, 469);
            uiButton2.MinimumSize = new Size(1, 1);
            uiButton2.Name = "uiButton2";
            uiButton2.Radius = 45;
            uiButton2.RectColor = Color.FromArgb(110, 190, 40);
            uiButton2.RectHoverColor = Color.FromArgb(139, 203, 83);
            uiButton2.RectPressColor = Color.FromArgb(88, 152, 32);
            uiButton2.RectSelectedColor = Color.FromArgb(88, 152, 32);
            uiButton2.Size = new Size(150, 52);
            uiButton2.Style = Sunny.UI.UIStyle.Custom;
            uiButton2.TabIndex = 8;
            uiButton2.Text = "退出";
            uiButton2.TipsFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiButton2.Click += uiButton2_Click;
            // 
            // uiLabel4
            // 
            uiLabel4.BackColor = Color.Transparent;
            uiLabel4.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiLabel4.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel4.Location = new Point(88, 272);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(111, 34);
            uiLabel4.TabIndex = 9;
            uiLabel4.Text = "确认密码";
            // 
            // txtPasswdConf
            // 
            txtPasswdConf.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txtPasswdConf.Location = new Point(247, 262);
            txtPasswdConf.Margin = new Padding(4, 5, 4, 5);
            txtPasswdConf.MinimumSize = new Size(1, 16);
            txtPasswdConf.Name = "txtPasswdConf";
            txtPasswdConf.Padding = new Padding(5);
            txtPasswdConf.PasswordChar = '*';
            txtPasswdConf.Radius = 40;
            txtPasswdConf.ShowText = false;
            txtPasswdConf.Size = new Size(225, 44);
            txtPasswdConf.TabIndex = 10;
            txtPasswdConf.TextAlignment = ContentAlignment.MiddleLeft;
            txtPasswdConf.Watermark = "";
            // 
            // lbltips
            // 
            lbltips.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lbltips.Location = new Point(88, 408);
            lbltips.Name = "lbltips";
            lbltips.RectColor = Color.FromArgb(230, 80, 80);
            lbltips.Size = new Size(442, 28);
            lbltips.Style = Sunny.UI.UIStyle.Custom;
            lbltips.TabIndex = 11;
            lbltips.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FRegis
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 251, 241);
            ClientSize = new Size(613, 588);
            ControlBoxFillHoverColor = Color.FromArgb(139, 203, 83);
            Controls.Add(lbltips);
            Controls.Add(txtPasswdConf);
            Controls.Add(uiLabel4);
            Controls.Add(uiButton2);
            Controls.Add(uiButton1);
            Controls.Add(uiLabel3);
            Controls.Add(uiLabel2);
            Controls.Add(uiLabel1);
            Controls.Add(txtNickname);
            Controls.Add(txtPasswd);
            Controls.Add(txtUsername);
            Name = "FRegis";
            RectColor = Color.FromArgb(110, 190, 40);
            Style = Sunny.UI.UIStyle.Custom;
            Text = "注册";
            TitleColor = Color.FromArgb(110, 190, 40);
            ZoomScaleRect = new Rectangle(22, 22, 800, 450);
            Load += FRegis_Load;
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UITextBox txtUsername;
        private Sunny.UI.UITextBox txtPasswd;
        private Sunny.UI.UITextBox txtNickname;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UIButton uiButton2;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UITextBox txtPasswdConf;
        private Sunny.UI.UISmoothLabel lbltips;
    }
}