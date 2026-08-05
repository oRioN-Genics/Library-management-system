using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SarasaviLibrary.Forms
{
    // The login window. It checks the user name and the password against
    // the librarians table.
    public partial class LoginForm : Form
    {
        string conStr = ConfigurationManager.ConnectionStrings["SarasaviDb"].ConnectionString;

        // The main menu reads this to show who has signed in.
        public string LibrarianName = "";

        public LoginForm()
        {
            InitializeComponent();
            FormBackground.Apply(this, FormBackground.Login);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUserName.Text.Trim();
            string pass = txtPassword.Text;

            if (user == "" || pass == "")
            {
                MessageBox.Show("Please type the user name and the password.", "Sarasavi Library");
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "select full_name, is_active from librarians where username = @u and password = @p", con);
            cmd.Parameters.AddWithValue("@u", user);
            cmd.Parameters.AddWithValue("@p", pass);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read() == false)
            {
                dr.Close();
                con.Close();
                MessageBox.Show("Wrong user name or password.", "Sarasavi Library");
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            string name = dr["full_name"].ToString();
            bool active = Convert.ToBoolean(dr["is_active"]);

            dr.Close();
            con.Close();

            if (active == false)
            {
                MessageBox.Show("This account is not active.", "Sarasavi Library");
                return;
            }

            LibrarianName = name;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUserName.Clear();
            txtPassword.Clear();
            txtUserName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
