using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace symbol
{
    public partial class Form1 : UIForm 
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void uiAvatar2_MouseEnter(object sender, EventArgs e)
        {
            uiAvatar2.Symbol = 261552;
        }

        private void uiAvatar2_MouseLeave(object sender, EventArgs e)
        {
            uiAvatar2.Symbol = 261550;
        }
    }
}
