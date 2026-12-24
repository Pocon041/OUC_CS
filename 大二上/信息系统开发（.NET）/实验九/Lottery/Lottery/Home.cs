using System.Windows.Forms;

namespace Lottery
{
	public partial class Home : Form
	{
		public DoubleChoromosphere balls = new DoubleChoromosphere();

		public Home()
		{
			InitializeComponent();
			initialize_Drag();
			Initialize();
			
		}

		private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		private bool isRunnning = false;

		public bool isRotating = false;

		private void btnStart_Click(object sender, EventArgs e)
		{
			if (!isRunnning)
			{
				btnStart.Enabled = false;
				btnStop.Enabled = true;
				isRunnning = true;
				timer1.Start();
			}
			if (!isRotating)
			{
				isRotating = true;
				timer2.Start();
			}
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			balls.Selector(balls.redNumbers, balls.blueNumber);
			this.lblR1.Text = balls.redNumbers[0].ToString();
			this.lblR2.Text = balls.redNumbers[1].ToString();
			this.lblR3.Text = balls.redNumbers[2].ToString();
			this.lblR4.Text = balls.redNumbers[3].ToString();
			this.lblR5.Text = balls.redNumbers[4].ToString();
			this.lblR6.Text = balls.redNumbers[5].ToString();
			this.lblB1.Text = balls.blueNumber.ToString();
		}

		private void btnStop_Click(object sender, EventArgs e)
		{
			if (isRunnning)
			{
				btnStop.Enabled = false;
				btnStart.Enabled = true;
				isRunnning = false;
				timer1.Stop();
			}
			if (isRotating)
			{
				isRotating = false;
				//timer1.Stop();
				timer2.Stop();
				//pictureBox1.Image = originalImage;
			}

			//ListViewItem item = new ListViewItem(balls.redNumbers[0].ToString());
			//for (int i = 1; i < balls.redNumbers.Length; i++)
			//{
			//    item.SubItems.Add(balls.redNumbers[i].ToString());
			//}
			//item.SubItems.Add(balls.blueNumber.ToString());
			//lsvGetlott.Items.Add(item);

			string str = "";
			balls.InsertionSort(balls.redNumbers);
			for (int i = 0; i < 6; i++)
			{
				str += balls.redNumbers[i].ToString("D2");
				str += "  ";
			}
			str += balls.blueNumber.ToString("D2") + "      ";

			ListViewItem item = new ListViewItem(str);
			lsvGetlott.Items.Add(item);
			item.Selected = true;

		}

		private void brnDelete_Click(object sender, EventArgs e)
		{
			DialogResult MsgBoxResult;
			MsgBoxResult = MessageBox.Show("确定要清空可选注吗？",
				"警告",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Exclamation,
				MessageBoxDefaultButton.Button2
				);
			if (MsgBoxResult == DialogResult.Yes)
			{
				this.lsvGetlott.Items.Clear();
			}
		}

