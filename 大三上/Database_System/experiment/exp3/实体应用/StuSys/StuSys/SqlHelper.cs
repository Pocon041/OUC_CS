using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;
using System.Data;

namespace Bookmanager
{
    public static class SqlHelper
    {
        //连接数据库
        public static MySqlConnection load()
        {
            string strcon = "Database=student_system;Data Source=localhost;User Id=root;Password=REPLACE_LOCALLY";
            MySqlConnection mysqlcon = new MySqlConnection(strcon);
            mysqlcon.Open();
            return mysqlcon;
        }
        public static Boolean pan_duan(String str)
        {
            MySqlConnection con = load();
            MySqlCommand com = new MySqlCommand(str, con);
            //判断executeScalar方法返回的参数是否大于0，大于0表示查找有数据
            if (Convert.ToInt32(com.ExecuteScalar()) > 0)
            {
                return true;
            }
            //用户名和密码验证错误，提示错误。
            else
            {
                MessageBox.Show("用户名或密码错误！");
                return false;
            }
        }

        //填表
        public static void Fiil(String strcmd, DataGridView dgv)
        {
            MySqlConnection myconn = SqlHelper.load();
            MySqlDataAdapter da = new MySqlDataAdapter(strcmd, myconn);
            DataSet ds = new DataSet();
            da.Fill(ds, "s");
            dgv.DataSource = ds.Tables["s"];
        }

        //执行sql指令
        public static bool Execute(String str, MySqlDataReader dr)
        {
            MySqlConnection myconn = SqlHelper.load();
            MySqlCommand comm = new MySqlCommand(str, myconn);
            try
            {
                dr = comm.ExecuteReader();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            finally
            {
                //MessageBox.Show("Success!");
                dr.Close();
            }
            return true;
        }


    }
}
