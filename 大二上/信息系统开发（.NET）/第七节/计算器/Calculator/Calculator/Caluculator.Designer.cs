namespace Calculator
{
    partial class Caluculator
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
            txtInput = new TextBox();
            txtOutput = new TextBox();
            btnDelete = new Button();
            btnPercent = new Button();
            btnCE = new Button();
            btnC = new Button();
            btnBottom = new Button();
            btnSquareNum = new Button();
            btnSquareRoot = new Button();
            btnDiv = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnMul = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnSub = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnPlus = new Button();
            btnNeg = new Button();
            btn0 = new Button();
            btnDoc = new Button();
            BtnEqual = new Button();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Dock = DockStyle.Top;
            txtInput.Font = new Font("黑体", 26F, FontStyle.Bold);
            txtInput.Location = new Point(0, 0);
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.RightToLeft = RightToLeft.Yes;
            txtInput.Size = new Size(666, 106);
            txtInput.TabIndex = 0;
            // 
            // txtOutput
            // 
            txtOutput.Dock = DockStyle.Top;
            txtOutput.Font = new Font("黑体", 26F, FontStyle.Bold);
            txtOutput.Location = new Point(0, 106);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.RightToLeft = RightToLeft.Yes;
            txtOutput.Size = new Size(666, 170);
            txtOutput.TabIndex = 1;
            // 
            // btnDelete
            // 
            btnDelete.BackgroundImageLayout = ImageLayout.Center;
            btnDelete.Font = new Font("黑体", 12F, FontStyle.Bold);
            btnDelete.ForeColor = SystemColors.ControlText;
            btnDelete.Location = new Point(505, 289);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(149, 109);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Del";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnPercent
            // 
            btnPercent.BackgroundImageLayout = ImageLayout.Center;
            btnPercent.Font = new Font("黑体", 12F, FontStyle.Bold);
            btnPercent.ForeColor = SystemColors.ControlText;
            btnPercent.Location = new Point(12, 289);
            btnPercent.Name = "btnPercent";
            btnPercent.Size = new Size(149, 109);
            btnPercent.TabIndex = 6;
            btnPercent.Text = "%";
            btnPercent.UseVisualStyleBackColor = true;
            // 
            // btnCE
            // 
            btnCE.BackgroundImageLayout = ImageLayout.Center;
            btnCE.Font = new Font("黑体", 12F, FontStyle.Bold);
            btnCE.ForeColor = SystemColors.ControlText;
            btnCE.Location = new Point(175, 289);
            btnCE.Name = "btnCE";
            btnCE.Size = new Size(149, 109);
            btnCE.TabIndex = 7;
            btnCE.Text = "CE";
            btnCE.UseVisualStyleBackColor = true;
            // 
            // btnC
            // 
            btnC.BackgroundImageLayout = ImageLayout.Center;
            btnC.Font = new Font("黑体", 12F, FontStyle.Bold);
            btnC.ForeColor = SystemColors.ControlText;
            btnC.Location = new Point(343, 289);
            btnC.Name = "btnC";
            btnC.Size = new Size(149, 109);
            btnC.TabIndex = 8;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = true;
            // 
            // btnBottom
            // 
            btnBottom.BackgroundImageLayout = ImageLayout.Center;
            btnBottom.Font = new Font("黑体", 12F, FontStyle.Bold);
            btnBottom.ForeColor = SystemColors.ControlText;
            btnBottom.Location = new Point(12, 404);
            btnBottom.Name = "btnBottom";
            btnBottom.Size = new Size(149, 109);
            btnBottom.TabIndex = 9;
            btnBottom.Text = "1/x";
            btnBottom.UseVisualStyleBackColor = true;
            // 
            // btnSquareNum
            // 
            btnSquareNum.BackgroundImageLayout = ImageLayout.Center;
            btnSquareNum.Font = new Font("黑体", 12F, FontStyle.Bold);
            btnSquareNum.ForeColor = SystemColors.ControlText;
            btnSquareNum.Location = new Point(175, 404);
            btnSquareNum.Name = "btnSquareNum";
            btnSquareNum.Size = new Size(149, 109);
            btnSquareNum.TabIndex = 10;
            btnSquareNum.Text = "x^2";
            btnSquareNum.UseVisualStyleBackColor = true;
            // 
            // btnSquareRoot
            // 
            btnSquareRoot.BackgroundImageLayout = ImageLayout.Center;
            btnSquareRoot.Font = new Font("黑体", 12F, FontStyle.Bold);
            btnSquareRoot.ForeColor = SystemColors.ControlText;
            btnSquareRoot.Location = new Point(343, 404);
            btnSquareRoot.Name = "btnSquareRoot";
            btnSquareRoot.Size = new Size(149, 109);
            btnSquareRoot.TabIndex = 11;
            btnSquareRoot.Text = "sqrt()";
            btnSquareRoot.UseVisualStyleBackColor = true;
            btnSquareRoot.Click += btnSquareRoot_Click;
            // 
            // btnDiv
            // 
            btnDiv.BackgroundImageLayout = ImageLayout.Center;
            btnDiv.Font = new Font("黑体", 12F, FontStyle.Bold);
            btnDiv.ForeColor = SystemColors.ControlText;
            btnDiv.Location = new Point(505, 404);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(149, 109);
            btnDiv.TabIndex = 12;
            btnDiv.Text = "/";
            btnDiv.UseVisualStyleBackColor = true;
            // 
            // btn7
            // 
            btn7.BackgroundImageLayout = ImageLayout.Center;
            btn7.Font = new Font("黑体", 12F, FontStyle.Bold);
            btn7.ForeColor = SystemColors.ControlText;
            btn7.Location = new Point(12, 519);
            btn7.Name = "btn7";
            btn7.Size = new Size(149, 109);
            btn7.TabIndex = 13;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            // 
            // btn8
            // 
            btn8.BackgroundImageLayout = ImageLayout.Center;
            btn8.Font = new Font("黑体", 12F, FontStyle.Bold);
            btn8.ForeColor = SystemColors.ControlText;
            btn8.Location = new Point(175, 519);
            btn8.Name = "btn8";
            btn8.Size = new Size(149, 109);
            btn8.TabIndex = 14;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            // 
            // btn9
            // 
            btn9.BackgroundImageLayout = ImageLayout.Center;
            btn9.Font = new Font("黑体", 12F, FontStyle.Bold);
            btn9.ForeColor = SystemColors.ControlText;
            btn9.Location = new Point(343, 519);
            btn9.Name = "btn9";
            btn9.Size = new Size(149, 109);
            btn9.TabIndex = 15;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            // 
            // btnMul
            // 
            btnMul.BackgroundImageLayout = ImageLayout.Center;
            btnMul.Font = new Font("黑体", 12F, FontStyle.Bold);
            btnMul.ForeColor = SystemColors.ControlText;
            btnMul.Location = new Point(505, 519);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(149, 109);
            btnMul.TabIndex = 16;
            btnMul.Text = "*";
            btnMul.UseVisualStyleBackColor = true;
            btnMul.Click += button12_Click;
            // 
            // btn4
            // 
            btn4.BackgroundImageLayout = ImageLayout.Center;
            btn4.Font = new Font("黑体", 12F, FontStyle.Bold);
            btn4.ForeColor = SystemColors.ControlText;
            btn4.Location = new Point(12, 634);
            btn4.Name = "btn4";
            btn4.Size = new Size(149, 109);
            btn4.TabIndex = 17;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            // 
            // btn5
            // 
            btn5.BackgroundImageLayout = ImageLayout.Center;
            btn5.Font = new Font("黑体", 12F, FontStyle.Bold);
            btn5.ForeColor = SystemColors.ControlText;
            btn5.Location = new Point(175, 634);
            btn5.Name = "btn5";
            btn5.Size = new Size(149, 109);
            btn5.TabIndex = 18;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            // 
            // btn6
            // 
            btn6.BackgroundImageLayout = ImageLayout.Center;
            btn6.Font = new Font("黑体", 12F, FontStyle.Bold);
            btn6.ForeColor = SystemColors.ControlText;
            btn6.Location = new Point(343, 634);
            btn6.Name = "btn6";
            btn6.Size = new Size(149, 109);
            btn6.TabIndex = 19;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            // 
            // btnSub
            // 
            btnSub.BackgroundImageLayout = ImageLayout.Center;
            btnSub.Font = new Font("黑体", 12F, FontStyle.Bold);
            btnSub.ForeColor = SystemColors.ControlText;
            btnSub.Location = new Point(505, 634);
            btnSub.Name = "btnSub";
            btnSub.Size = new Size(149, 109);
            btnSub.TabIndex = 20;
            btnSub.Text = "-";
            btnSub.UseVisualStyleBackColor = true;
            // 
            // btn1
            // 
            btn1.BackgroundImageLayout = ImageLayout.Center;
            btn1.Font = new Font("黑体", 12F, FontStyle.Bold);
            btn1.ForeColor = SystemColors.ControlText;
            btn1.Location = new Point(12, 749);
            btn1.Name = "btn1";
            btn1.Size = new Size(149, 109);
            btn1.TabIndex = 28;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            // 
            // btn2
            // 
            btn2.BackgroundImageLayout = ImageLayout.Center;
            btn2.Font = new Font("黑体", 12F, FontStyle.Bold);
            btn2.ForeColor = SystemColors.ControlText;
            btn2.Location = new Point(175, 749);
            btn2.Name = "btn2";
            btn2.Size = new Size(149, 109);
            btn2.TabIndex = 27;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            // 
            // btn3
            // 
            btn3.BackgroundImageLayout = ImageLayout.Center;
            btn3.Font = new Font("黑体", 12F, FontStyle.Bold);
            btn3.ForeColor = SystemColors.ControlText;
            btn3.Location = new Point(343, 749);
            btn3.Name = "btn3";
            btn3.Size = new Size(149, 109);
            btn3.TabIndex = 26;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            // 
            // btnPlus
            // 
            btnPlus.BackgroundImageLayout = ImageLayout.Center;
            btnPlus.Font = new Font("黑体", 12F, FontStyle.Bold);
            btnPlus.ForeColor = SystemColors.ControlText;
            btnPlus.Location = new Point(505, 749);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(149, 109);
            btnPlus.TabIndex = 25;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = true;
            // 
            // btnNeg
            // 
            btnNeg.BackgroundImageLayout = ImageLayout.Center;
            btnNeg.Font = new Font("黑体", 12F, FontStyle.Bold);
            btnNeg.ForeColor = SystemColors.ControlText;
            btnNeg.Location = new Point(12, 864);
            btnNeg.Name = "btnNeg";
            btnNeg.Size = new Size(149, 109);
            btnNeg.TabIndex = 24;
            btnNeg.Text = "Neg";
            btnNeg.UseVisualStyleBackColor = true;
            btnNeg.Click += btnNeg_Click;
            // 
            // btn0
            // 
            btn0.BackgroundImageLayout = ImageLayout.Center;
            btn0.Font = new Font("黑体", 12F, FontStyle.Bold);
            btn0.ForeColor = SystemColors.ControlText;
            btn0.Location = new Point(175, 864);
            btn0.Name = "btn0";
            btn0.Size = new Size(149, 109);
            btn0.TabIndex = 23;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            // 
            // btnDoc
            // 
            btnDoc.BackgroundImageLayout = ImageLayout.Center;
            btnDoc.Font = new Font("黑体", 12F, FontStyle.Bold);
            btnDoc.ForeColor = SystemColors.ControlText;
            btnDoc.Location = new Point(343, 864);
            btnDoc.Name = "btnDoc";
            btnDoc.Size = new Size(149, 109);
            btnDoc.TabIndex = 22;
            btnDoc.Text = ".";
            btnDoc.UseVisualStyleBackColor = true;
            btnDoc.Click += btnDoc_Click;
            // 
            // BtnEqual
            // 
            BtnEqual.BackgroundImageLayout = ImageLayout.Center;
            BtnEqual.Font = new Font("黑体", 12F, FontStyle.Bold);
            BtnEqual.ForeColor = SystemColors.ControlText;
            BtnEqual.Location = new Point(505, 864);
            BtnEqual.Name = "BtnEqual";
            BtnEqual.Size = new Size(149, 109);
            BtnEqual.TabIndex = 21;
            BtnEqual.Text = "=";
            BtnEqual.UseVisualStyleBackColor = true;
            BtnEqual.Click += BtnEqual_Click;
            // 
            // Caluculator
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(666, 987);
            Controls.Add(btn1);
            Controls.Add(btn2);
            Controls.Add(btn3);
            Controls.Add(btnPlus);
            Controls.Add(btnNeg);
            Controls.Add(btn0);
            Controls.Add(btnDoc);
            Controls.Add(BtnEqual);
            Controls.Add(btnSub);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btnMul);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(btnDiv);
            Controls.Add(btnSquareRoot);
            Controls.Add(btnSquareNum);
            Controls.Add(btnBottom);
            Controls.Add(btnC);
            Controls.Add(btnCE);
            Controls.Add(btnPercent);
            Controls.Add(btnDelete);
            Controls.Add(txtOutput);
            Controls.Add(txtInput);
            Name = "Caluculator";
            Text = "Form1";
            Load += Caluculator_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInput;
        private TextBox txtOutput;
        private Button btnDelete;
        private Button btnPercent;
        private Button btnCE;
        private Button btnC;
        private Button btnBottom;
        private Button btnSquareNum;
        private Button btnSquareRoot;
        private Button btnDiv;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnMul;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btnSub;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btnPlus;
        private Button btnNeg;
        private Button btn0;
        private Button btnDoc;
        private Button BtnEqual;
    }
}
