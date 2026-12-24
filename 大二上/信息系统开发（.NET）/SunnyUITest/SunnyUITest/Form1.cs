using Sunny.UI;

namespace SunnyUITest
{
    public partial class Form1 : UIForm
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void uiComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Aside_MenuItemClick(TreeNode node, NavMenuItem item, int pageIndex)
        {
            if (node == null) { return; }
            if (item.Tag.ToString() == 1.ToString())
            {
                Application.Exit();
            }
        }
    }
}
