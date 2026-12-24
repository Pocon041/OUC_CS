using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 计算矩阵对角线相乘
{

	public partial class formSquare : Form
	{
		private Random random;
		private void FillRand()
		{
			for (int row = 0; row < dgvMatrix.RowCount; row++)
			{
				for (int col = 0; col < dgvMatrix.ColumnCount; col++)
				{
					int randomValue = random.Next(-100, 100);
					dgvMatrix.Rows[row].Cells[col].Value = randomValue;
				}
			}
		}
		private void InitializeDataGridView()
		{
			dgvMatrix.RowCount = 5;
			dgvMatrix.ColumnCount = 4;
			dgvMatrix.ColumnHeadersVisible = false; // 列头隐藏 
			dgvMatrix.RowHeadersVisible = false; // 行头隐藏 
			dgvMatrix.AllowUserToResizeColumns = false;
			dgvMatrix.AllowUserToResizeRows = false;
			dgvMatrix.AllowUserToAddRows = false;
			//dgvMatrix.Rows.Add();
			foreach (DataGridViewColumn column in dgvMatrix.Columns)
			{
				column.Width = 50; 
			}
			foreach (DataGridViewRow row in dgvMatrix.Rows)
			{
				row.Height = 50; 
			}
			

		}
		
	   
		public formSquare()
		{
			InitializeComponent();
			random = new Random();
			InitializeDataGridView();
			FillRand();
		}

		private void formSquare_Load(object sender, EventArgs e)
		{

		}

		private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			
			int diagonalSum = 0;
			for (int i = 0; i < 4; i++)
			{
				// 计算主对角线  
				if (dgvMatrix.Rows[i].Cells[i].Value != null)
				{
					if (int.TryParse(dgvMatrix.Rows[i].Cells[i].Value.ToString(), out int value))
					{
						diagonalSum += value;
					}
					else
					{
						MessageBox.Show($"行 {i + 1} 列 {i + 1} 的值不是有效的整数。");
						return;
					}
				}

				// 计算副对角线  
				int j = 3 - i; 
				if (dgvMatrix.Rows[i].Cells[j].Value != null)
				{
					if (int.TryParse(dgvMatrix.Rows[i].Cells[j].Value.ToString(), out int value))
					{
						diagonalSum += value;
					}
					else
					{
						MessageBox.Show($"行 {i + 1} 列 {j + 1} 的值不是有效的整数。");
						return;
					}
				}
			}


			MessageBox.Show($"对角线元素之和为: {diagonalSum}");
			
			//MessageBox.Show(dataGridView.RowCount.ToString() );

		}
	}
}
