using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SarasaviLibrary.Forms
{
    // Process 5: Book Registration.
    // The book number is one classification letter and a four digit number,
    // for example A0001. Every classification counts from 0001 on its own.
    // A book number may have 10 copies at the most.
    public partial class BookRegistrationForm : Form
    {
        string conStr = ConfigurationManager.ConnectionStrings["SarasaviDb"].ConnectionString;

        public BookRegistrationForm()
        {
            InitializeComponent();
            FormBackground.Apply(this, FormBackground.Form);
        }

        private void BookRegistrationForm_Load(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            int total = (int)numBorrowable.Value + (int)numReference.Value;
            lblTotal.Text = "Total: " + total + " of 10 allowed";

            if (total > 10)
            {
                lblTotal.ForeColor = Color.Firebrick;
            }
            else
            {
                lblTotal.ForeColor = Color.Navy;
            }
        }

        private void numBorrowable_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void numReference_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void ResetForm()
        {
            txtClassification.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtPublisher.Clear();
            txtIsbn.Clear();
            txtBookNumber.Clear();
            numBorrowable.Value = 1;
            numReference.Value = 0;
            UpdateTotal();
            txtClassification.Focus();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string classification = txtClassification.Text.Trim();
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string publisher = txtPublisher.Text.Trim();
            string isbn = txtIsbn.Text.Trim();

            if (classification.Length != 1 || char.IsLetter(classification[0]) == false)
            {
                MessageBox.Show("Enter one classification letter from A to Z.", "Sarasavi Library");
                txtClassification.Focus();
                return;
            }

            if (title == "" || author == "" || publisher == "")
            {
                MessageBox.Show("Enter the title, the author and the publisher.", "Sarasavi Library");
                return;
            }

            // The database columns have a fixed size, so long text is stopped
            // here instead of letting the insert fail.
            if (title.Length > 200 || author.Length > 200 || publisher.Length > 150)
            {
                MessageBox.Show("The title and the author may be 200 characters long, and the " +
                    "publisher 150 characters long, at the most.", "Sarasavi Library");
                return;
            }

            if (isbn.Length > 20)
            {
                MessageBox.Show("The ISBN may be 20 characters long at the most.", "Sarasavi Library");
                txtIsbn.Focus();
                return;
            }

            int borrowable = (int)numBorrowable.Value;
            int reference = (int)numReference.Value;
            int total = borrowable + reference;

            if (total < 1)
            {
                MessageBox.Show("A book needs at least one copy.", "Sarasavi Library");
                numBorrowable.Focus();
                return;
            }

            if (total > 10)
            {
                MessageBox.Show("A book number is allowed 10 copies at the most.", "Sarasavi Library");
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            // Find the last number used for this classification letter and
            // take the next one.
            SqlCommand read = new SqlCommand(
                "select last_sequence from classification_counters where classification = @c", con);
            read.Parameters.AddWithValue("@c", classification);
            object last = read.ExecuteScalar();

            int sequence;
            if (last == null)
            {
                // This letter has never been used before, so it starts at 0001.
                sequence = 1;
                SqlCommand add = new SqlCommand(
                    "insert into classification_counters (classification, last_sequence) values (@c, 1)", con);
                add.Parameters.AddWithValue("@c", classification);
                add.ExecuteNonQuery();
            }
            else
            {
                sequence = Convert.ToInt32(last) + 1;
                SqlCommand save = new SqlCommand(
                    "update classification_counters set last_sequence = @s where classification = @c", con);
                save.Parameters.AddWithValue("@s", sequence);
                save.Parameters.AddWithValue("@c", classification);
                save.ExecuteNonQuery();
            }

            string bookNumber = classification + sequence.ToString("0000");

            // Save the title and read back the id it was given.
            SqlCommand cmd = new SqlCommand(
                "insert into book_titles " +
                "(book_number, classification, sequence_number, title, author, publisher, isbn, registered_on) " +
                "values (@b, @c, @s, @t, @a, @p, @i, @d) " +
                "select scope_identity()", con);
            cmd.Parameters.AddWithValue("@b", bookNumber);
            cmd.Parameters.AddWithValue("@c", classification);
            cmd.Parameters.AddWithValue("@s", sequence);
            cmd.Parameters.AddWithValue("@t", title);
            cmd.Parameters.AddWithValue("@a", author);
            cmd.Parameters.AddWithValue("@p", publisher);
            if (isbn == "")
            {
                cmd.Parameters.AddWithValue("@i", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@i", isbn);
            }
            cmd.Parameters.AddWithValue("@d", DateTime.Now);

            int titleId = Convert.ToInt32(cmd.ExecuteScalar());

            // Now make the copies. The borrowable ones come first.
            for (int i = 1; i <= total; i++)
            {
                string lendingType = "Reference";
                if (i <= borrowable)
                {
                    lendingType = "Borrowable";
                }

                SqlCommand copy = new SqlCommand(
                    "insert into book_copies " +
                    "(book_title_id, accession_number, copy_number, lending_type, status) " +
                    "values (@t, @a, @n, @l, 'Available')", con);
                copy.Parameters.AddWithValue("@t", titleId);
                copy.Parameters.AddWithValue("@a", bookNumber + i.ToString("00"));
                copy.Parameters.AddWithValue("@n", i);
                copy.Parameters.AddWithValue("@l", lendingType);
                copy.ExecuteNonQuery();
            }

            con.Close();

            MessageBox.Show("Book number " + bookNumber + " has been registered with " +
                total + " copy(s).", "Sarasavi Library");
            ResetForm();
        }

        private void btnAddCopies_Click(object sender, EventArgs e)
        {
            string bookNumber = txtBookNumber.Text.Trim();
            if (bookNumber == "")
            {
                MessageBox.Show("Enter the book number the copies belong to.", "Sarasavi Library");
                txtBookNumber.Focus();
                return;
            }

            int borrowable = (int)numBorrowable.Value;
            int reference = (int)numReference.Value;
            int adding = borrowable + reference;

            if (adding < 1)
            {
                MessageBox.Show("Choose how many copies to add.", "Sarasavi Library");
                numBorrowable.Focus();
                return;
            }

            SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand find = new SqlCommand(
                "select id, title from book_titles where book_number = @b", con);
            find.Parameters.AddWithValue("@b", bookNumber);
            SqlDataReader dr = find.ExecuteReader();

            if (dr.Read() == false)
            {
                dr.Close();
                con.Close();
                MessageBox.Show("Book number not found.", "Sarasavi Library");
                return;
            }

            int titleId = Convert.ToInt32(dr["id"]);
            string title = dr["title"].ToString();
            dr.Close();

            // Find the highest copy number already used, so the 10 copy limit
            // is kept and the new copies carry on from there.
            SqlCommand count = new SqlCommand(
                "select isnull(max(copy_number), 0) from book_copies where book_title_id = @t", con);
            count.Parameters.AddWithValue("@t", titleId);
            int already = Convert.ToInt32(count.ExecuteScalar());

            if (already + adding > 10)
            {
                con.Close();
                MessageBox.Show(bookNumber + " already has " + already +
                    " copy(s). A book number is allowed 10 copies at the most.", "Sarasavi Library");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Add " + adding + " copy(s) to " + bookNumber + " - " + title + "?",
                "Sarasavi Library", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                con.Close();
                return;
            }

            for (int i = 1; i <= adding; i++)
            {
                int copyNumber = already + i;

                string lendingType = "Reference";
                if (i <= borrowable)
                {
                    lendingType = "Borrowable";
                }

                SqlCommand copy = new SqlCommand(
                    "insert into book_copies " +
                    "(book_title_id, accession_number, copy_number, lending_type, status) " +
                    "values (@t, @a, @n, @l, 'Available')", con);
                copy.Parameters.AddWithValue("@t", titleId);
                copy.Parameters.AddWithValue("@a", bookNumber + copyNumber.ToString("00"));
                copy.Parameters.AddWithValue("@n", copyNumber);
                copy.Parameters.AddWithValue("@l", lendingType);
                copy.ExecuteNonQuery();
            }

            con.Close();

            MessageBox.Show(adding + " copy(s) added to " + bookNumber + ".", "Sarasavi Library");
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
