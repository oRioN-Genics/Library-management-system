using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using SarasaviLibrary.Forms;

namespace SarasaviLibrary
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Try the database once at the start so a stopped SQL Server gives
            // a plain message instead of a crash later on.
            try
            {
                string conStr = ConfigurationManager.ConnectionStrings["SarasaviDb"].ConnectionString;
                SqlConnection con = new SqlConnection(conStr);
                con.Open();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Cannot connect to the database.\r\n\r\n" +
                    "Install SQL Server 2022 Express LocalDB, then run " +
                    "Setup-Database.ps1 from the project folder.\r\n\r\nDetails: " + ex.Message,
                    "Sarasavi Library", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Signing out goes back to the login screen instead of closing the
            // program, so the counter can be handed to another librarian.
            bool keepRunning = true;
            while (keepRunning)
            {
                keepRunning = false;

                LoginForm login = new LoginForm();
                if (login.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                MainForm main = new MainForm(login.LibrarianName);
                main.ShowDialog();
                if (main.DialogResult == DialogResult.Retry)
                {
                    keepRunning = true;
                }
            }
        }
    }
}
