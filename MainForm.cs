using System;
using System.Windows.Forms;

namespace SarasaviLibrary.Forms
{
    // The main menu. Every button opens one process window and waits until
    // it is closed, so the librarian always comes back to this screen.
    public partial class MainForm : Form
    {
        public MainForm(string librarianName)
        {
            InitializeComponent();
            FormBackground.Apply(this, FormBackground.Form);
            lblSignedIn.Text = "Signed in as " + librarianName + "   -   Choose a process";
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            UserRegistrationForm form = new UserRegistrationForm();
            form.ShowDialog(this);
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            BookRegistrationForm form = new BookRegistrationForm();
            form.ShowDialog(this);
        }

        private void btnLoan_Click(object sender, EventArgs e)
        {
            LoanForm form = new LoanForm();
            form.ShowDialog(this);
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            ReturnForm form = new ReturnForm();
            form.ShowDialog(this);
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            ReservationForm form = new ReservationForm();
            form.ShowDialog(this);
        }

        private void btnInquiry_Click(object sender, EventArgs e)
        {
            InquiryForm form = new InquiryForm();
            form.ShowDialog(this);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Sign out of the system?", "Sarasavi Library",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                DialogResult = DialogResult.Retry;
                Close();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
