namespace WindowsFormsApp2
{
    partial class form_Welcome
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(form_Welcome));
            this.btn_confirm = new System.Windows.Forms.Button();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.rdo_famale = new System.Windows.Forms.RadioButton();
            this.rdo_male = new System.Windows.Forms.RadioButton();
            this.lbl_sex = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_confirm
            // 
            resources.ApplyResources(this.btn_confirm, "btn_confirm");
            this.btn_confirm.Name = "btn_confirm";
            this.btn_confirm.UseVisualStyleBackColor = true;
            this.btn_confirm.Click += new System.EventHandler(this.btn_OK_Click);
            // 
            // lbl_Name
            // 
            resources.ApplyResources(this.lbl_Name, "lbl_Name");
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Click += new System.EventHandler(this.label1_Click);
            // 
            // txt_Name
            // 
            resources.ApplyResources(this.txt_Name, "txt_Name");
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // rdo_famale
            // 
            resources.ApplyResources(this.rdo_famale, "rdo_famale");
            this.rdo_famale.Name = "rdo_famale";
            this.rdo_famale.TabStop = true;
            this.rdo_famale.UseVisualStyleBackColor = true;
            this.rdo_famale.CheckedChanged += new System.EventHandler(this.radio_famale_CheckedChanged);
            // 
            // rdo_male
            // 
            resources.ApplyResources(this.rdo_male, "rdo_male");
            this.rdo_male.Name = "rdo_male";
            this.rdo_male.TabStop = true;
            this.rdo_male.UseVisualStyleBackColor = true;
            this.rdo_male.CheckedChanged += new System.EventHandler(this.rdo_male_CheckedChanged);
            // 
            // lbl_sex
            // 
            resources.ApplyResources(this.lbl_sex, "lbl_sex");
            this.lbl_sex.Name = "lbl_sex";
            this.lbl_sex.UseMnemonic = false;
            this.lbl_sex.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // form_Welcome
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.Controls.Add(this.lbl_sex);
            this.Controls.Add(this.rdo_male);
            this.Controls.Add(this.rdo_famale);
            this.Controls.Add(this.txt_Name);
            this.Controls.Add(this.lbl_Name);
            this.Controls.Add(this.btn_confirm);
            this.Name = "form_Welcome";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_confirm;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.TextBox txt_Name;
        private System.Windows.Forms.RadioButton rdo_famale;
        private System.Windows.Forms.RadioButton rdo_male;
        private System.Windows.Forms.Label lbl_sex;
    }
}

