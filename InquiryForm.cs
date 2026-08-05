using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SarasaviLibrary.Forms
{
    // Process 4: Inquiry Process.
    // The search works with an accession number, a book number, or a part of
    // the title or the author. The status line says whether all, some or no
    // copies can be taken.
    public partial class InquiryForm : Form
    {
        string conStr = ConfigurationManager.ConnectionStrings["SarasaviDb"].ConnectionString;

        public InquiryForm()
        {
            InitializeComponent();
            FormBackground.Apply(this, FormBackground.Form);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            if (search == "")
            {
                MessageBox.Show("Enter something to search for.", "Sarasavi Library");
                txtSearch.Focus();
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            // The first matching title is shown. An accession number is
            // matched by looking at the copies of the title as well.
            SqlCommand find = new SqlCommand(
                "select top 1 id, book_number, title, author, publisher " +
                "from book_titles " +
                "where book_number = @s " +
                "   or title like @like " +
                "   or author like @like " +
                "   or id in (select book_title_id from book_copies where accession_number = @s) " +
                "order by book_number", con);
            find.Parameters.AddWithValue("@s", search);
            find.Parameters.AddWithValue("@like", "%" + search + "%");

            SqlDataReader dr = find.ExecuteReader();

            if (dr.Read() == false)
            {
                dr.Close();
                con.Close();
                ClearResults();
                MessageBox.Show("Nothing in the catalogue matches that search.", "Sarasavi Library");
                return;
            }

            int titleId = Convert.ToInt32(dr["id"]);
            txtBookNumber.Text = dr["book_number"].ToString();
            txtTitle.Text = dr["title"].ToString();
            txtAuthor.Text = dr["author"].ToString();
            txtPublisher.Text = dr["publisher"].ToString();
            dr.Close();

            // Count the copies of this title.
            SqlCommand total = new SqlCommand(
                "select count(*) from book_copies where book_title_id = @t", con);
            total.Parameters.AddWithValue("@t", titleId);
            int totalCopies = Convert.ToInt32(total.ExecuteScalar());

            SqlCommand borrow = new SqlCommand(
                "select count(*) from book_copies where book_title_id = @t " +
                "and lending_type = 'Borrowable'", con);
            borrow.Parameters.AddWithValue("@t", titleId);
            int borrowable = Convert.ToInt32(borrow.ExecuteScalar());

            SqlCommand refer = new SqlCommand(
                "select count(*) from book_copies where book_title_id = @t " +
                "and lending_type = 'Reference'", con);
            refer.Parameters.AddWithValue("@t", titleId);
            int reference = Convert.ToInt32(refer.ExecuteScalar());

            SqlCommand free = new SqlCommand(
                "select count(*) from book_copies where book_title_id = @t " +
                "and status = 'Available'", con);
            free.Parameters.AddWithValue("@t", titleId);
            int available = Convert.ToInt32(free.ExecuteScalar());

            SqlCommand booked = new SqlCommand(
                "select count(*) from reservations where book_title_id = @t", con);
            booked.Parameters.AddWithValue("@t", titleId);
            int reservations = Convert.ToInt32(booked.ExecuteScalar());

            con.Close();

            txtTotalCopies.Text = totalCopies.ToString();
            txtBorrowable.Text = borrowable.ToString();
            txtReference.Text = reference.ToString();
            txtAvailable.Text = available.ToString();
            txtReservations.Text = reservations.ToString();

            // Put the availability into one sentence.
            string status;
            if (borrowable == 0)
            {
                status = "Reference only. This title cannot be borrowed.";
            }
            else if (available == 0)
            {
                status = "No copies are on the shelf at the moment.";
            }
            else if (available == totalCopies)
            {
                status = "All " + totalCopies + " copy(s) are on the shelf.";
            }
            else
            {
                status = available + " of " + totalCopies + " copy(s) are on the shelf.";
            }

            if (reservations > 0)
            {
                status = status + "  " + reservations + " reservation(s) are waiting.";
            }

            txtStatus.Text = status;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearResults();
            txtSearch.Clear();
            txtSearch.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearResults()
        {
            txtBookNumber.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtPublisher.Clear();
            txtTotalCopies.Clear();
            txtBorrowable.Clear();
            txtReference.Clear();
            txtAvailable.Clear();
            txtReservations.Clear();
            txtStatus.Clear();
        }
    }
}