		private void btnSelect_Click(object sender, EventArgs e)
		{
			List<ListViewItem> selectItem = new List<ListViewItem>();

			foreach (ListViewItem item in lsvGetlott.SelectedItems)
			{
				selectItem.Add(item);
			}
			foreach (ListViewItem item in selectItem)
			{
				ListViewItem newitem = new ListViewItem(item.Text);
				lsvBuylott.Items.Add(newitem);
			}
			foreach (ListViewItem item in selectItem)
			{
				lsvGetlott.Items.Remove(item);
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			List<ListViewItem> removeItem = new List<ListViewItem>();

			foreach (ListViewItem item in lsvBuylott.SelectedItems)
			{
				removeItem.Add(item);
			}

			DialogResult MsgBoxResult;
			MsgBoxResult = MessageBox.Show("确定要删除所选的注吗吗？",
				"警告",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Exclamation,
				MessageBoxDefaultButton.Button2
				);
			if (MsgBoxResult == DialogResult.Yes)
			{
				foreach (ListViewItem item in removeItem)
				{
					lsvBuylott.Items.Remove(item);
				}
			}
		}

		private void lsvGetlott_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void pnlBalls_Paint(object sender, PaintEventArgs e)
		{

		}

		private void panel1_Paint(object sender, PaintEventArgs e)
		{

		}

		private void timer2_Tick(object sender, EventArgs e)
		{
		}

		private void timer2_Tick_1(object sender, EventArgs e)
		{
			Bitmap b = new Bitmap(pictureBox1.Image);
			//b.RotateFlip(RotateFlipType.Rotate90FlipXY);
			b.RotateFlip(RotateFlipType.Rotate90FlipNone);
			pictureBox1.Image = b;
		}

		private void btnConfirm_Click(object sender, EventArgs e)
		{
			int i = 1;
			string lottery = "购买成功！   ";
			lottery += "共" + (lsvBuylott.Items.Count.ToString()) + "注\n";
			if (lsvBuylott.Items.Count == 0) 
			{
				MessageBox.Show("还未购买任何彩票");
				return;
			}
			foreach(ListViewItem item in lsvBuylott.Items)
			{
				lottery += "第"+ i+ "注:   ";
				lottery += item.Text.ToString();
				lottery += '\n';
				i++;
			}
			this.lsvBuylott.Items.Clear();
			MessageBox.Show(lottery);
		}

        public void initialize_Drag()
        {
            this.lsvGetlott.AllowDrop = true;
            this.lsvBuylott.AllowDrop = true;

            this.lsvGetlott.ItemDrag += new ItemDragEventHandler(ListDragSource_ItemDrag);
            this.lsvBuylott.ItemDrag += new ItemDragEventHandler(ListDragSource_ItemDrag);

            this.lsvBuylott.DragLeave += new EventHandler(ListDragTarget_DragLeave);
            this.lsvBuylott.DragEnter += new DragEventHandler(ListDragTarget_DragEnter);
            this.lsvBuylott.DragDrop += new DragEventHandler(ListDragTarget_DragDrop);
        }
        private ListView sourceListView; // 用于存储源ListView的引用  

        /// <summary>  
        /// 拖拽ListView中的Item时触发事件  
        /// </summary>  
        private void ListDragSource_ItemDrag(object sender, ItemDragEventArgs e)
        {
            sourceListView = sender as ListView; // 记录源ListView  
            ListView lstView = sourceListView;
            if (lstView != null)
            {
                lstView.DoDragDrop(lstView.SelectedItems, DragDropEffects.Move);
            }
        }

        /// <summary>  
        /// 当ListView中的项(Item)托离ListView时触发  
        /// </summary>  
        private void ListDragTarget_DragLeave(object sender, EventArgs e)
        {
            // 这里不需要实现任何逻辑  
        }

        /// <summary>  
        /// 拖拽完成时出发  
        /// </summary>  
        private void ListDragTarget_DragDrop(object sender, DragEventArgs e)
        {
            ListView targetListView = sender as ListView;

            // 获取拖动的数据  
            var items = (ListView.SelectedListViewItemCollection)e.Data.GetData(typeof(ListView.SelectedListViewItemCollection));
            if (items != null && items.Count > 0)
            {
                foreach (ListViewItem item in items)
                {
                    ListViewItem itemTemp = (ListViewItem)item.Clone();
                    itemTemp.Name = item.Text;
                    if (!targetListView.Items.ContainsKey(itemTemp.Name))
                    {
                        targetListView.Items.Add(itemTemp);
                    }
                    // 从源ListView中删除已拖的项  
                    sourceListView.Items.Remove(item);
                }
            }
        }

        /// <summary>  
        /// 当拖入ListView时除非  
        /// </summary>  
        private void ListDragTarget_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }

        public void Initialize()
        {
            lblR1.Parent = picR1;
            lblR1.Location = new Point(20, 30);
            lblR2.Parent = picR2;
            lblR2.Location = new Point(20, 30);
            lblR3.Parent = picR3;
            lblR3.Location = new Point(20, 30);
            lblR4.Parent = picR4;
            lblR4.Location = new Point(20, 30);
            lblR5.Parent = picR5;
            lblR5.Location = new Point(20, 30);
            lblR6.Parent = picR6N;
            lblR6.Location = new Point(20, 30);
            lblB1.Parent = picB1;
            lblB1.Location = new Point(40, 30);
            timer1.Interval = 40;
            this.btnStop.Enabled = false;
			initialize_Drag();
        }
    }
}


