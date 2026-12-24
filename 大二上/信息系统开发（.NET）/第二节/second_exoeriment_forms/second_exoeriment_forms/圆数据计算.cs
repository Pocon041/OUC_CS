using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace second_exoeriment_forms
{
	public partial class Form_CircleCalculate : System.Windows.Forms.Form
	{

		public Form_CircleCalculate()
		{
			InitializeComponent();
			lblTitle.AutoSize = true;
		}

		private void Form1_Load(object sender, EventArgs e)
		{

		}

		private void label1_Click(object sender, EventArgs e)
		{

		}

		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
			if (rdoRadium.Checked)
			{
				txtRadius.Enabled = true;
				txtArea.Enabled = !rdoRadium.Checked;
				txtCalibre.Enabled = !rdoRadium.Checked;
				txtRound.Enabled = !rdoRadium.Checked;
			}
		}

		private void rdoCalibre_CheckedChanged(object sender, EventArgs e)
		{
			if (rdoCalibre.Checked)
			{
				txtCalibre.Enabled = true;
				txtArea.Enabled = !rdoCalibre.Checked;
				txtRadius.Enabled = !rdoCalibre.Checked;
				txtRound.Enabled = !rdoCalibre.Checked;
			}
		}

		private void rdoRound_CheckedChanged(object sender, EventArgs e)
		{
			if (rdoRound.Checked)
			{
				txtRound.Enabled = true;
				txtArea.Enabled = !rdoRound.Checked;
				txtCalibre.Enabled = !rdoRound.Checked;
				txtRadius.Enabled = !rdoRound.Checked;
			}
		}

		private void rdoArea_CheckedChanged(object sender, EventArgs e)
		{
			if (rdoArea.Checked)
			{
				txtArea.Enabled = true;
				txtRadius.Enabled = !rdoArea.Checked;
				txtCalibre.Enabled = !rdoArea.Checked;
				txtRound.Enabled = !rdoArea.Checked;
			}
		}

		private void lblTitle_Click(object sender, EventArgs e)
		{

		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (rdoRadium.Checked) {
				if (double.TryParse(txtRadius.Text, out double radius))
				{
					txtCalibre.Text = (radius * 2).ToString();
					txtRound.Text = (radius * 2 * Math.PI).ToString();
					txtArea.Text = (radius* radius * Math.PI).ToString();
					MessageBox.Show("半径为：" + radius + Environment.NewLine + "直径为：" + txtCalibre.Text + Environment.NewLine + "周长为：" + txtRound.Text + Environment.NewLine + "面积为：" + txtArea.Text,"计算结果",MessageBoxButtons.OK);
				}
				else
				{
					MessageBox.Show("请输入有效的半径值。", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			if (rdoCalibre.Checked) {
                if (double.TryParse(txtCalibre.Text, out double calibre))
                {
                    txtRadius.Text = (calibre /2).ToString();
                    txtArea.Text =((calibre / 2) * (calibre / 2)*Math.PI).ToString();
                    txtRound.Text = (calibre * Math.PI).ToString();
                    MessageBox.Show("半径为：" + txtRadius.Text + Environment.NewLine + "直径为：" + txtCalibre.Text + Environment.NewLine + "周长为：" + txtRound.Text + Environment.NewLine + "面积为：" + txtArea.Text, "计算结果", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show("请输入有效的直径值。", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
			if (rdoRound.Checked) { 
				if(double.TryParse(txtRound.Text, out double round))
				{
					txtRadius.Text= (round / 2/Math.PI).ToString();
					txtCalibre.Text= (round / Math.PI).ToString();
					txtArea.Text= ((round / 2 / Math.PI)* (round / 2 / Math.PI)*Math.PI).ToString();
                    MessageBox.Show("半径为：" + txtRadius.Text + Environment.NewLine + "直径为：" + txtCalibre.Text + Environment.NewLine + "周长为：" + txtRound.Text + Environment.NewLine + "面积为：" + txtArea.Text, "计算结果", MessageBoxButtons.OK);
                }
				else
				{
                    MessageBox.Show("请输入有效的周长值。", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
			}
			if (rdoArea.Checked) { 
				if(double.TryParse(txtArea.Text, out double area))
				{
					txtRadius.Text=(Math.Sqrt(area / Math.PI)).ToString();
					txtCalibre.Text = (Math.Sqrt(area / Math.PI) * 2).ToString();
					txtRound.Text= (Math.Sqrt(area / Math.PI) * 2*Math.PI).ToString();
                    MessageBox.Show("半径为：" + txtRadius.Text + Environment.NewLine + "直径为：" + txtCalibre.Text + Environment.NewLine + "周长为：" + txtRound.Text + Environment.NewLine + "面积为：" + txtArea.Text, "计算结果", MessageBoxButtons.OK);
                }
			}
		}
	}
}
