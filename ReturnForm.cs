using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SarasaviLibrary.Forms
{
    // Process 2: Return Process.
    // When a copy comes back the reservations for its title are checked. If
    // somebody is waiting, a notification is made for the borrower with the
    // oldest reservation, that reservation is deleted, and the copy is put
    // to one side instead of going back on the shelf.
    public partial class ReturnForm : Form
    {
        string conStr = ConfigurationManager.ConnectionStrings["SarasaviDb"].ConnectionString;

        // The loan found by the Find Loan button.
        int loanId = 0;
        int copyId = 0;
        int titleId = 0;

        public ReturnForm()
        {
            InitializeComponent();
            FormBackground.Apply(this, FormBackground.Form);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string accession = txtAccession.Text.Trim();
            if (accession == "")
            {
                MessageBox.Show("Enter the accession number.", "Sarasavi Library");
                txtAccession.Focus();
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "select l.id, l.book_copy_id, l.loaned_on, l.due_on, " +
                "       u.user_number, u.full_name, t.id as title_id, t.title " +
                "from loans l " +
                "join library_users u on u.id = l.library_user_id " +
                "join book_copies c on c.id = l.book_copy_id " +
                "join book_titles t on t.id = c.book_title_id " +
                "where c.accession_number = @a and l.status = 'Active'", con);
            cmd.Parameters.AddWithValue("@a", accession);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read() == false)
            {
                dr.Close();
                con.Close();
                MessageBox.Show("There is no book on loan with that accession number.",
                    "Sarasavi Library");
                ClearLoan();
                return;
            }

            loanId = Convert.ToInt32(dr["id"]);
            copyId = Convert.ToInt32(dr["book_copy_id"]);
            titleId = Convert.ToInt32(dr["title_id"]);

            DateTime loanedOn = Convert.ToDateTime(dr["loaned_on"]);
            DateTime dueOn = Convert.ToDateTime(dr["due_on"]);

            txtBorrower.Text = dr["user_number"].ToString() + " - " + dr["full_name"].ToString();
            txtTitle.Text = dr["title"].ToString();
            txtLoanedOn.Text = loanedOn.ToString("dd MMM yyyy");
            txtDueBack.Text = dueOn.ToString("dd MMM yyyy");

            if (dueOn < DateTime.Now)
            {
                txtOverdue.Text = "Yes";
            }
            else
            {
                txtOverdue.Text = "No";
            }

            dr.Close();
            con.Close();

            btnAccept.Enabled = true;
            chkLost.Enabled = true;
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (loanId == 0)
            {
                MessageBox.Show("Find the loan first.", "Sarasavi Library");
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            // Close the loan. The row is kept so the history stays.
            SqlCommand close = new SqlCommand(
                "update loans set status = 'Returned', returned_on = @d where id = @i", con);
            close.Parameters.AddWithValue("@d", DateTime.Now);
            close.Parameters.AddWithValue("@i", loanId);
            close.ExecuteNonQuery();

            if (chkLost.Checked)
            {
                SqlCommand lost = new SqlCommand(
                    "update book_copies set status = 'Lost' where id = @c", con);
                lost.Parameters.AddWithValue("@c", copyId);
                lost.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("The return is accepted and the copy is marked as lost.",
                    "Sarasavi Library");
                txtAccession.Clear();
                ClearLoan();
                txtAccession.Focus();
                return;
            }

            // Is anybody waiting for this title? The oldest reservation wins.
            SqlCommand waiting = new SqlCommand(
                "select top 1 r.id, r.library_user_id, u.user_number, u.full_name " +
                "from reservations r " +
                "join library_users u on u.id = r.library_user_id " +
                "where r.book_title_id = @t " +
                "order by r.reserved_on, r.id", con);
            waiting.Parameters.AddWithValue("@t", titleId);

            SqlDataReader dr = waiting.ExecuteReader();

            if (dr.Read() == false)
            {
                // Nobody is waiting, so the copy goes back on the shelf.
                dr.Close();

                SqlCommand shelf = new SqlCommand(
                    "update book_copies set status = 'Available' where id = @c", con);
                shelf.Parameters.AddWithValue("@c", copyId);
                shelf.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("The return is accepted and the copy is back on the shelf.",
                    "Sarasavi Library");
                txtAccession.Clear();
                ClearLoan();
                txtAccession.Focus();
                return;
            }

            int reservationId = Convert.ToInt32(dr["id"]);
            int waitingUserId = Convert.ToInt32(dr["library_user_id"]);
            string waitingNumber = dr["user_number"].ToString();
            string waitingName = dr["full_name"].ToString();
            dr.Close();

            // Hold the copy for that borrower.
            SqlCommand hold = new SqlCommand(
                "update book_copies set status = 'Reserved' where id = @c", con);
            hold.Parameters.AddWithValue("@c", copyId);
            hold.ExecuteNonQuery();

            // Make the notification for the borrower.
            SqlCommand note = new SqlCommand(
                "insert into notifications " +
                "(library_user_id, book_title_id, book_copy_id, message, created_on, is_acknowledged) " +
                "values (@u, @t, @c, @m, @d, 0)", con);
            note.Parameters.AddWithValue("@u", waitingUserId);
            note.Parameters.AddWithValue("@t", titleId);
            note.Parameters.AddWithValue("@c", copyId);
            note.Parameters.AddWithValue("@m",
                "The book you reserved, " + txtTitle.Text + ", is ready to collect.");
            note.Parameters.AddWithValue("@d", DateTime.Now);
            note.ExecuteNonQuery();

            // The reservation has been satisfied, so it is deleted.
            SqlCommand remove = new SqlCommand("delete from reservations where id = @i", con);
            remove.Parameters.AddWithValue("@i", reservationId);
            remove.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("The return is accepted.\r\n\r\n" +
                "This title is reserved by " + waitingNumber + " - " + waitingName + ".\r\n" +
                "Put the copy to one side and inform the borrower.",
                "Sarasavi Library", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            txtAccession.Clear();
            ClearLoan();
            txtAccession.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAccession.Clear();
            ClearLoan();
            txtAccession.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearLoan()
        {
            loanId = 0;
            copyId = 0;
            titleId = 0;
            txtBorrower.Clear();
            txtTitle.Clear();
            txtLoanedOn.Clear();
            txtDueBack.Clear();
            txtOverdue.Clear();
            chkLost.Checked = false;
            chkLost.Enabled = false;
            btnAccept.Enabled = false;
        }
    }
}
