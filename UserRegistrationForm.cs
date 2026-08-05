using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SarasaviLibrary.Forms
{
    // Process 6: User Registration.
    // A Registered Member may borrow and refer books.
    // A Registered Visitor may only refer books.
    public partial class UserRegistrationForm : Form
    {
        string conStr = ConfigurationManager.ConnectionStrings["SarasaviDb"].ConnectionString;

        // The user found by the Search button. It stays 0 when nobody is loaded.
        int loadedUserId = 0;
        bool loadedIsActive = false;

        public UserRegistrationForm()
        {
            InitializeComponent();
            FormBackground.Apply(this, FormBackground.Form);
        }

        private void UserRegistrationForm_Load(object sender, EventArgs e)
        {
            cboSex.Items.Add("Male");
            cboSex.Items.Add("Female");
            cboSex.Items.Add("Other");
            ResetForm();
        }

        // 'Member' or 'Visitor', taken from the two radio buttons.
        private string SelectedType()
        {
            if (rdoVisitor.Checked)
            {
                return "Visitor";
            }
            return "Member";
        }

        // Makes the next free number, M0001, M0002 ... or V0001, V0002 ...
        private string NextUserNumber(string userType)
        {
            string letter = "M";
            if (userType == "Visitor")
            {
                letter = "V";
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            // Take the highest number already given out, not the number of
            // rows, so a gap can never hand out a number twice.
            SqlCommand cmd = new SqlCommand(
                "select isnull(max(cast(substring(user_number, 2, 4) as int)), 0) " +
                "from library_users where user_type = @t", con);
            cmd.Parameters.AddWithValue("@t", userType);
            int last = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();

            return letter + (last + 1).ToString("0000");
        }

        // Puts the next number and the privileges line on the screen.
        private void ShowUserType()
        {
            string type = SelectedType();
            txtUserNumber.Text = NextUserNumber(type);

            if (type == "Member")
            {
                lblPrivileges.Text = "May borrow books and refer books.";
            }
            else
            {
                lblPrivileges.Text = "May refer books only. Borrowing is not allowed.";
            }

            loadedUserId = 0;
            loadedIsActive = false;
        }

        private void ResetForm()
        {
            txtName.Clear();
            txtNic.Clear();
            txtAddress.Clear();
            cboSex.SelectedIndex = 0;
            rdoMember.Checked = true;
            ShowUserType();
            txtName.Focus();
        }

        private void rdoMember_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoMember.Checked)
            {
                ShowUserType();
            }
        }

        private void rdoVisitor_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoVisitor.Checked)
            {
                ShowUserType();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string number = txtUserNumber.Text.Trim();
            if (number == "")
            {
                MessageBox.Show("Enter a user number to search for.", "Sarasavi Library");
                txtUserNumber.Focus();
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "select id, user_type, user_number, full_name, sex, nic, address, is_active " +
                "from library_users where user_number = @n", con);
            cmd.Parameters.AddWithValue("@n", number);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read() == false)
            {
                dr.Close();
                con.Close();
                MessageBox.Show("No registered user with that number.", "Sarasavi Library");
                return;
            }

            loadedUserId = Convert.ToInt32(dr["id"]);
            loadedIsActive = Convert.ToBoolean(dr["is_active"]);
            string type = dr["user_type"].ToString();

            txtUserNumber.Text = dr["user_number"].ToString();
            txtName.Text = dr["full_name"].ToString();
            cboSex.SelectedItem = dr["sex"].ToString();
            txtNic.Text = dr["nic"].ToString();
            txtAddress.Text = dr["address"].ToString();

            dr.Close();
            con.Close();

            // The radio buttons are set last. Their CheckedChanged handlers put
            // a new number on the screen, so the loaded user is saved again here.
            int keepId = loadedUserId;
            bool keepActive = loadedIsActive;
            string keepNumber = txtUserNumber.Text;

            rdoMember.Checked = (type == "Member");
            rdoVisitor.Checked = (type == "Visitor");

            txtUserNumber.Text = keepNumber;
            loadedUserId = keepId;
            loadedIsActive = keepActive;

            if (type == "Member")
            {
                lblPrivileges.Text = "May borrow books and refer books.";
            }
            else
            {
                lblPrivileges.Text = "May refer books only. Borrowing is not allowed.";
            }

            string state = "inactive.";
            if (loadedIsActive)
            {
                state = "active.";
            }
            MessageBox.Show(txtUserNumber.Text + " - " + txtName.Text + " (" + type +
                ") is loaded. The account is currently " + state, "Sarasavi Library");
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string number = txtUserNumber.Text.Trim();
            string name = txtName.Text.Trim();
            string nic = txtNic.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (number == "" || name == "" || nic == "" || address == "")
            {
                MessageBox.Show("Please fill in all the boxes.", "Sarasavi Library");
                return;
            }

            if (cboSex.SelectedItem == null)
            {
                MessageBox.Show("Select a sex.", "Sarasavi Library");
                cboSex.Focus();
                return;
            }

            // The database columns have a fixed size, so long text is stopped
            // here instead of letting the insert fail.
            if (number.Length > 20 || nic.Length > 20)
            {
                MessageBox.Show("The user number and the NIC number may be 20 characters long " +
                    "at the most.", "Sarasavi Library");
                return;
            }

            if (name.Length > 100 || address.Length > 200)
            {
                MessageBox.Show("The name may be 100 characters long and the address 200 " +
                    "characters long at the most.", "Sarasavi Library");
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            // The user number must not already be used.
            SqlCommand check = new SqlCommand(
                "select count(*) from library_users where user_number = @n", con);
            check.Parameters.AddWithValue("@n", number);
            int same = Convert.ToInt32(check.ExecuteScalar());

            if (same > 0)
            {
                con.Close();
                MessageBox.Show("That user number is already used.", "Sarasavi Library");
                return;
            }

            SqlCommand cmd = new SqlCommand(
                "insert into library_users " +
                "(user_type, user_number, full_name, sex, nic, address, is_active, registered_on) " +
                "values (@t, @n, @f, @s, @c, @a, 1, @d)", con);
            cmd.Parameters.AddWithValue("@t", SelectedType());
            cmd.Parameters.AddWithValue("@n", number);
            cmd.Parameters.AddWithValue("@f", name);
            cmd.Parameters.AddWithValue("@s", cboSex.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@c", nic);
            cmd.Parameters.AddWithValue("@a", address);
            cmd.Parameters.AddWithValue("@d", DateTime.Now);
            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show(number + " - " + name + " has been registered.", "Sarasavi Library");
            ResetForm();
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            if (loadedUserId == 0)
            {
                MessageBox.Show("Search for a user first.", "Sarasavi Library");
                return;
            }

            bool makeActive = !loadedIsActive;

            string question = "Deactivate " + txtUserNumber.Text.Trim() + "?";
            if (makeActive)
            {
                question = "Activate " + txtUserNumber.Text.Trim() + "?";
            }

            DialogResult answer = MessageBox.Show(question, "Sarasavi Library",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "update library_users set is_active = @a where id = @i", con);
            cmd.Parameters.AddWithValue("@a", makeActive);
            cmd.Parameters.AddWithValue("@i", loadedUserId);
            cmd.ExecuteNonQuery();

            con.Close();

            loadedIsActive = makeActive;

            if (makeActive)
            {
                MessageBox.Show("The account is now active.", "Sarasavi Library");
            }
            else
            {
                MessageBox.Show("The account is now inactive.", "Sarasavi Library");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
