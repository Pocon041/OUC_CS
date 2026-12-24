using Bookmanager;
using MySql.Data.MySqlClient;
using Sunny.UI;
using System.Data;

namespace StuSys
{
    public partial class MainForm : UIForm2
    {
        public MainForm()
        {
            InitializeComponent();
        }

        MySqlConnection conn = new MySqlConnection();
        MySqlCommand comm = new MySqlCommand();
        MySqlDataReader dr;

        private void MainForm_Load(object sender, EventArgs e)
        {
            string str = "select Sno 学号, Sname 姓名, Ssex 性别, Sage 年龄, Sdept 系名 from Student";
            SqlHelper.Fiil(str, dgv_stu);
            select_all_course(sender, e);
            try
            {
                conn.ConnectionString = "Database=student_system;Data Source=localhost;User Id=root;Password=REPLACE_LOCALLY";
                conn.Open();
                comm.Connection = conn;
                //MessageBox.Show("数据库连接成功！");
            }
            catch (Exception ex)
            {
                MessageBox.Show("数据库连接失败！" + ex.Message);
            }
        }

        private void select_stu_info(object sender, EventArgs e)
        {
            if (chb_like.Checked == true)
            {
                string stu_name = txt_sname.Text.Trim().ToString();
                string comm_str = $"select Sno 学号, Sname 姓名, Ssex 性别, Sage 年龄, Sdept 系名 from Student where Sname like '%{stu_name}%'";
                SqlHelper.Fiil(comm_str, dgv_stu);
                return;
            }
            string sno = txt_stu_sno.Text.ToString();
            string sname = txt_sname.Text.Trim().ToString();
            string str = $"select Sno 学号, Sname 姓名, Ssex 性别, Sage 年龄, Sdept 系名 from Student where sno='{sno}'";
            comm.CommandText = str;
            dr = comm.ExecuteReader();
            if (dr.Read())
            {
                txt_sage.Text = dr["年龄"].ToString();
                txt_sdept.Text = dr["系名"].ToString();
                txt_sname.Text = dr["姓名"].ToString();
                string ssex = dr["性别"].ToString();
                if (ssex == "F")
                {
                    rdb_ssex_female.Checked = true;
                }
                else
                {
                    rdb_ssex_male.Checked = true;
                }
                dr.Close();
                SqlHelper.Fiil(str, dgv_stu);
            }

            else
            {
                dr.Close();
                MessageBox.Show("查无此人！");
            }
        }

        private void select_stu_grade(object sender, EventArgs e)
        {
            string stu_no = txt_stu_sno.Text.ToString();
            string str_comm = "select Student.Sno 学生学号, Sname 学生姓名, Course.Cno 课程编号, Cname 课程名字, Grade 分数 from Student, Course, SC where Student.Sno='S001' and SC.Sno=Student.Sno and SC.Cno=Course.Cno;";
            SqlHelper.Fiil(str_comm, dgv_stu);
        }

