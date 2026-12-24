using MySql.Data.MySqlClient;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Reflection.PortableExecutable;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Bookmanager
{
    public partial class FRoot : UIForm2
    {
        public UIBarOption option;
        //public UIBarOption option1;
        public FRoot()
        {
            InitializeComponent();
            initialize_UIChartBook();
        }
        MySqlConnection conn = new MySqlConnection();
        MySqlCommand comm = new MySqlCommand();
        MySqlDataReader dr;
        //MySqlDataAdapter adapter = new MySqlDataAdapter();
        //DataSet ds = new DataSet();



        private void txtBookinfo_TextChanged(object sender, EventArgs e)
        {

        }

        private void uiSplitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void FRoot_Load(object sender, EventArgs e)
        {
            string str = "select bookID 书号,bookname 书名,author 作者,publisher 出版社,publishdate 出版日期,price 定价,category 图书分类,stock 库存数量 from book";
            SqlHelper.Fiil(str, dgvBook);
            str = "select username 用户名,nickname 昵称, admin 管理员权限,phonenum 电话号码,email 电子邮箱 from users";
            SqlHelper.Fiil(str, dgvuser);
            str = "select recordID 借阅编码,username 借阅者,bookID 书号,borrowtime 借阅时间,returntime 最晚归还时间, isreturned 是否归还,isovertime 是否逾期 from record";
            SqlHelper.Fiil(str, dgvRecord);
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

        }

        private void uiButton5_Click(object sender, EventArgs e)
        {
            string str = "select bookID 书号,bookname 书名,author 作者,publisher 出版社,publishdate 出版日期,price 定价,category 图书分类,stock 库存数量 from book";
            SqlHelper.Fiil(str, dgvBook);
        }

        private void btnFBook_Click(object sender, EventArgs e)
        {
            string key = cbbKey.Text;
            if (key == "书名")
            {
                string bookname = txtkey.Text.ToString();
                comm.CommandText = "select * from book where bookname=" + "'" + bookname + "';";
                dr = comm.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        //MessageBox.Show(dr["bookname"].ToString());
                        txtbookname.Text = dr["bookname"].ToString();
                        txtbookid.Text = dr["bookID"].ToString();
                        txtpublisher.Text = dr["publisher"].ToString();
                        txtauthor.Text = dr["author"].ToString();
                        txtcategory.Text = dr["category"].ToString();
                        txtprice.Text = dr["price"].ToString();
                        txtpublishdate.Text = dr["publishdate"].ToString();
                        txtstock.Text = dr["stock"].ToString();
                    }
                }
                else
                {
                    MessageBox.Show($"不存在书名{bookname}");
                }
                dr.Close();
            }
            if (key == "书号")
            {
                string bookID = txtkey.Text.ToString();
                comm.CommandText = "select * from book where bookID='" + bookID + "';";
                dr = comm.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        txtbookname.Text = dr["bookname"].ToString();
                        txtbookid.Text = dr["bookID"].ToString();
                        txtpublisher.Text = dr["publisher"].ToString();
                        txtauthor.Text = dr["author"].ToString();
                        txtcategory.Text = dr["category"].ToString();
                        txtprice.Text = dr["price"].ToString();
                        txtpublishdate.Text = dr["publishdate"].ToString();
                        txtstock.Text = dr["stock"].ToString();
                    }

                }
                else
                {
                    MessageBox.Show($"不存在书号{bookID}");
                }
                dr.Close();
            }
            if (key == "出版社")
            {
                string publisher = txtkey.Text.ToString();
                string strcmd = "select bookID 书号,bookname 书名,author 作者,publisher 出版社,publishdate 出版日期,price 定价,category 图书分类,stock 库存数量 from book where publisher='" + publisher + "';";
                SqlHelper.Fiil(strcmd, dgvBook);
            }
            if (key == "作者")
            {
                string author = txtkey.Text.ToString();
                string strcmd = "select bookID 书号,bookname 书名,author 作者,publisher 出版社,publishdate 出版日期,price 定价,category 图书分类,stock 库存数量 from book where author='" + author + "';";
                SqlHelper.Fiil(strcmd, dgvBook);
            }
            if (key == "图书分类")
            {
                string category = txtkey.Text.ToString();
                string strcmd = "select bookID 书号,bookname 书名,author 作者,publisher 出版社,publishdate 出版日期,price 定价,category 图书分类,stock 库存数量 from book where category='" + category + "';";
                SqlHelper.Fiil(strcmd, dgvBook);
            }
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            if (txtbookid == null || txtbookname == null)
            {
                MessageBox.Show("书号和书名不能为空");
            }
            else
            {
                comm.CommandText = $"insert into book(bookname,bookid,author,publisher,publishdate,price,category,stock)" +
                    $" values('{txtbookname.Text.ToString()}','{txtbookid.Text.ToString()}','{txtauthor.Text.ToString()}','{txtpublisher.Text.ToString()}'," +
                    $"'{txtpublishdate.Text.ToString()}','{txtprice.Text.ToDouble()}','{txtcategory.Text.ToString()}','{txtstock.Text.ToInt()}');";
                try
                {
                    dr = comm.ExecuteReader();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    dr.Close();
                }
            }
        }

        private void btnDelBook_Click(object sender, EventArgs e)
        {
            if (txtbookid == null || txtbookname == null)
            {
                MessageBox.Show("书号或书名不能为空");
            }
            else
            {
                string bookname = txtbookname.Text.ToString();
                string bookID = txtbookid.Text.ToString();
                try
                {
                    comm.CommandText = $"delete from book where bookID='{bookID}';";
                    dr = comm.ExecuteReader();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                dr.Close();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbltime.Text = DateTime.Now.ToString();
        }

        private void btnFuser_Click(object sender, EventArgs e)
        {
            if (cbbuserkey.Text == "用户名")
            {
                string username = txtuserkey.Text.ToString();
                comm.CommandText = "select * from users where username='" + username + "';";
                dr = comm.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        txtuname.Text = dr["username"].ToString();
                        txtunickname.Text = dr["nickname"].ToString();
                    }

                }
                else
                {
                    MessageBox.Show($"不存在用户{username}");
                }
                dr.Close();
            }
        }

        private void btnFuserAll_Click(object sender, EventArgs e)
        {
            string str = "select username 用户名,nickname 昵称, admin 管理员权限,phonenum 电话号码,email 邮箱 from users";
            SqlHelper.Fiil(str, dgvuser);
        }

        private void btnResetPass_Click(object sender, EventArgs e)
        {
            string strcmd = "update users set passwd = 'REPLACE_LOCALLY' where username = '" + txtuname.Text.ToString() + "';";
            if (SqlHelper.Execute(strcmd, dr))
            {
                MessageBox.Show($"用户{txtuname.Text}密码重置成功，为123456");
            }
        }

        private void btnDelUser_Click(object sender, EventArgs e)
        {
            string username = txtuname.Text.ToString();
            string strcmd = $"delete from users where username='{username}';";
            if (SqlHelper.Execute(strcmd, dr))
            {
                MessageBox.Show($"用户{txtuname.Text}删除成功");
            }
        }

        private void btnChangeBookInfo_Click(object sender, EventArgs e)
        {
            string bookID = txtbookid.Text.ToString();
            string bookname = txtbookname.Text.ToString();
            string author = txtauthor.Text.ToString();
            string publisher = txtpublisher.Text.ToString();
            string publishdate = txtpublishdate.Text.ToString();
            double price = txtprice.Text.ToDouble();
            string category = txtcategory.Text.ToString();
            int stock = txtstock.Text.ToInt();

            string strcmd = $"update book set bookname = '{bookname}',author='{author}',publisher='{publisher}',publishdate='{publishdate}',price = '{price}',stock = '{stock}',category='{category}' where bookID = '{bookID}';";
            if (SqlHelper.Execute(strcmd, dr))
            {
                MessageBox.Show($"图书信息修改成功");
            }


        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            string str = "select recordID 借阅编码,username 借阅者,bookID 书号,borrowtime 借阅时间,returntime 最晚归还时间, isreturned 是否归还,isovertime 是否逾期 from record";
            SqlHelper.Fiil(str, dgvRecord);
        }

        private void btnSearRecord_Click(object sender, EventArgs e)
        {
            chkRecisreturned.Checked = false;
            chkRecIsovertime.Checked = false;

            string strkey = "";
            string strkeyword = txtkeyRecord.Text.ToString();

            switch (cmbkeyRecord.Text.ToString())
            {
                case "借阅编号": strkey = "recordID"; break;
                case "书号": strkey = "bookID"; break;
                case "用户名": strkey = "username"; break;
                default: strkey = "username"; break;    //有待考究
            }

            string strcmd = $"select recordID ,username ,bookID ,borrowtime ,returntime , isreturned ,isovertime  from record where {strkey} = '{strkeyword}';";
            if (cmbkeyRecord.Text == "借阅编号")
            {
                comm.CommandText = strcmd;
                dr = comm.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        txtRecID.Text = dr.GetInt32(0).ToString();
                        txtRecusername.Text = dr["username"].ToString();
                        txtRecbookID.Text = dr["bookID"].ToString();

                        txtRecBortime.Text = dr["borrowtime"].ToString();
                        txtRecRettime.Text = dr["returntime"].ToString();

                        if (dr.GetBoolean(5))
                        {
                            chkRecisreturned.Checked = true;
                        }
                        if (dr.GetBoolean(6))
                        {
                            chkRecIsovertime.Checked = true;
                        }
                    }
                }
                dr.Close();
            }
            else
            {
                SqlHelper.Fiil(strcmd, dgvRecord);
            }

        }

        private void uiSmoothLabel11_Click(object sender, EventArgs e)
        {

        }

        private void btnaddRec_Click(object sender, EventArgs e)
        {
            string username = txtRecusername.Text.ToString();
            string bookID = txtRecbookID.Text.ToString();
            string borrowtime = txtRecBortime.Text;          //DateTime.Now.ToString("yyyy-MM-dd");
            string returntime = txtRecRettime.Text;          //DateTime.Now.AddDays(30).ToString("yyyy-MM-dd");
            int isreturned = chkRecisreturned.Checked ? 1 : 0;
            int isovertime = chkRecIsovertime.Checked ? 1 : 0;

            string strcmd = $"insert into record(username,bookID,borrowtime,returntime,isreturned,isovertime)" +
                $"values('{username}','{bookID}','{borrowtime}','{returntime}','{isreturned}','{isovertime}');";
            if (SqlHelper.Execute(strcmd, dr))
            {
                MessageBox.Show("添加成功");
            }
            else
            {
                MessageBox.Show("添加失败，请检查是否每项均输入");
            }
        }

        private void btnDelRec_Click(object sender, EventArgs e)
        {
            string recordID = txtRecID.Text.ToString();
            string cmdstr = $"delete from record where recordID = '{recordID}';";
            if (SqlHelper.Execute(cmdstr, dr)) { MessageBox.Show("删除成功"); }
        }

        private void btnChangeRec_Click(object sender, EventArgs e)
        {
            Int32 recordID = txtRecID.Text.ToInt();
            string username = txtRecusername.Text.ToString();
            string bookID = txtRecbookID.Text.ToString();
            string borrowtime = txtRecBortime.Text;          //DateTime.Now.ToString("yyyy-MM-dd");
            string returntime = txtRecRettime.Text;          //DateTime.Now.AddDays(30).ToString("yyyy-MM-dd");
            int isreturned = chkRecisreturned.Checked ? 1 : 0;
            int isovertime = chkRecIsovertime.Checked ? 1 : 0;

            string strcmd = $"update record set username = '{username}',bookID = '{bookID}',borrowtime = '{borrowtime}',returntime='{returntime}',isreturned = '{isreturned}',isovertime = '{isovertime}' where recordID = {recordID};";
            if (SqlHelper.Execute(strcmd, dr)) { MessageBox.Show("修改成功"); }

        }

        public void initialize_UIChartBook()
        {
            option = new UIBarOption();
            option.Title = new UITitle();
            option.Title.Text = "图书信息";
            option.Title.SubText = "";

            option.Legend = new UILegend();
            // 图例水平布局
            option.Legend.Orient = UIOrient.Horizontal;
            // 图例放置在左上角
            option.Legend.Top = UITopAlignment.Top;
            option.Legend.Left = UILeftAlignment.Left;
            // 两个图例分别是Bar1和Bar2
            option.Legend.AddData("图书");
            //option.Legend.AddData("Bar2");

            // 设置系列
            UIBarSeries series = new UIBarSeries();
            // 第一系列Bar1
            series.Name = "Bar1";
            series.AddData(1.1);
            series.AddData(1.1);
            series.AddData(1.1);
            series.AddData(1.1);
            series.AddData(1.1);
            option.Series.Add(series);

            // 设置第二系列Bar2
            //series = new UIBarSeries();
            //series.Name = "Bar2";
            //series.AddData(1.1);
            //series.AddData(1.1);
            //series.AddData(1.1);
            //series.AddData(1.1);
            //series.AddData(1.1);
            //option.Series.Add(series);

            // 设置横坐标内容
            // 第一系列和第二系列的元素交织分布
            // 所以Mon是指第一和二系列的第一个元素的横坐标
            // Tue指第一和二系列的第二个元素的横坐标
            //option.XAxis.Data.Add("Mon");
            //option.XAxis.Data.Add("Tue");
            //option.XAxis.Data.Add("Wed");
            //option.XAxis.Data.Add("Thu");
            //option.XAxis.Data.Add("Fri");

            // 辅助ToolTip是否可见
            option.ToolTip.Visible = true;
            // Y轴的刻度
            option.YAxis.Scale = true;
            // XY轴的单位
            option.XAxis.Name = "排行指标";
            option.YAxis.Name = "数量";
            // 标记处上下限（数值超过了也没事）
            option.YAxisScaleLines.Add(new UIScaleLine() { Color = Color.Red, Name = "上限", Value = 100 });
            option.YAxisScaleLines.Add(new UIScaleLine() { Color = Color.Gold, Name = "下限", Value = 0 });
            // 更新坐标轴
            barcharBOOK.SetOption(option);
        }

        private void btnBookCategoryRank_Click(object sender, EventArgs e)
        {

            UIBarSeries serie = option.Series[0];
            serie.Clear();

            string strcmd = "SELECT category, COUNT(*) AS book_count FROM book GROUP BY category ORDER BY book_count DESC LIMIT 5;";

            option.XAxis.Name = "书本种类";

            List<string> categories = new List<string>();
            List<int> bookCounts = new List<int>();

            comm.CommandText = strcmd;
            dr = comm.ExecuteReader();

            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    categories.Add(dr.GetString(0)); // 获取图书种类  
                    bookCounts.Add(dr.GetInt32(1));  // 获取数量  
                }

            }
            dr.Close();

            option.XAxis.Data.Clear();
            for (int i = 0; i < bookCounts.Count; i++)
            {
                serie.AddData(bookCounts[i]);
            }

            for (int i = 0; i < categories.Count; i++)
            {
                option.XAxis.Data.Add(categories[i]);
            }


            option.Series[0] = serie;
            barcharBOOK.SetOption(option);


        }

        private void barcharBOOK_Click(object sender, EventArgs e)
        {

        }

        private void btnBorrowRank_Click(object sender, EventArgs e)
        {

            UIBarSeries serie = option.Series[0];
            serie.Clear();

            string strcmd = "SELECT b.bookname, COUNT(r.recordID) AS borrow_count FROM record r JOIN book b ON r.bookID = b.bookID  GROUP BY b.bookname  ORDER BY borrow_count DESC  LIMIT 5;  ";

            option.XAxis.Name = "书本名称";

            List<string> bookName = new List<string>();
            List<int> bookCounts = new List<int>();

            comm.CommandText = strcmd;
            dr = comm.ExecuteReader();

            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    bookName.Add(dr.GetString(0)); // 获取图书名字  
                    bookCounts.Add(dr.GetInt32(1));  // 获取数量  
                }

            }
            dr.Close();

            option.XAxis.Data.Clear();
            for (int i = 0; i < bookCounts.Count; i++)
            {
                serie.AddData(bookCounts[i]);
            }

            for (int i = 0; i < bookName.Count; i++)
            {
                option.XAxis.Data.Add(bookName[i]);
            }

            option.Series[0] = serie;
            barcharBOOK.SetOption(option);
        }
    }
}
