namespace WindowsFormsApp1
{
    partial class StuInfo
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
            this.lblStuName = new System.Windows.Forms.Label();
            this.lblStuGender = new System.Windows.Forms.Label();
            this.lblStuAge = new System.Windows.Forms.Label();
            this.lblStuHome = new System.Windows.Forms.Label();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.rdoMale = new System.Windows.Forms.RadioButton();
            this.rdoFemle = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // lblStuName
            // 
            this.lblStuName.Location = new System.Drawing.Point(97, 53);
            this.lblStuName.Name = "lblStuName";
            this.lblStuName.Size = new System.Drawing.Size(100, 23);
            this.lblStuName.TabIndex = 0;
            this.lblStuName.Text = "姓名";
            // 
            // lblStuGender
            // 
            this.lblStuGender.Location = new System.Drawing.Point(449, 53);
            this.lblStuGender.Name = "lblStuGender";
            this.lblStuGender.Size = new System.Drawing.Size(100, 23);
            this.lblStuGender.TabIndex = 1;
            this.lblStuGender.Text = "性别";
            // 
            // lblStuAge
            // 
            this.lblStuAge.Location = new System.Drawing.Point(100, 144);
            this.lblStuAge.Name = "lblStuAge";
            this.lblStuAge.Size = new System.Drawing.Size(100, 23);
            this.lblStuAge.TabIndex = 2;
            this.lblStuAge.Text = "年龄";
            // 
            // lblStuHome
            // 
            this.lblStuHome.Location = new System.Drawing.Point(452, 143);
            this.lblStuHome.Name = "lblStuHome";
            this.lblStuHome.Size = new System.Drawing.Size(100, 23);
            this.lblStuHome.TabIndex = 3;
            this.lblStuHome.Text = "籍贯";
            // 
            // btnConfirm
            // 
            this.btnConfirm.Location = new System.Drawing.Point(100, 371);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(75, 23);
            this.btnConfirm.TabIndex = 4;
            this.btnConfirm.Text = "button1";
            this.btnConfirm.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(455, 371);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 23);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "button2";
            this.btnExit.UseVisualStyleBackColor = true;
            // 
            // rdoMale
            // 
            this.rdoMale.AutoSize = true;
            this.rdoMale.Location = new System.Drawing.Point(528, 51);
            this.rdoMale.Name = "rdoMale";
            this.rdoMale.Size = new System.Drawing.Size(51, 22);
            this.rdoMale.TabIndex = 6;
            this.rdoMale.TabStop = true;
            this.rdoMale.Text = "男";
            this.rdoMale.UseVisualStyleBackColor = true;
            // 
            // rdoFemle
            // 
            this.rdoFemle.AutoSize = true;
            this.rdoFemle.Location = new System.Drawing.Point(609, 51);
            this.rdoFemle.Name = "rdoFemle";
            this.rdoFemle.Size = new System.Drawing.Size(51, 22);
            this.rdoFemle.TabIndex = 7;
            this.rdoFemle.TabStop = true;
            this.rdoFemle.Text = "女";
            this.rdoFemle.UseVisualStyleBackColor = true;
            this.rdoFemle.CheckedChanged += new System.EventHandler(this.rdoFemle_CheckedChanged);
            // 
            // StuInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.rdoFemle);
            this.Controls.Add(this.rdoMale);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.lblStuHome);
            this.Controls.Add(this.lblStuAge);
            this.Controls.Add(this.lblStuGender);
            this.Controls.Add(this.lblStuName);
            this.Name = "StuInfo";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStuName;
        private System.Windows.Forms.Label lblStuGender;
        private System.Windows.Forms.Label lblStuAge;
        private System.Windows.Forms.Label lblStuHome;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.RadioButton rdoMale;
        private System.Windows.Forms.RadioButton rdoFemle;
    }
}