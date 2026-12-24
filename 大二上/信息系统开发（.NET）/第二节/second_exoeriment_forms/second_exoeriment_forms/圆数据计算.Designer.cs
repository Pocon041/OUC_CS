namespace second_exoeriment_forms
{
    partial class Form_CircleCalculate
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
            this.lblRadius = new System.Windows.Forms.Label();
            this.lblCalibre = new System.Windows.Forms.Label();
            this.lblRound = new System.Windows.Forms.Label();
            this.lblArea = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.rdoRadium = new System.Windows.Forms.RadioButton();
            this.rdoCalibre = new System.Windows.Forms.RadioButton();
            this.rdoRound = new System.Windows.Forms.RadioButton();
            this.rdoArea = new System.Windows.Forms.RadioButton();
            this.txtRadius = new System.Windows.Forms.TextBox();
            this.txtCalibre = new System.Windows.Forms.TextBox();
            this.txtRound = new System.Windows.Forms.TextBox();
            this.txtArea = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblRadius
            // 
            this.lblRadius.AutoSize = true;
            this.lblRadius.Location = new System.Drawing.Point(231, 125);
            this.lblRadius.Name = "lblRadius";
            this.lblRadius.Size = new System.Drawing.Size(44, 18);
            this.lblRadius.TabIndex = 0;
            this.lblRadius.Text = "半径";
            this.lblRadius.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblCalibre
            // 
            this.lblCalibre.AutoSize = true;
            this.lblCalibre.Location = new System.Drawing.Point(231, 185);
            this.lblCalibre.Name = "lblCalibre";
            this.lblCalibre.Size = new System.Drawing.Size(44, 18);
            this.lblCalibre.TabIndex = 1;
            this.lblCalibre.Text = "直径";
            // 
            // lblRound
            // 
            this.lblRound.AutoSize = true;
            this.lblRound.Location = new System.Drawing.Point(231, 244);
            this.lblRound.Name = "lblRound";
            this.lblRound.Size = new System.Drawing.Size(44, 18);
            this.lblRound.TabIndex = 2;
            this.lblRound.Text = "周长";
            // 
            // lblArea
            // 
            this.lblArea.AutoSize = true;
            this.lblArea.Location = new System.Drawing.Point(231, 297);
            this.lblArea.Name = "lblArea";
            this.lblArea.Size = new System.Drawing.Size(44, 18);
            this.lblArea.TabIndex = 3;
            this.lblArea.Text = "面积";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(285, 52);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(152, 18);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "圆的各项数据计算";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // rdoRadium
            // 
            this.rdoRadium.AutoSize = true;
            this.rdoRadium.Location = new System.Drawing.Point(204, 123);
            this.rdoRadium.Name = "rdoRadium";
            this.rdoRadium.Size = new System.Drawing.Size(21, 20);
            this.rdoRadium.TabIndex = 5;
            this.rdoRadium.TabStop = true;
            this.rdoRadium.UseVisualStyleBackColor = true;
            this.rdoRadium.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rdoCalibre
            // 
            this.rdoCalibre.AutoSize = true;
            this.rdoCalibre.Location = new System.Drawing.Point(204, 185);
            this.rdoCalibre.Name = "rdoCalibre";
            this.rdoCalibre.Size = new System.Drawing.Size(21, 20);
            this.rdoCalibre.TabIndex = 6;
            this.rdoCalibre.TabStop = true;
            this.rdoCalibre.UseVisualStyleBackColor = true;
            this.rdoCalibre.CheckedChanged += new System.EventHandler(this.rdoCalibre_CheckedChanged);
            // 
            // rdoRound
            // 
            this.rdoRound.AutoSize = true;
            this.rdoRound.Location = new System.Drawing.Point(204, 244);
            this.rdoRound.Name = "rdoRound";
            this.rdoRound.Size = new System.Drawing.Size(21, 20);
            this.rdoRound.TabIndex = 7;
            this.rdoRound.TabStop = true;
            this.rdoRound.UseVisualStyleBackColor = true;
            this.rdoRound.CheckedChanged += new System.EventHandler(this.rdoRound_CheckedChanged);
            // 
            // rdoArea
            // 
            this.rdoArea.AutoSize = true;
            this.rdoArea.Location = new System.Drawing.Point(204, 297);
            this.rdoArea.Name = "rdoArea";
            this.rdoArea.Size = new System.Drawing.Size(21, 20);
            this.rdoArea.TabIndex = 8;
            this.rdoArea.TabStop = true;
            this.rdoArea.UseVisualStyleBackColor = true;
            this.rdoArea.CheckedChanged += new System.EventHandler(this.rdoArea_CheckedChanged);
            // 
            // txtRadius
            // 
            this.txtRadius.Location = new System.Drawing.Point(319, 115);
            this.txtRadius.Name = "txtRadius";
            this.txtRadius.Size = new System.Drawing.Size(131, 28);
            this.txtRadius.TabIndex = 9;
            // 
            // txtCalibre
            // 
            this.txtCalibre.Location = new System.Drawing.Point(319, 175);
            this.txtCalibre.Name = "txtCalibre";
            this.txtCalibre.Size = new System.Drawing.Size(131, 28);
            this.txtCalibre.TabIndex = 10;
            // 
            // txtRound
            // 
            this.txtRound.Location = new System.Drawing.Point(319, 236);
            this.txtRound.Name = "txtRound";
            this.txtRound.Size = new System.Drawing.Size(131, 28);
            this.txtRound.TabIndex = 11;
            // 
            // txtArea
            // 
            this.txtArea.Location = new System.Drawing.Point(319, 294);
            this.txtArea.Name = "txtArea";
            this.txtArea.Size = new System.Drawing.Size(131, 28);
            this.txtArea.TabIndex = 12;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(288, 356);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(79, 30);
            this.btnCalculate.TabIndex = 13;
            this.btnCalculate.Text = "计算";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form_CircleCalculate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(727, 441);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtArea);
            this.Controls.Add(this.txtRound);
            this.Controls.Add(this.txtCalibre);
            this.Controls.Add(this.txtRadius);
            this.Controls.Add(this.rdoArea);
            this.Controls.Add(this.rdoRound);
            this.Controls.Add(this.rdoCalibre);
            this.Controls.Add(this.rdoRadium);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblArea);
            this.Controls.Add(this.lblRound);
            this.Controls.Add(this.lblCalibre);
            this.Controls.Add(this.lblRadius);
            this.Name = "Form_CircleCalculate";
            this.ShowIcon = false;
            this.Text = "计算圆周长和面积";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRadius;
        private System.Windows.Forms.Label lblCalibre;
        private System.Windows.Forms.Label lblRound;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.RadioButton rdoRadium;
        private System.Windows.Forms.RadioButton rdoCalibre;
        private System.Windows.Forms.RadioButton rdoRound;
        private System.Windows.Forms.RadioButton rdoArea;
        private System.Windows.Forms.TextBox txtRadius;
        private System.Windows.Forms.TextBox txtCalibre;
        private System.Windows.Forms.TextBox txtRound;
        private System.Windows.Forms.TextBox txtArea;
        private System.Windows.Forms.Button btnCalculate;
    }
}

