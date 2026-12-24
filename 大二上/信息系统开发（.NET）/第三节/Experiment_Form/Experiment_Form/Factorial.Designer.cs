namespace Experiment_Form
{
    partial class Factorial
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
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblNum = new System.Windows.Forms.Label();
            this.txtNum = new System.Windows.Forms.TextBox();
            this.lblFact = new System.Windows.Forms.Label();
            this.lblFactNum = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(234, 267);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(97, 48);
            this.btnCalculate.TabIndex = 0;
            this.btnCalculate.Text = "计算";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblNum
            // 
            this.lblNum.AutoSize = true;
            this.lblNum.Location = new System.Drawing.Point(118, 137);
            this.lblNum.Name = "lblNum";
            this.lblNum.Size = new System.Drawing.Size(161, 18);
            this.lblNum.TabIndex = 1;
            this.lblNum.Text = "请输入一个整数n：";
            this.lblNum.Click += new System.EventHandler(this.lblNum_Click);
            // 
            // txtNum
            // 
            this.txtNum.Location = new System.Drawing.Point(271, 127);
            this.txtNum.Name = "txtNum";
            this.txtNum.Size = new System.Drawing.Size(100, 28);
            this.txtNum.TabIndex = 2;
            // 
            // lblFact
            // 
            this.lblFact.AutoSize = true;
            this.lblFact.Location = new System.Drawing.Point(218, 200);
            this.lblFact.Name = "lblFact";
            this.lblFact.Size = new System.Drawing.Size(44, 18);
            this.lblFact.TabIndex = 3;
            this.lblFact.Text = "n！=";
            this.lblFact.Click += new System.EventHandler(this.lblFact_Click);
            // 
            // lblFactNum
            // 
            this.lblFactNum.AutoSize = true;
            this.lblFactNum.Location = new System.Drawing.Point(279, 200);
            this.lblFactNum.Name = "lblFactNum";
            this.lblFactNum.Size = new System.Drawing.Size(0, 18);
            this.lblFactNum.TabIndex = 4;
            // 
            // Factorial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(554, 386);
            this.Controls.Add(this.lblFactNum);
            this.Controls.Add(this.lblFact);
            this.Controls.Add(this.txtNum);
            this.Controls.Add(this.lblNum);
            this.Controls.Add(this.btnCalculate);
            this.Name = "Factorial";
            this.Text = "计算阶乘";
            this.Load += new System.EventHandler(this.Factorial_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblNum;
        private System.Windows.Forms.TextBox txtNum;
        private System.Windows.Forms.Label lblFact;
        private System.Windows.Forms.Label lblFactNum;
    }
}

