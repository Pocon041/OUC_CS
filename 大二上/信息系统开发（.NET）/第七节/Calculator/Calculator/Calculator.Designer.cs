namespace Calculator
{
    partial class Calculator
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
            btnMod = new Button();
            btnCE = new Button();
            btnC = new Button();
            btnDel = new Button();
            btnDiv = new Button();
            btnSqrt = new Button();
            btnPow = new Button();
            btnBottom = new Button();
            btnMul = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            btnSub = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btnAdd = new Button();
            btnEqual = new Button();
            btnDoc = new Button();
            btn0 = new Button();
            btnNeg = new Button();
            textInput = new TextBox();
            textAns = new TextBox();
            btnlnx = new Button();
            btnCos = new Button();
            btnTan = new Button();
            btnSin = new Button();
            btnBracketRight = new Button();
            btnBracketLeft = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            panel1 = new Panel();
            lblHistory = new Label();
            button1 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnMod
            // 
            btnMod.Font = new Font("Segoe UI", 10.5F);
            btnMod.Location = new Point(12, 243);
            btnMod.Name = "btnMod";
            btnMod.Size = new Size(161, 121);
            btnMod.TabIndex = 0;
            btnMod.Tag = "%";
            btnMod.Text = "%";
            btnMod.UseVisualStyleBackColor = true;
            btnMod.Click += btnPercent_Click;
            // 
            // btnCE
            // 
            btnCE.Font = new Font("Segoe UI", 10.5F);
            btnCE.Location = new Point(179, 243);
            btnCE.Name = "btnCE";
            btnCE.Size = new Size(161, 121);
            btnCE.TabIndex = 1;
            btnCE.Text = "CE";
            btnCE.UseVisualStyleBackColor = true;
            btnCE.Click += button2_Click;
            // 
            // btnC
            // 
            btnC.Font = new Font("Segoe UI", 10.5F);
            btnC.Location = new Point(346, 243);
            btnC.Name = "btnC";
            btnC.Size = new Size(161, 121);
            btnC.TabIndex = 2;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = true;
            btnC.Click += button3_Click;
            // 
            // btnDel
            // 
            btnDel.Font = new Font("Segoe UI", 10.5F);
            btnDel.Location = new Point(513, 243);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(161, 121);
            btnDel.TabIndex = 3;
            btnDel.Text = "DEL";
            btnDel.UseVisualStyleBackColor = true;
            btnDel.Click += btnDel_Click;
            // 
            // btnDiv
            // 
            btnDiv.Font = new Font("Segoe UI", 10.5F);
            btnDiv.Location = new Point(513, 370);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(161, 121);
            btnDiv.TabIndex = 7;
            btnDiv.Tag = "/";
            btnDiv.Text = "/";
            btnDiv.UseVisualStyleBackColor = true;
            btnDiv.Click += btnDiv_Click;
            // 
            // btnSqrt
            // 
            btnSqrt.Font = new Font("Segoe UI", 10.5F);
            btnSqrt.Location = new Point(346, 370);
            btnSqrt.Name = "btnSqrt";
            btnSqrt.Size = new Size(161, 121);
            btnSqrt.TabIndex = 6;
            btnSqrt.Text = "√";
            btnSqrt.UseVisualStyleBackColor = true;
            btnSqrt.Click += btnSqrt_Click;
            // 
            // btnPow
            // 
            btnPow.Font = new Font("Segoe UI", 10.5F);
            btnPow.Location = new Point(179, 370);
            btnPow.Name = "btnPow";
            btnPow.Size = new Size(161, 121);
            btnPow.TabIndex = 5;
            btnPow.Text = "^";
            btnPow.UseVisualStyleBackColor = true;
            btnPow.Click += btnPow_Click;
            // 
            // btnBottom
            // 
            btnBottom.Font = new Font("Segoe UI", 10.5F);
            btnBottom.Location = new Point(12, 370);
            btnBottom.Name = "btnBottom";
            btnBottom.Size = new Size(161, 121);
            btnBottom.TabIndex = 4;
            btnBottom.Tag = "1/";
            btnBottom.Text = "1/X";
            btnBottom.UseVisualStyleBackColor = true;
            btnBottom.Click += btnBottom_Click;
            // 
            // btnMul
            // 
            btnMul.Font = new Font("Segoe UI", 10.5F);
            btnMul.Location = new Point(513, 497);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(161, 121);
            btnMul.TabIndex = 11;
            btnMul.Tag = "*";
            btnMul.Text = "*";
            btnMul.UseVisualStyleBackColor = true;
            btnMul.Click += btnMul_Click;
            // 
            // btn9
            // 
            btn9.BackColor = Color.FromArgb(255, 224, 192);
            btn9.Font = new Font("Segoe UI", 10.5F);
            btn9.Location = new Point(346, 497);
            btn9.Name = "btn9";
            btn9.Size = new Size(161, 121);
            btn9.TabIndex = 10;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += btn9_Click;
            // 
            // btn8
            // 
            btn8.BackColor = Color.FromArgb(255, 224, 192);
            btn8.Font = new Font("Segoe UI", 10.5F);
            btn8.Location = new Point(179, 497);
            btn8.Name = "btn8";
            btn8.Size = new Size(161, 121);
            btn8.TabIndex = 9;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += btn8_Click;
            // 
            // btn7
            // 
            btn7.BackColor = Color.FromArgb(255, 224, 192);
            btn7.Font = new Font("Segoe UI", 10.5F);
            btn7.Location = new Point(12, 497);
            btn7.Name = "btn7";
            btn7.Size = new Size(161, 121);
            btn7.TabIndex = 8;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += button12_Click;
            // 
            // btnSub
            // 
            btnSub.Font = new Font("Segoe UI", 10.5F);
            btnSub.Location = new Point(513, 624);
            btnSub.Name = "btnSub";
            btnSub.Size = new Size(161, 121);
            btnSub.TabIndex = 15;
            btnSub.Tag = "-";
            btnSub.Text = "-";
            btnSub.UseVisualStyleBackColor = true;
            btnSub.Click += btnSub_Click;
            // 
            // btn6
            // 
            btn6.BackColor = Color.FromArgb(255, 224, 192);
            btn6.Font = new Font("Segoe UI", 10.5F);
            btn6.Location = new Point(346, 624);
            btn6.Name = "btn6";
            btn6.Size = new Size(161, 121);
            btn6.TabIndex = 14;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += btn6_Click;
            // 
            // btn5
            // 
            btn5.BackColor = Color.FromArgb(255, 224, 192);
            btn5.Font = new Font("Segoe UI", 10.5F);
            btn5.Location = new Point(179, 624);
            btn5.Name = "btn5";
            btn5.Size = new Size(161, 121);
            btn5.TabIndex = 13;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += btn5_Click;
            // 
            // btn4
            // 
            btn4.BackColor = Color.FromArgb(255, 224, 192);
            btn4.Font = new Font("Segoe UI", 10.5F);
            btn4.Location = new Point(12, 624);
            btn4.Name = "btn4";
            btn4.Size = new Size(161, 121);
            btn4.TabIndex = 12;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += btn4_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 10.5F);
            btnAdd.Location = new Point(513, 751);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(161, 121);
            btnAdd.TabIndex = 19;
            btnAdd.Tag = "+";
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEqual
            // 
            btnEqual.Font = new Font("Segoe UI", 10.5F);
            btnEqual.Location = new Point(513, 878);
            btnEqual.Name = "btnEqual";
            btnEqual.Size = new Size(161, 121);
            btnEqual.TabIndex = 23;
            btnEqual.Text = "=";
            btnEqual.UseVisualStyleBackColor = true;
            btnEqual.Click += btnEqual_Click;
            // 
            // btnDoc
            // 
            btnDoc.Font = new Font("Segoe UI", 10.5F);
            btnDoc.Location = new Point(346, 878);
            btnDoc.Name = "btnDoc";
            btnDoc.Size = new Size(161, 121);
            btnDoc.TabIndex = 22;
            btnDoc.Tag = ".";
            btnDoc.Text = ".";
            btnDoc.UseVisualStyleBackColor = true;
            btnDoc.Click += btnDoc_Click;
            // 
            // btn0
            // 
            btn0.BackColor = Color.FromArgb(255, 224, 192);
            btn0.Font = new Font("Segoe UI", 10.5F);
            btn0.Location = new Point(179, 878);
            btn0.Name = "btn0";
            btn0.Size = new Size(161, 121);
            btn0.TabIndex = 21;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += btn0_Click;
            // 
            // btnNeg
            // 
            btnNeg.Font = new Font("Segoe UI", 10.5F);
            btnNeg.Location = new Point(12, 878);
            btnNeg.Name = "btnNeg";
            btnNeg.Size = new Size(161, 121);
            btnNeg.TabIndex = 20;
            btnNeg.Text = "NEG";
            btnNeg.UseVisualStyleBackColor = true;
            btnNeg.Click += btnNeg_Click;
            // 
            // textInput
            // 
            textInput.Dock = DockStyle.Top;
            textInput.Font = new Font("Microsoft YaHei UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 134);
            textInput.Location = new Point(0, 0);
            textInput.Multiline = true;
            textInput.Name = "textInput";
            textInput.RightToLeft = RightToLeft.No;
            textInput.Size = new Size(853, 148);
            textInput.TabIndex = 24;
            textInput.TextAlign = HorizontalAlignment.Right;
            // 
            // textAns
            // 
            textAns.BorderStyle = BorderStyle.FixedSingle;
            textAns.Dock = DockStyle.Top;
            textAns.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            textAns.Location = new Point(0, 148);
            textAns.Multiline = true;
            textAns.Name = "textAns";
            textAns.ReadOnly = true;
            textAns.Size = new Size(853, 89);
            textAns.TabIndex = 25;
            textAns.TextAlign = HorizontalAlignment.Right;
            // 
            // btnlnx
            // 
            btnlnx.BackColor = Color.FromArgb(224, 224, 224);
            btnlnx.Font = new Font("Segoe UI", 10.5F);
            btnlnx.Location = new Point(680, 878);
            btnlnx.Name = "btnlnx";
            btnlnx.Size = new Size(161, 121);
            btnlnx.TabIndex = 31;
            btnlnx.Text = "lnx";
            btnlnx.UseVisualStyleBackColor = false;
            btnlnx.Click += btnlnx_Click;
            // 
            // btnCos
            // 
            btnCos.BackColor = Color.FromArgb(224, 224, 224);
            btnCos.Font = new Font("Segoe UI", 10.5F);
            btnCos.Location = new Point(680, 751);
            btnCos.Name = "btnCos";
            btnCos.Size = new Size(161, 121);
            btnCos.TabIndex = 30;
            btnCos.Text = "cos";
            btnCos.UseVisualStyleBackColor = false;
            btnCos.Click += btnCos_Click;
            // 
            // btnTan
            // 
            btnTan.BackColor = Color.FromArgb(224, 224, 224);
            btnTan.Font = new Font("Segoe UI", 10.5F);
            btnTan.Location = new Point(680, 624);
            btnTan.Name = "btnTan";
            btnTan.Size = new Size(161, 121);
            btnTan.TabIndex = 29;
            btnTan.Text = "tan";
            btnTan.UseVisualStyleBackColor = false;
            btnTan.Click += btnTan_Click;
            // 
            // btnSin
            // 
            btnSin.BackColor = Color.FromArgb(224, 224, 224);
            btnSin.Font = new Font("Segoe UI", 10.5F);
            btnSin.Location = new Point(680, 497);
            btnSin.Name = "btnSin";
            btnSin.Size = new Size(161, 121);
            btnSin.TabIndex = 28;
            btnSin.Text = "sin";
            btnSin.UseVisualStyleBackColor = false;
            btnSin.Click += btnSin_Click;
            // 
            // btnBracketRight
            // 
            btnBracketRight.BackColor = Color.FromArgb(224, 224, 224);
            btnBracketRight.Font = new Font("Segoe UI", 10.5F);
            btnBracketRight.Location = new Point(680, 370);
            btnBracketRight.Name = "btnBracketRight";
            btnBracketRight.Size = new Size(161, 121);
            btnBracketRight.TabIndex = 27;
            btnBracketRight.Text = "）";
            btnBracketRight.UseVisualStyleBackColor = false;
            btnBracketRight.Click += btnBracketRight_Click;
            // 
            // btnBracketLeft
            // 
            btnBracketLeft.BackColor = Color.FromArgb(224, 224, 224);
            btnBracketLeft.Font = new Font("Segoe UI", 10.5F);
            btnBracketLeft.Location = new Point(680, 243);
            btnBracketLeft.Name = "btnBracketLeft";
            btnBracketLeft.Size = new Size(161, 121);
            btnBracketLeft.TabIndex = 26;
            btnBracketLeft.Text = "（";
            btnBracketLeft.UseVisualStyleBackColor = false;
            btnBracketLeft.Click += btnBracketLeft_Click;
            // 
            // btn1
            // 
            btn1.BackColor = Color.FromArgb(255, 224, 192);
            btn1.Font = new Font("Segoe UI", 10.5F);
            btn1.Location = new Point(12, 751);
            btn1.Name = "btn1";
            btn1.Size = new Size(161, 121);
            btn1.TabIndex = 12;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += btn4_Click;
            // 
            // btn2
            // 
            btn2.BackColor = Color.FromArgb(255, 224, 192);
            btn2.Font = new Font("Segoe UI", 10.5F);
            btn2.Location = new Point(179, 751);
            btn2.Name = "btn2";
            btn2.Size = new Size(161, 121);
            btn2.TabIndex = 17;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += btn2_Click;
            // 
            // btn3
            // 
            btn3.BackColor = Color.FromArgb(255, 224, 192);
            btn3.Font = new Font("Segoe UI", 10.5F);
            btn3.Location = new Point(346, 751);
            btn3.Name = "btn3";
            btn3.Size = new Size(161, 121);
            btn3.TabIndex = 18;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += btn3_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblHistory);
            panel1.Location = new Point(859, 258);
            panel1.Name = "panel1";
            panel1.Size = new Size(483, 692);
            panel1.TabIndex = 32;
            // 
            // lblHistory
            // 
            lblHistory.Dock = DockStyle.Fill;
            lblHistory.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblHistory.Location = new Point(0, 0);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(483, 692);
            lblHistory.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveBorder;
            button1.Location = new Point(0, 0);
            button1.Name = "button1";
            button1.Size = new Size(113, 65);
            button1.TabIndex = 33;
            button1.Text = "Expand";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Calculator
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(853, 1001);
            Controls.Add(button1);
            Controls.Add(panel1);
            Controls.Add(btnlnx);
            Controls.Add(btnCos);
            Controls.Add(btnTan);
            Controls.Add(btnSin);
            Controls.Add(btnBracketRight);
            Controls.Add(btnBracketLeft);
            Controls.Add(textAns);
            Controls.Add(textInput);
            Controls.Add(btnEqual);
            Controls.Add(btnDoc);
            Controls.Add(btn0);
            Controls.Add(btnNeg);
            Controls.Add(btnAdd);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btnSub);
            Controls.Add(btn1);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btnMul);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(btnDiv);
            Controls.Add(btnSqrt);
            Controls.Add(btnPow);
            Controls.Add(btnBottom);
            Controls.Add(btnDel);
            Controls.Add(btnC);
            Controls.Add(btnCE);
            Controls.Add(btnMod);
            Name = "Calculator";
            Text = "Calculator";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnMod;
        private Button btnCE;
        private Button btnC;
        private Button btnDel;
        private Button btnDiv;
        private Button btnSqrt;
        private Button btnPow;
        private Button btnBottom;
        private Button btnMul;
        private Button btn9;
        private Button btn8;
        private Button btn7;
        private Button btnSub;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btnAdd;
        private Button btnEqual;
        private Button btnDoc;
        private Button btn0;
        private Button btnNeg;
        private TextBox textInput;
        private TextBox textAns;
        private Button btnlnx;
        private Button btnCos;
        private Button btnTan;
        private Button btnSin;
        private Button btnBracketRight;
        private Button btnBracketLeft;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Panel panel1;
        private Label lblHistory;
        private Button button1;
    }
}
