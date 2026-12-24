namespace Lottery
{
    partial class Home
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            pnlTitle = new Panel();
            pictureBox1 = new PictureBox();
            lblTitle = new Label();
            pnlButton = new Panel();
            btnConfirm = new Button();
            btnDelete = new Button();
            brnClear = new Button();
            btnSelect = new Button();
            btnStop = new Button();
            btnStart = new Button();
            splitContainer1 = new SplitContainer();
            lsvGetlott = new ListView();
            lblGetlott = new Label();
            lsvBuylott = new ListView();
            label1 = new Label();
            pnlBalls = new Panel();
            panel2 = new Panel();
            label4 = new Label();
            picB1 = new PictureBox();
            lblB1 = new Label();
            panel1 = new Panel();
            picR6N = new PictureBox();
            lblR6 = new Label();
            label3 = new Label();
            picR3 = new PictureBox();
            picR1 = new PictureBox();
            picR2 = new PictureBox();
            picR4 = new PictureBox();
            lblR5 = new Label();
            picR5 = new PictureBox();
            lblR3 = new Label();
            lblR4 = new Label();
            lblR1 = new Label();
            lblR2 = new Label();
            label2 = new Label();
            picR6 = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            pnlTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlButton.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            pnlBalls.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picB1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picR6N).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picR3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picR1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picR2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picR4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picR5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picR6).BeginInit();
            SuspendLayout();
            // 
            // pnlTitle
            // 
            pnlTitle.Controls.Add(pictureBox1);
            pnlTitle.Controls.Add(lblTitle);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(1319, 98);
            pnlTitle.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Dock = DockStyle.Left;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(115, 98);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.IndianRed;
            lblTitle.BorderStyle = BorderStyle.Fixed3D;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("黑体", 24F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblTitle.ForeColor = SystemColors.ButtonFace;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1319, 98);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "双 色 球 随 机 选 号 器";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlButton
            // 
            pnlButton.Controls.Add(btnConfirm);
            pnlButton.Controls.Add(btnDelete);
            pnlButton.Controls.Add(brnClear);
            pnlButton.Controls.Add(btnSelect);
            pnlButton.Controls.Add(btnStop);
            pnlButton.Controls.Add(btnStart);
            pnlButton.Dock = DockStyle.Left;
            pnlButton.Location = new Point(0, 393);
            pnlButton.Name = "pnlButton";
            pnlButton.Size = new Size(178, 545);
            pnlButton.TabIndex = 2;
            // 
            // btnConfirm
            // 
            btnConfirm.Dock = DockStyle.Top;
            btnConfirm.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            btnConfirm.Location = new Point(0, 455);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(178, 91);
            btnConfirm.TabIndex = 5;
            btnConfirm.Text = "确认购买";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnDelete
            // 
            btnDelete.Dock = DockStyle.Top;
            btnDelete.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            btnDelete.Location = new Point(0, 364);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(178, 91);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "删除";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // brnClear
            // 
            brnClear.Dock = DockStyle.Top;
            brnClear.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            brnClear.Location = new Point(0, 273);
            brnClear.Name = "brnClear";
            brnClear.Size = new Size(178, 91);
            brnClear.TabIndex = 3;
            brnClear.Text = "清空";
            brnClear.UseVisualStyleBackColor = true;
            brnClear.Click += brnDelete_Click;
            // 
            // btnSelect
            // 
            btnSelect.Dock = DockStyle.Top;
            btnSelect.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            btnSelect.Location = new Point(0, 182);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(178, 91);
            btnSelect.TabIndex = 2;
            btnSelect.Text = "选择";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnStop
            // 
            btnStop.Dock = DockStyle.Top;
            btnStop.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            btnStop.Location = new Point(0, 91);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(178, 91);
            btnStop.TabIndex = 1;
            btnStop.Text = "停止";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnStart
            // 
            btnStart.Dock = DockStyle.Top;
            btnStart.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            btnStart.Location = new Point(0, 0);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(178, 91);
            btnStart.TabIndex = 0;
            btnStart.Text = "启动";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(178, 393);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(lsvGetlott);
            splitContainer1.Panel1.Controls.Add(lblGetlott);
            splitContainer1.Panel1.Paint += splitContainer1_Panel1_Paint;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(lsvBuylott);
            splitContainer1.Panel2.Controls.Add(label1);
            splitContainer1.Size = new Size(1141, 545);
            splitContainer1.SplitterDistance = 558;
            splitContainer1.TabIndex = 3;
            // 
            // lsvGetlott
            // 
            lsvGetlott.Dock = DockStyle.Fill;
            lsvGetlott.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lsvGetlott.Location = new Point(0, 51);
            lsvGetlott.Name = "lsvGetlott";
            lsvGetlott.Size = new Size(558, 494);
            lsvGetlott.TabIndex = 1;
            lsvGetlott.UseCompatibleStateImageBehavior = false;
            lsvGetlott.View = View.List;
            lsvGetlott.SelectedIndexChanged += lsvGetlott_SelectedIndexChanged;
            // 
            // lblGetlott
            // 
            lblGetlott.BackColor = Color.White;
            lblGetlott.Dock = DockStyle.Top;
            lblGetlott.Font = new Font("黑体", 15F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblGetlott.Location = new Point(0, 0);
            lblGetlott.Name = "lblGetlott";
            lblGetlott.Size = new Size(558, 51);
            lblGetlott.TabIndex = 0;
            lblGetlott.Text = "可选注";
            lblGetlott.TextAlign = ContentAlignment.MiddleCenter;
            lblGetlott.UseMnemonic = false;
            // 
            // lsvBuylott
            // 
            lsvBuylott.Dock = DockStyle.Fill;
            lsvBuylott.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lsvBuylott.Location = new Point(0, 51);
            lsvBuylott.Name = "lsvBuylott";
            lsvBuylott.Size = new Size(579, 494);
            lsvBuylott.TabIndex = 2;
            lsvBuylott.UseCompatibleStateImageBehavior = false;
            lsvBuylott.View = View.List;
            // 
            // label1
            // 
            label1.BackColor = Color.White;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("黑体", 15F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(579, 51);
            label1.TabIndex = 1;
            label1.Text = "已选注";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlBalls
            // 
            pnlBalls.BackColor = SystemColors.InactiveBorder;
            pnlBalls.BorderStyle = BorderStyle.FixedSingle;
            pnlBalls.Controls.Add(panel2);
            pnlBalls.Controls.Add(panel1);
            pnlBalls.Controls.Add(label2);
            pnlBalls.Controls.Add(picR6);
            pnlBalls.Dock = DockStyle.Top;
            pnlBalls.Location = new Point(0, 98);
            pnlBalls.Name = "pnlBalls";
            pnlBalls.Size = new Size(1319, 295);
            pnlBalls.TabIndex = 1;
            pnlBalls.Paint += pnlBalls_Paint;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label4);
            panel2.Controls.Add(picB1);
            panel2.Controls.Add(lblB1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(881, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(436, 245);
            panel2.TabIndex = 17;
            // 
            // label4
            // 
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Dock = DockStyle.Top;
            label4.Font = new Font("微软雅黑", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label4.ForeColor = Color.Blue;
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(434, 74);
            label4.TabIndex = 14;
            label4.Text = "蓝球区";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picB1
            // 
            picB1.Image = (Image)resources.GetObject("picB1.Image");
            picB1.Location = new Point(146, 113);
            picB1.Name = "picB1";
            picB1.Size = new Size(139, 91);
            picB1.SizeMode = PictureBoxSizeMode.Zoom;
            picB1.TabIndex = 6;
            picB1.TabStop = false;
            // 
            // lblB1
            // 
            lblB1.BackColor = Color.Transparent;
            lblB1.Font = new Font("黑体", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblB1.Location = new Point(338, 136);
            lblB1.Name = "lblB1";
            lblB1.Size = new Size(53, 33);
            lblB1.TabIndex = 13;
            lblB1.Text = "1";
            lblB1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(picR6N);
            panel1.Controls.Add(lblR6);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(picR3);
            panel1.Controls.Add(picR1);
            panel1.Controls.Add(picR2);
            panel1.Controls.Add(picR4);
            panel1.Controls.Add(lblR5);
            panel1.Controls.Add(picR5);
            panel1.Controls.Add(lblR3);
            panel1.Controls.Add(lblR4);
            panel1.Controls.Add(lblR1);
            panel1.Controls.Add(lblR2);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(881, 245);
            panel1.TabIndex = 15;
            panel1.Paint += panel1_Paint;
            // 
            // picR6N
            // 
            picR6N.Image = Properties.Resources.Red;
            picR6N.Location = new Point(690, 113);
            picR6N.Name = "picR6N";
            picR6N.Size = new Size(114, 91);
            picR6N.SizeMode = PictureBoxSizeMode.Zoom;
            picR6N.TabIndex = 15;
            picR6N.TabStop = false;
            // 
            // lblR6
            // 
            lblR6.BackColor = Color.Transparent;
            lblR6.Font = new Font("黑体", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblR6.Location = new Point(709, 74);
            lblR6.Name = "lblR6";
            lblR6.Size = new Size(72, 33);
            lblR6.TabIndex = 14;
            lblR6.Text = "1";
            lblR6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.Dock = DockStyle.Top;
            label3.Font = new Font("微软雅黑", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label3.ForeColor = Color.Red;
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(879, 74);
            label3.TabIndex = 13;
            label3.Text = "红球区";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picR3
            // 
            picR3.Image = Properties.Resources.Red;
            picR3.Location = new Point(295, 113);
            picR3.Name = "picR3";
            picR3.Size = new Size(114, 91);
            picR3.SizeMode = PictureBoxSizeMode.Zoom;
            picR3.TabIndex = 2;
            picR3.TabStop = false;
            // 
            // picR1
            // 
            picR1.Image = Properties.Resources.Red;
            picR1.Location = new Point(25, 113);
            picR1.Name = "picR1";
            picR1.Size = new Size(114, 91);
            picR1.SizeMode = PictureBoxSizeMode.Zoom;
            picR1.TabIndex = 0;
            picR1.TabStop = false;
            // 
            // picR2
            // 
            picR2.Image = Properties.Resources.Red;
            picR2.Location = new Point(161, 113);
            picR2.Name = "picR2";
            picR2.Size = new Size(114, 91);
            picR2.SizeMode = PictureBoxSizeMode.Zoom;
            picR2.TabIndex = 1;
            picR2.TabStop = false;
            // 
            // picR4
            // 
            picR4.Image = Properties.Resources.Red;
            picR4.Location = new Point(428, 113);
            picR4.Name = "picR4";
            picR4.Size = new Size(114, 91);
            picR4.SizeMode = PictureBoxSizeMode.Zoom;
            picR4.TabIndex = 3;
            picR4.TabStop = false;
            // 
            // lblR5
            // 
            lblR5.BackColor = Color.Transparent;
            lblR5.Font = new Font("黑体", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblR5.Location = new Point(581, 74);
            lblR5.Name = "lblR5";
            lblR5.Size = new Size(72, 33);
            lblR5.TabIndex = 11;
            lblR5.Text = "1";
            lblR5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picR5
            // 
            picR5.Image = Properties.Resources.Red;
            picR5.Location = new Point(557, 113);
            picR5.Name = "picR5";
            picR5.Size = new Size(114, 91);
            picR5.SizeMode = PictureBoxSizeMode.Zoom;
            picR5.TabIndex = 4;
            picR5.TabStop = false;
            // 
            // lblR3
            // 
            lblR3.BackColor = Color.Transparent;
            lblR3.Font = new Font("黑体", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblR3.Location = new Point(315, 74);
            lblR3.Name = "lblR3";
            lblR3.Size = new Size(72, 33);
            lblR3.TabIndex = 10;
            lblR3.Text = "1";
            lblR3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblR4
            // 
            lblR4.BackColor = Color.Transparent;
            lblR4.Font = new Font("黑体", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblR4.Location = new Point(447, 74);
            lblR4.Name = "lblR4";
            lblR4.Size = new Size(72, 33);
            lblR4.TabIndex = 9;
            lblR4.Text = "1";
            lblR4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblR1
            // 
            lblR1.BackColor = Color.Transparent;
            lblR1.Font = new Font("黑体", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblR1.Location = new Point(41, 74);
            lblR1.Name = "lblR1";
            lblR1.Size = new Size(72, 33);
            lblR1.TabIndex = 7;
            lblR1.Text = "1";
            lblR1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblR2
            // 
            lblR2.BackColor = Color.Transparent;
            lblR2.Font = new Font("黑体", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblR2.Location = new Point(179, 74);
            lblR2.Name = "lblR2";
            lblR2.Size = new Size(72, 33);
            lblR2.TabIndex = 8;
            lblR2.Text = "1";
            lblR2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = Color.IndianRed;
            label2.Dock = DockStyle.Bottom;
            label2.Font = new Font("黑体", 24F, FontStyle.Bold, GraphicsUnit.Point, 134);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(0, 245);
            label2.Name = "label2";
            label2.Size = new Size(1317, 48);
            label2.TabIndex = 14;
            label2.Text = "————————————选号————————————————";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picR6
            // 
            picR6.Image = Properties.Resources.Red;
            picR6.Location = new Point(661, 166);
            picR6.Name = "picR6";
            picR6.Size = new Size(102, 91);
            picR6.SizeMode = PictureBoxSizeMode.Zoom;
            picR6.TabIndex = 5;
            picR6.TabStop = false;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // timer2
            // 
            timer2.Tick += timer2_Tick_1;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1319, 938);
            Controls.Add(splitContainer1);
            Controls.Add(pnlButton);
            Controls.Add(pnlBalls);
            Controls.Add(pnlTitle);
            Name = "Home";
            Text = "Lottery";
            pnlTitle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlButton.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            pnlBalls.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picB1).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picR6N).EndInit();
            ((System.ComponentModel.ISupportInitialize)picR3).EndInit();
            ((System.ComponentModel.ISupportInitialize)picR1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picR2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picR4).EndInit();
            ((System.ComponentModel.ISupportInitialize)picR5).EndInit();
            ((System.ComponentModel.ISupportInitialize)picR6).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTitle;
        private Panel pnlButton;
        private SplitContainer splitContainer1;
        private Label lblTitle;
        private Panel pnlBalls;
        private Button brnClear;
        private Button btnSelect;
        private Button btnStop;
        private Button btnStart;
        private Button btnDelete;
        private PictureBox picB1;
        private PictureBox picR6;
        private PictureBox picR5;
        private PictureBox picR4;
        private PictureBox picR3;
        private PictureBox picR2;
        private PictureBox picR1;
        private Label lblR1;
        private Label lblB1;
        private Label lblR5;
        private Label lblR3;
        private Label lblR4;
        private Label lblR2;
        private System.Windows.Forms.Timer timer1;
        private Button btnConfirm;
        private Label lblGetlott;
        private ListView lsvGetlott;
        private ListView lsvBuylott;
        private Label label1;
        private Label label2;
        private Panel panel1;
        private Label label3;
        private Panel panel2;
        private Label label4;
        private Label lblR6;
        private PictureBox picR6N;
        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer2;
    }
}