        private void btn_select_Click(object sender, EventArgs e)
        {
            if (rbt_stuinfo.Checked == true)
            {
                select_stu_info(sender, e);
            }
            else if (rbt_stu_grade.Checked == true)
            {
                select_stu_grade(sender, e);
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (txt_stu_sno.Text == "")
            {
                MessageBox.Show("请输入要修改的学生学号！");
                return;
            }
            string stu_number = txt_stu_sno.Text.ToString();
            string stu_name = txt_sname.Text.Trim().ToString();
            string stu_age = txt_sage.Text.Trim().ToString();
            string stu_dept = txt_sdept.Text.Trim().ToString();
            string stu_sex = rdb_ssex_female.Checked ? "F" : "M";

            string str_comm = $"update student set Sname = '{stu_name}', Ssex = '{stu_sex}', Sage = '{stu_age}', Sdept = '{stu_dept}' where Sno = '{stu_number}'";
            if (SqlHelper.Execute(str_comm, dr))
            {
                MessageBox.Show($"学生信息修改成功！\n {str_comm}");
            }

        }

        private void uiSplitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void uiSmoothLabel2_Click(object sender, EventArgs e)
        {

        }

        private void select_all_course(object sender, EventArgs e)
        {
            string str_comm = $"select Cno 课程编号,Cname 课程名称,Cpno 先修课编号, Ccredit 课程学分 from course";
            SqlHelper.Fiil(str_comm, dgv_course);
        }

        private void btn_coour_select_all_Click(object sender, EventArgs e)
        {

        }

        private void select_course(object sender, EventArgs e)
        {
            const string BASE_SELECT_SQL = @"
                                                SELECT
                                                    C.Cno 课程编号,
                                                    C.Cname 课程名称,
                                                    C.Cpno 先修课编号,
                                                    C.Ccredit 课程学分,
                                                    COUNT(SC.Sno) AS 选课人数,
                                                    IFNULL(AVG(SC.Grade), 0) AS 课程平均分
                                                FROM
                                                    Course C
                                                LEFT JOIN
                                                    SC ON C.Cno = SC.Cno
                                                {0} -- 占位符，用于插入 WHERE 条件
                                                GROUP BY
                                                    C.Cno, C.Cname, C.Cpno, C.Ccredit
                                                ORDER BY
                                                    C.Cno;
                                            ";

            string cour_no = txt_cno.Text.Trim();
            string cour_name = txt_cname.Text.Trim();
            string cour_cpno = txt_cpno.Text.Trim();
            string cour_credit = cbb_credit.Text.Trim();

            string where_clause = "";
            string strcmd = "";

            if (cour_no != "")
            {
                where_clause = $" WHERE C.Cno = '{cour_no}'";
                strcmd = string.Format(BASE_SELECT_SQL, where_clause);


                comm.CommandText = strcmd;
                dr = comm.ExecuteReader();

                if (dr.Read())
                {
                    txt_cname.Text = dr["课程名称"].ToString();
                    txt_cpno.Text = dr["先修课编号"].ToString();
                    cbb_credit.Text = dr["课程学分"].ToString();
                    dr.Close();

                    SqlHelper.Fiil(strcmd, dgv_course);
                }
                else
                {
                    MessageBox.Show("没有该学生");
                    dr.Close();
                }
                return;
            }

            else 
            {
                if (cour_name != "")
                {
                    where_clause = $" WHERE C.Cname = '{cour_name}'";
                    strcmd = string.Format(BASE_SELECT_SQL, where_clause);
                    SqlHelper.Fiil(strcmd, dgv_course);
                    return;
                }

                else if (cour_credit != "")
                {
                    where_clause = $" WHERE C.Ccredit = '{cour_credit}'";
                    strcmd = string.Format(BASE_SELECT_SQL, where_clause);
                    SqlHelper.Fiil(strcmd, dgv_course);
                    return;
                }

                else if (cour_cpno != "")
                {
                    where_clause = $" WHERE C.Cpno = '{cour_cpno}'";
                    strcmd = string.Format(BASE_SELECT_SQL, where_clause);
                    SqlHelper.Fiil(strcmd, dgv_course);
                    return;
                }

                else
                {
                    select_all_course(sender, e);
                }
            }
        }

        private void btn_cour_select_Click(object sender, EventArgs e)
        {

            select_course(sender, e);
            UpdateTop5GradesChart(txt_cno.Text.Trim());
        }

        private void update_course(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_cno.Text.Trim()))
            {
                MessageBox.Show("请输入要修改的课程编号！");
                return;
            }

            string cour_no = txt_cno.Text.Trim();
            string cour_name = txt_cname.Text.Trim(); 
            string cour_credit = cbb_credit.Text.Trim();


            string cour_cpno_sql;
            if (string.IsNullOrEmpty(txt_cpno.Text.Trim()))
            {
                cour_cpno_sql = "NULL"; 
            }
            else
            {
                cour_cpno_sql = $"'{txt_cpno.Text.Trim()}'"; 
            }

            string str_comm = $"UPDATE Course SET Cname = '{cour_name}', Cpno = {cour_cpno_sql}, Ccredit = '{cour_credit}' WHERE Cno = '{cour_no}'";

            if (SqlHelper.Execute(str_comm, dr))
            {
                MessageBox.Show($"课程信息修改成功！\n {str_comm}");
            }
        }

        private void btn_cour_update_Click(object sender, EventArgs e)
        {
            update_course(sender, e);
        }

        private void UpdateTop5GradesChart(string courseNo)
        {
            var option = uiBarChart1.Option;

            option.Series.Clear();
            option.XAxis.Data.Clear();

            string strcmd = $@"
                        SELECT
                            S.Sname AS StudentName,
                            SC.Grade AS Grade
                        FROM
                            SC
                        JOIN
                            Student S ON SC.Sno = S.Sno
                        WHERE
                            SC.Cno = '{courseNo}'
                        ORDER BY
                            SC.Grade DESC
                        LIMIT 5; 
            ";

            option.Title.Text = $"课程 {courseNo} 成绩前五名";
            option.XAxis.Name = "学生姓名";

            List<string> studentName = new List<string>();
            List<double> grades = new List<double>();

            comm.CommandText = strcmd;
            dr = comm.ExecuteReader();

            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    studentName.Add(dr.GetString(0));
                    grades.Add(dr.GetDouble(1));
                }
            }
            dr.Close();


            UIBarSeries newSerie = new UIBarSeries();
            newSerie.Name = "成绩"; 

            for (int i = 0; i < grades.Count; i++)
            {
                newSerie.AddData(grades[i]); 
            }

            for (int i = 0; i < studentName.Count; i++)
            {
                option.XAxis.Data.Add(studentName[i]); 
            }

  
            option.Series.Add(newSerie);

            uiBarChart1.SetOption(option);
        }


    }
}
