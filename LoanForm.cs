using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SarasaviLibrary.Forms
{
    // Process 1: Loan Process.
    // A borrower may hold 5 books at the most and a copy is lent for 2 weeks.
    // A Registered Visitor may never borrow, and a Reference copy is never
    // borrowable.
    public partial class LoanForm : Form
    {
        string conStr = ConfigurationManager.ConnectionStrings["SarasaviDb"].ConnectionString;

        // The borrower found by the Check button. It stays 0 when nobody is
        // on the screen.
        int borrowerId = 0;

        public LoanForm()
        {
            InitializeComponent();
            FormBackground.Apply(this, FormBackground.Form);
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string number = txtUserNumber.Text.Trim();
            if (number == "")
            {
                MessageBox.Show("Enter the user number.", "Sarasavi Library");
                txtUserNumber.Focus();
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand find = new SqlCommand(
                "select id, user_type, full_name, is_active from library_users where user_number = @n", con);
            find.Parameters.AddWithValue("@n", number);
            SqlDataReader dr = find.ExecuteReader();

            if (dr.Read() == false)
            {
                dr.Close();
                con.Close();
                MessageBox.Show("No registered user with that number.", "Sarasavi Library");
                ClearBorrower();
                return;
            }

            int id = Convert.ToInt32(dr["id"]);
            string type = dr["user_type"].ToString();
            string name = dr["full_name"].ToString();
            bool active = Convert.ToBoolean(dr["is_active"]);
            dr.Close();

            // How many books are held now, and how many of them are late.
            SqlCommand held = new SqlCommand(
                "select count(*) from loans where library_user_id = @u and status = 'Active'", con);
            held.Parameters.AddWithValue("@u", id);
            int holding = Convert.ToInt32(held.ExecuteScalar());

            SqlCommand late = new SqlCommand(
                "select count(*) from loans where library_user_id = @u and status = 'Active' " +
                "and due_on < getdate()", con);
            late.Parameters.AddWithValue("@u", id);
            int overdue = Convert.ToInt32(late.ExecuteScalar());

            con.Close();

            borrowerId = id;
            lblNameValue.Text = number + "  -  " + name;

            if (type == "Member")
            {
                lblPrivilegesValue.Text = "May borrow books and refer books.";
            }
            else
            {
                lblPrivilegesValue.Text = "May refer books only. Borrowing is not allowed.";
            }

            string books = holding + " of 5 allowed";
            if (overdue > 0)
            {
                books = books + ",  " + overdue + " overdue";
            }
            lblBooksHeldValue.Text = books;

            // Work out whether this borrower is allowed to take a book today.
            string problem = "";
            if (active == false)
            {
                problem = "This account is not active.";
            }
            else if (type == "Visitor")
            {
                problem = "A Registered Visitor may only refer books.";
            }
            else if (overdue > 0)
            {
                problem = "There are " + overdue + " overdue book(s) to return first.";
            }
            else if (holding >= 5)
            {
                problem = "5 books are already held, which is the maximum.";
            }

            if (problem == "")
            {
                lblStatusValue.ForeColor = Color.DarkGreen;
                lblStatusValue.Text = "May borrow.";
                btnConfirm.Enabled = true;
            }
            else
            {
                lblStatusValue.ForeColor = Color.Firebrick;
                lblStatusValue.Text = problem;
                btnConfirm.Enabled = false;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (borrowerId == 0)
            {
                MessageBox.Show("Check the borrower first.", "Sarasavi Library");
                return;
            }

            // The librarian may type several accession numbers with commas
            // between them.
            List<string> numbers = new List<string>();
            string[] parts = txtAccessions.Text.Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                string one = parts[i].Trim();
                // The same number typed twice would issue the same copy twice,
                // so it is only added once.
                if (one != "" && numbers.Contains(one) == false)
                {
                    numbers.Add(one);
                }
            }

            if (numbers.Count == 0)
            {
                MessageBox.Show("Enter at least one accession number.", "Sarasavi Library");
                txtAccessions.Focus();
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            // Everything is checked again here, because the screen may have
            // been checked a long time ago.
            SqlCommand again = new SqlCommand(
                "select user_type, is_active from library_users where id = @u", con);
            again.Parameters.AddWithValue("@u", borrowerId);
            SqlDataReader ur = again.ExecuteReader();
            ur.Read();
            string userType = ur["user_type"].ToString();
            bool userActive = Convert.ToBoolean(ur["is_active"]);
            ur.Close();

            if (userActive == false || userType == "Visitor")
            {
                con.Close();
                MessageBox.Show("This borrower is not allowed to take books. Check the borrower " +
                    "again.", "Sarasavi Library");
                ClearBorrower();
                return;
            }

            SqlCommand stillLate = new SqlCommand(
                "select count(*) from loans where library_user_id = @u and status = 'Active' " +
                "and due_on < getdate()", con);
            stillLate.Parameters.AddWithValue("@u", borrowerId);
            int stillOverdue = Convert.ToInt32(stillLate.ExecuteScalar());

            if (stillOverdue > 0)
            {
                con.Close();
                MessageBox.Show("There are " + stillOverdue + " overdue book(s) to return first.",
                    "Sarasavi Library");
                return;
            }

            SqlCommand held = new SqlCommand(
                "select count(*) from loans where library_user_id = @u and status = 'Active'", con);
            held.Parameters.AddWithValue("@u", borrowerId);
            int holding = Convert.ToInt32(held.ExecuteScalar());

            if (holding + numbers.Count > 5)
            {
                con.Close();
                MessageBox.Show("This borrower already holds " + holding +
                    " book(s). Only 5 books may be held at a time.", "Sarasavi Library");
                return;
            }

            // Check every copy before anything is issued, so a bad number in
            // the middle does not leave half a loan behind.
            List<int> copyIds = new List<int>();
            for (int i = 0; i < numbers.Count; i++)
            {
                SqlCommand find = new SqlCommand(
                    "select id, lending_type, status from book_copies where accession_number = @a", con);
                find.Parameters.AddWithValue("@a", numbers[i]);
                SqlDataReader dr = find.ExecuteReader();

                if (dr.Read() == false)
                {
                    dr.Close();
                    con.Close();
                    MessageBox.Show("There is no copy with accession number " + numbers[i] + ".",
                        "Sarasavi Library");
                    return;
                }

                int copyId = Convert.ToInt32(dr["id"]);
                string lendingType = dr["lending_type"].ToString();
                string status = dr["status"].ToString();
                dr.Close();

                if (lendingType == "Reference")
                {
                    con.Close();
                    MessageBox.Show(numbers[i] + " is a reference copy and cannot be borrowed.",
                        "Sarasavi Library");
                    return;
                }

                if (status != "Available")
                {
                    con.Close();
                    MessageBox.Show(numbers[i] + " is not available. It is " + status + ".",
                        "Sarasavi Library");
                    return;
                }

                copyIds.Add(copyId);
            }

            DateTime today = DateTime.Now;
            DateTime dueDate = today.AddDays(14);

            for (int i = 0; i < copyIds.Count; i++)
            {
                SqlCommand loan = new SqlCommand(
                    "insert into loans (library_user_id, book_copy_id, loaned_on, due_on, status) " +
                    "values (@u, @c, @l, @d, 'Active')", con);
                loan.Parameters.AddWithValue("@u", borrowerId);
                loan.Parameters.AddWithValue("@c", copyIds[i]);
                loan.Parameters.AddWithValue("@l", today);
                loan.Parameters.AddWithValue("@d", dueDate);
                loan.ExecuteNonQuery();

                SqlCommand copy = new SqlCommand(
                    "update book_copies set status = 'OnLoan' where id = @c", con);
                copy.Parameters.AddWithValue("@c", copyIds[i]);
                copy.ExecuteNonQuery();
            }

            con.Close();

            MessageBox.Show("Loan confirmed. " + copyIds.Count + " book(s) issued.\r\n" +
                "Expected return date: " + dueDate.ToString("dd MMM yyyy") + ".",
                "Sarasavi Library");

            txtAccessions.Clear();

            // Read the borrower again so the new count shows straight away.
            btnCheck_Click(sender, e);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Cancel this loan request?", "Sarasavi Library",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            txtUserNumber.Clear();
            txtAccessions.Clear();
            ClearBorrower();
            txtUserNumber.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearBorrower()
        {
            borrowerId = 0;
            lblNameValue.Text = "";
            lblPrivilegesValue.Text = "";
            lblBooksHeldValue.Text = "";
            lblStatusValue.Text = "";
            lblStatusValue.ForeColor = SystemColors.ControlText;
            btnConfirm.Enabled = false;
        }
    }
}
