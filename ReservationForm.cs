using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SarasaviLibrary.Forms
{
    // Process 3: Reservation Process.
    // A reservation is made against a book number, not against one copy.
    // When the member comes in for the copy that was put aside for them, the
    // Release Copy button acknowledges the notification and the copy goes
    // back on the shelf.
    public partial class ReservationForm : Form
    {
        string conStr = ConfigurationManager.ConnectionStrings["SarasaviDb"].ConnectionString;

        public ReservationForm()
        {
            InitializeComponent();
            FormBackground.Apply(this, FormBackground.Form);
        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            string userNumber = txtResUser.Text.Trim();
            string bookNumber = txtResBook.Text.Trim();

            if (userNumber == "" || bookNumber == "")
            {
                MessageBox.Show("Enter the user number and the book number.", "Sarasavi Library");
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand findUser = new SqlCommand(
                "select id, user_type, is_active from library_users where user_number = @n", con);
            findUser.Parameters.AddWithValue("@n", userNumber);
            SqlDataReader dr = findUser.ExecuteReader();

            if (dr.Read() == false)
            {
                dr.Close();
                con.Close();
                MessageBox.Show("No registered user with that number.", "Sarasavi Library");
                return;
            }

            int userId = Convert.ToInt32(dr["id"]);
            string userType = dr["user_type"].ToString();
            bool active = Convert.ToBoolean(dr["is_active"]);
            dr.Close();

            if (active == false)
            {
                con.Close();
                MessageBox.Show("This account is not active.", "Sarasavi Library");
                return;
            }

            if (userType == "Visitor")
            {
                con.Close();
                MessageBox.Show("A Registered Visitor may only refer books, so a reservation " +
                    "cannot be made.", "Sarasavi Library");
                return;
            }

            SqlCommand findBook = new SqlCommand(
                "select id, title from book_titles where book_number = @b", con);
            findBook.Parameters.AddWithValue("@b", bookNumber);
            SqlDataReader br = findBook.ExecuteReader();

            if (br.Read() == false)
            {
                br.Close();
                con.Close();
                MessageBox.Show("Book number not found.", "Sarasavi Library");
                return;
            }

            int bookTitleId = Convert.ToInt32(br["id"]);
            string title = br["title"].ToString();
            br.Close();

            // The same member may not reserve the same title twice.
            SqlCommand already = new SqlCommand(
                "select count(*) from reservations where library_user_id = @u and book_title_id = @t", con);
            already.Parameters.AddWithValue("@u", userId);
            already.Parameters.AddWithValue("@t", bookTitleId);
            int same = Convert.ToInt32(already.ExecuteScalar());

            if (same > 0)
            {
                con.Close();
                MessageBox.Show("This user has already reserved that book.", "Sarasavi Library");
                return;
            }

            SqlCommand cmd = new SqlCommand(
                "insert into reservations (library_user_id, book_title_id, reserved_on) " +
                "values (@u, @t, @d)", con);
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@t", bookTitleId);
            cmd.Parameters.AddWithValue("@d", DateTime.Now);
            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show(bookNumber + " - " + title + " has been reserved for " +
                userNumber + ".", "Sarasavi Library");

            txtResUser.Clear();
            txtResBook.Clear();
            txtResUser.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            string userNumber = txtCanUser.Text.Trim();
            string bookNumber = txtCanBook.Text.Trim();

            if (userNumber == "" || bookNumber == "")
            {
                MessageBox.Show("Enter the user number and the book number.", "Sarasavi Library");
                return;
            }

            // Cancelling loses the member's place in the queue, so the two
            // numbers are read back before anything is deleted.
            DialogResult answer = MessageBox.Show(
                "Cancel the reservation for " + userNumber + " on " + bookNumber + "?",
                "Sarasavi Library", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "delete from reservations " +
                "where library_user_id = (select id from library_users where user_number = @n) " +
                "and book_title_id = (select id from book_titles where book_number = @b)", con);
            cmd.Parameters.AddWithValue("@n", userNumber);
            cmd.Parameters.AddWithValue("@b", bookNumber);
            int removed = cmd.ExecuteNonQuery();

            con.Close();

            if (removed == 0)
            {
                MessageBox.Show("There is no such reservation.", "Sarasavi Library");
                return;
            }

            MessageBox.Show("The reservation has been cancelled.", "Sarasavi Library");

            txtCanUser.Clear();
            txtCanBook.Clear();
            txtCanUser.Focus();
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            string accession = txtRelAccession.Text.Trim();
            if (accession == "")
            {
                MessageBox.Show("Enter the accession number of the copy.", "Sarasavi Library");
                txtRelAccession.Focus();
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand find = new SqlCommand(
                "select id, status from book_copies where accession_number = @a", con);
            find.Parameters.AddWithValue("@a", accession);
            SqlDataReader dr = find.ExecuteReader();

            if (dr.Read() == false)
            {
                dr.Close();
                con.Close();
                MessageBox.Show("There is no copy with that accession number.", "Sarasavi Library");
                return;
            }

            int copyId = Convert.ToInt32(dr["id"]);
            string status = dr["status"].ToString();
            dr.Close();

            if (status != "Reserved")
            {
                con.Close();
                MessageBox.Show("That copy is not being held for anybody. It is " + status + ".",
                    "Sarasavi Library");
                return;
            }

            // The member has taken the book, so the notification is finished
            // with and the copy goes back on the shelf.
            SqlCommand note = new SqlCommand(
                "update notifications set is_acknowledged = 1 " +
                "where book_copy_id = @c and is_acknowledged = 0", con);
            note.Parameters.AddWithValue("@c", copyId);
            note.ExecuteNonQuery();

            SqlCommand shelf = new SqlCommand(
                "update book_copies set status = 'Available' where id = @c", con);
            shelf.Parameters.AddWithValue("@c", copyId);
            shelf.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Copy " + accession + " is back on the shelf.", "Sarasavi Library");

            txtRelAccession.Clear();
            txtRelAccession.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
