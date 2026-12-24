using MySql.Data.MySqlClient;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Bookmanager
{
    public partial class FUser : UIForm2
    {

        FLogin _fLogin;
        public FUser(FLogin fLogin)
        {
            InitializeComponent();
            initialize_Drag();
            this.Text = "欢迎 " + fLogin.username + "~ ";
            _fLogin = fLogin;
        }
        MySqlConnection conn = new MySqlConnection();
        MySqlCommand comm = new MySqlCommand();
        MySqlDataReader dr;

        public void fillUserInfo()
        {
            string strcmd = $"select username,passwd,nickname,phonenum,email from users where username = '{_fLogin.username}';";
            comm.CommandText = strcmd;
            dr = comm.ExecuteReader();
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    txtusernameINFO.Text = dr["username"].ToString();
                    txtpasswdINFO.Text = dr["passwd"].ToString();
                    txtnicknameINFO.Text = dr["nickname"].ToString();
                    txtphonenumINFO.Text = dr["phonenum"].ToString();
                    txtemailINFO.Text = dr["email"].ToString();
                }
            }
            dr.Close();
        }

        private void FUser_Load(object sender, EventArgs e)
        {
            try
            {
                conn.ConnectionString = "Database=library;Data Source=localhost;User Id=root;Password=REPLACE_LOCALLY";
                conn.Open();
                comm.Connection = conn;
                //MessageBox.Show("数据库连接成功！");
            }
            catch (Exception ex)
            {
                MessageBox.Show("数据库连接失败！" + ex.Message);
            }
            timer1.Start();
            fillUserInfo();
            string strcmd = $"select recordID 借阅编号, bookID 图书编号, borrowtime 借阅时间, returntime 归还时间, isreturned 已归还, isovertime 已超时 from record where username = '{_fLogin.username}';";
            SqlHelper.Fiil(strcmd, dgvrecordINFO);
            strcmd = $"SELECT COUNT(*) FROM record WHERE username = '{_fLogin.username}'  AND MONTH(borrowtime) = MONTH(CURDATE()) AND YEAR(borrowtime) = YEAR(CURDATE());  ";
            comm.CommandText = strcmd;
            dr = comm.ExecuteReader();
            int count = 0;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    count = dr.GetInt32(0);
                }
            }
            dr.Close();
            lblBookAllINFO.Text = $"本月一共阅读{count}本书";
        }

        private void uiNavMenu1_MenuItemClick(TreeNode node, NavMenuItem item, int pageIndex)
        {

        }

        private void uiSmoothLabel5_Click(object sender, EventArgs e)
        {

        }

        private void uiPanel4_Click(object sender, EventArgs e)
        {

        }

        private void uiPanel1_Click(object sender, EventArgs e)
        {

        }

        private void tbgReturnbook_Click(object sender, EventArgs e)
        {

        }



        private void btnBorSear_Click(object sender, EventArgs e)
        {
            string bookID = txtBorBookID.Text;
            comm.CommandText = $"select * from book where bookID = '{bookID}';";
            dr = comm.ExecuteReader();
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    txtBorauthor.Text = dr["author"].ToString();
                    txtBorBookname.Text = dr["bookname"].ToString();
                    txtBorpublisher.Text = dr["publisher"].ToString();
                }
            }
            else
            {
                MessageBox.Show($"书号{bookID}不存在");
            }
            dr.Close();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString();
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            string bookID = txtBorBookID.Text;
            comm.CommandText = $"select * from book where bookID = '{bookID}';";
            dr = comm.ExecuteReader();
            int stock = 0;
            if (dr.Read())
            {
                stock = dr.GetInt32(7); //注意这个7是列数（从0开始），不利于维护，不太好
            }
            dr.Close();
            string username = _fLogin.username;
            string borrowtime = DateTime.Now.ToString("yyyy-MM-dd");
            string returntime = DateTime.Now.AddDays(30).ToString("yyyy-MM-dd");

            string strcmd = $"insert into record(username,bookID,borrowtime,returntime,isreturned,isovertime)" +
                $"values('{username}','{bookID}','{borrowtime}','{returntime}','0','0');";
            //SqlHelper.Execute(strcmd, dr);
            string strcmd2 = $"update book set stock = stock-1 where bookID = '{bookID}' and stock >0;";

            if (stock > 0)
            {
                txtuserBortime.Text = borrowtime;
                txtuserRettime.Text = returntime;
                if (SqlHelper.Execute(strcmd, dr))
                {
                    MessageBox.Show("借阅成功");
                }
                SqlHelper.Execute(strcmd2, dr);
            }
            else
            {
                MessageBox.Show("出错了，请检查书号是否输入正确");
            }
        }

        private void btnUserSearBook_Click(object sender, EventArgs e)
        {
            string cmdkey;  //搜索关键词的指令

            //where有无
            string cmdwhere;
            if (cmbkey.Text != "无" || cmbcategory.Text != "全部")
            {
                cmdwhere = "where";
            }
            else
            {
                cmdwhere = "";
            }

            //and有无
            string cmdand;
            if (cmbkey.Text != "无" && cmbcategory.Text != "全部")
            {
                cmdand = "and";
            }
            else
            {
                cmdand = "";
            }


            //假如有关键词搜索
            string keytext; //将cmb中中文转化为字段名
            if (cmbkey.Text != "无")
            {
                switch (cmbkey.Text)
                {
                    case "书名": keytext = "bookname"; break;
                    case "作者": keytext = "author"; break;
                    case "出版社": keytext = "publisher"; break;
                    default: keytext = "bookname"; break;//有待商榷
                }
                string cmbkeyword = cmbkey.Text;
                string txtkeyword = txtkey.Text;
                if (chkLikeSear.Checked)
                {
                    cmdkey = $"{keytext} like '%{txtkey.Text}%'";
                }
                else
                {
                    cmdkey = $"{keytext} = '{txtkey.Text}'";
                }

            }
            else
            {
                cmdkey = "";
            }

            //假如有类型搜索
            string cmdcategory; //搜索指定分类的指令
            if (cmbcategory.Text != "全部")
            {
                if (chkLikeSear.Checked)
                {
                    cmdcategory = $"category like '%{cmbcategory.Text}%'";
                }
                else
                {
                    cmdcategory = $"category = '{cmbcategory.Text}'";
                }

            }
            else
            {
                cmdcategory = "";
            }

            //排序的语句添加
            string cmdorder;
            if (rdoOrderBookID.Checked)
            {
                cmdorder = "Order by bookID";
            }
            else if (rdoOrderBookname.Checked)
            {
                cmdorder = "Order by bookname";
            }
            else
            {
                cmdorder = "";
            }

            //搜索
            lvwBook.Items.Clear();

            string str = $"select bookID,bookname,publisher,author from book {cmdwhere} {cmdkey} {cmdand} {cmdcategory}{cmdorder};";
            comm.CommandText = str;
            try
            {
                dr = comm.ExecuteReader();
                while (dr.Read())
                {
                    string bookID = dr["bookID"].ToString();
                    string bookname = dr["bookname"].ToString();
                    string publisher = dr["publisher"].ToString();
                    string author = dr["author"].ToString();

                    ListViewItem item = new ListViewItem(bookID);
                    item.SubItems.Add(bookname);
                    item.SubItems.Add(author);
                    item.SubItems.Add(publisher);
                    lvwBook.Items.Add(item);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                dr.Close();
            }

        }

        private void btnRetSear_Click(object sender, EventArgs e)
        {
            string bookID = txtRetBookID.Text;
            comm.CommandText = $"select * from book where bookID = '{bookID}';";
            dr = comm.ExecuteReader();
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    txtRetauthor.Text = dr["author"].ToString();
                    txtRetbookname.Text = dr["bookname"].ToString();
                    txtRetpublisher.Text = dr["publisher"].ToString();
                }
            }
            else
            {
                MessageBox.Show($"书号{bookID}不存在");
            }
            dr.Close();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            string bookID = txtRetBookID.Text;
            string strcmd = $"update book set stock = stock + 1 where bookID={bookID};";
            string strcmd2 = $"update record set isreturned = '1' where username='{_fLogin.username}' and bookID='{bookID}';";
            SqlHelper.Execute(strcmd, dr);
            if (SqlHelper.Execute(strcmd2, dr))
            {
                MessageBox.Show("还书成功");
            }
        }

        public void initialize_Drag()
        {
            this.lvwBook.AllowDrop = true;
            this.lvwBorrow.AllowDrop = true;

            this.lvwBook.ItemDrag += new ItemDragEventHandler(ListDragSource_ItemDrag);
            this.lvwBorrow.ItemDrag += new ItemDragEventHandler(ListDragSource_ItemDrag);

            this.lvwBorrow.DragLeave += new EventHandler(ListDragTarget_DragLeave);
            this.lvwBorrow.DragEnter += new DragEventHandler(ListDragTarget_DragEnter);
            this.lvwBorrow.DragDrop += new DragEventHandler(ListDragTarget_DragDrop);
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

        private void btnQuickBorrow_Click(object sender, EventArgs e)
        {
            bool flag = true;
            string borrowtime = DateTime.Now.ToString("yyyy-MM-dd");
            string returntime = DateTime.Now.AddDays(30).ToString("yyyy-MM-dd");
            foreach (var item in lvwBorrow.Items)
            {
                ListViewItem book = item as ListViewItem;   //直接将item转化为string 得到的是ListViewItem: {3}
                string bookID = book.Text.ToString();
                string strcmd = $"insert into record(username,bookID,borrowtime,returntime,isreturned,isovertime)" +
                $"values('{_fLogin.username}','{bookID}','{borrowtime}','{returntime}','0','0');";
                if (SqlHelper.Execute(strcmd, dr)) { flag = false; }
                string strcmd2 = $"update book set stock = stock-1 where bookID = '{bookID}' and stock >0;";
                SqlHelper.Execute(strcmd2, dr);
            }
            if (!flag) { MessageBox.Show("借阅成功！"); }
            lvwBorrow.Clear();
        }

        private bool IsValidEmail(string email)
        {
            // 简单的邮箱格式验证  
            return (System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^.]+@[^.]+\.[^.]+$") || string.IsNullOrEmpty(email));
        }

        private bool IsValidPhoneNumber(string phoneNumber)
        {
            // 检查电话号码是否为11位数字  
            return (System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^\d{11}$") || string.IsNullOrEmpty(phoneNumber));
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            //txtusernameINFO.Enabled = true;  用户名不可修改
            txtpasswdINFO.Enabled = true;
            txtnicknameINFO.Enabled = true;
            txtemailINFO.Enabled = true;
            txtphonenumINFO.Enabled = true;


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string npasswd = txtpasswdINFO.Text;
            string nnickname = txtnicknameINFO.Text;
            string nemail = txtemailINFO.Text;
            string nphonnum = txtphonenumINFO.Text;

            string strcmd = $"update users set passwd = '{npasswd}',nickname = '{nnickname}',email='{nemail}',phonenum='{nphonnum}'where username = '{_fLogin.username}';";

            if (txtpasswdINFO.Text.IsNullOrEmpty())
            {
                errorAccount.SetError(txtpasswdINFO, "密码不能为空");
                return;
            }
            if (!IsValidEmail(nemail))
            {
                errorAccount.SetError(txtemailINFO, "邮箱格式不正确");
                return;
            }

            if (!IsValidPhoneNumber(nphonnum.ToString()))
            {
                errorAccount.SetError(txtphonenumINFO, "电话号码格式不正确");
                return;
            }
            if (SqlHelper.Execute(strcmd, dr))
            {
                MessageBox.Show("修改成功");
                errorAccount.Clear();
                txtpasswdINFO.Enabled = false;
                txtnicknameINFO.Enabled = false;
                txtemailINFO.Enabled = false;
                txtphonenumINFO.Enabled = false;
            }
        }

        private void btnUpdateRecordINFO_Click(object sender, EventArgs e)
        {
            string strcmd = $"select recordID 借阅编号, bookID 图书编号, borrowtime 借阅时间, returntime 归还时间, isreturned 已归还, isovertime 已超时 from record where username = '{_fLogin.username}';";
            SqlHelper.Fiil(strcmd, dgvrecordINFO);
            strcmd = $"SELECT COUNT(*) FROM record WHERE username = '{_fLogin.username}'  AND MONTH(borrowtime) = MONTH(CURDATE()) AND YEAR(borrowtime) = YEAR(CURDATE());  ";
            comm.CommandText = strcmd;
            dr = comm.ExecuteReader();
            int count = 0;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    count = dr.GetInt32(0);
                }
            }
            dr.Close();
            lblBookAllINFO.Text = $"本月一共阅读{count}本书";
        }
    }
}
