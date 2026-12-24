using MySql.Data.MySqlClient;
using Sunny.UI;

namespace Bookmanager
{
    public partial class FLogin : UIForm
    {
        public FLogin()
        {
            InitializeComponent();
        }
        MySqlConnection conn = new MySqlConnection();
        MySqlCommand comm = new MySqlCommand();
        MySqlDataReader dr;

        public string username;

        private void uiLabel3_Click(object sender, EventArgs e)
        {

        }

        private void uiLabel2_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string uname = txtUsername.Text.ToString();
            string passwd = txtPasswd.Text.ToString();
            string pwd = "";

            try
            {
                comm.CommandText = "select * from users where username = " + "'" + uname + "';";
                dr = comm.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        pwd = dr["passwd"].ToString();
                    }
                    if (pwd != passwd)
                    {
                        txtPasswd.Clear();
                        MessageBox.Show("√‹¬Î¥ÌŒÛ£¨«Î÷ÿ–¬ ‰»Î£°", "Ã· æ", MessageBoxButtons.OK);
                    }
                    else
                    {
                        //MessageBox.Show("µ«¬º≥…π¶£°");
                        if(uname == "admin")
                        {
                            this.Hide();
                            FRoot fRoot = new FRoot();
                            fRoot.Show();
                        }
                        else
                        {
                            username=txtUsername.Text;
                            this.Hide();
                            FUser fUser = new FUser(this);
                            fUser.Show();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Œ¥◊¢≤·’À∫≈");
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

        private void FLogin_Load(object sender, EventArgs e)
        {
            conn.ConnectionString = "Database=library;Data Source=localhost;User Id=root;Password=REPLACE_LOCALLY";
            conn.Open();
            comm.Connection = conn;
        }

        private void uiLinkLabel1_Click(object sender, EventArgs e)
        {
            this.Hide();
            FRegis fRegis = new FRegis();
            fRegis.Show();
        }

        private void avaPasswdVis_MouseEnter(object sender, EventArgs e)
        {
            char c = new char();
            txtPasswd.PasswordChar = c;
            avaPasswdVis.Symbol = 261552;
        }

        private void avaPasswdVis_MouseLeave(object sender, EventArgs e)
        {
            txtPasswd.PasswordChar = '*';
            avaPasswdVis.Symbol = 261550;
        }
    }
}
