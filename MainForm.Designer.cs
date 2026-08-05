namespace SarasaviLibrary.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblSignedIn = new System.Windows.Forms.Label();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnBooks = new System.Windows.Forms.Button();
            this.btnLoan = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnReservation = new System.Windows.Forms.Button();
            this.btnInquiry = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblHeading
            //
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F,
                ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.lblHeading.ForeColor = System.Drawing.Color.Navy;
            this.lblHeading.Location = new System.Drawing.Point(0, 24);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(700, 30);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "SARASAVI LIBRARY SYSTEM";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblSignedIn
            //
            this.lblSignedIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblSignedIn.Location = new System.Drawing.Point(0, 58);
            this.lblSignedIn.Name = "lblSignedIn";
            this.lblSignedIn.Size = new System.Drawing.Size(700, 20);
            this.lblSignedIn.TabIndex = 1;
            this.lblSignedIn.Text = "Choose a process";
            this.lblSignedIn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnUsers
            //
            this.btnUsers.BackColor = System.Drawing.Color.Teal;
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnUsers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnUsers.ForeColor = System.Drawing.Color.White;
            this.btnUsers.Location = new System.Drawing.Point(70, 110);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(260, 52);
            this.btnUsers.TabIndex = 2;
            this.btnUsers.Text = "User Registration";
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            //
            // btnBooks
            //
            this.btnBooks.BackColor = System.Drawing.Color.Teal;
            this.btnBooks.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBooks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnBooks.ForeColor = System.Drawing.Color.White;
            this.btnBooks.Location = new System.Drawing.Point(370, 110);
            this.btnBooks.Name = "btnBooks";
            this.btnBooks.Size = new System.Drawing.Size(260, 52);
            this.btnBooks.TabIndex = 3;
            this.btnBooks.Text = "Book Registration";
            this.btnBooks.UseVisualStyleBackColor = false;
            this.btnBooks.Click += new System.EventHandler(this.btnBooks_Click);
            //
            // btnLoan
            //
            this.btnLoan.BackColor = System.Drawing.Color.Teal;
            this.btnLoan.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnLoan.ForeColor = System.Drawing.Color.White;
            this.btnLoan.Location = new System.Drawing.Point(70, 182);
            this.btnLoan.Name = "btnLoan";
            this.btnLoan.Size = new System.Drawing.Size(260, 52);
            this.btnLoan.TabIndex = 4;
            this.btnLoan.Text = "Loan Process";
            this.btnLoan.UseVisualStyleBackColor = false;
            this.btnLoan.Click += new System.EventHandler(this.btnLoan_Click);
            //
            // btnReturn
            //
            this.btnReturn.BackColor = System.Drawing.Color.Teal;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.Location = new System.Drawing.Point(370, 182);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(260, 52);
            this.btnReturn.TabIndex = 5;
            this.btnReturn.Text = "Return Process";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            //
            // btnReservation
            //
            this.btnReservation.BackColor = System.Drawing.Color.Teal;
            this.btnReservation.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReservation.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnReservation.ForeColor = System.Drawing.Color.White;
            this.btnReservation.Location = new System.Drawing.Point(70, 254);
            this.btnReservation.Name = "btnReservation";
            this.btnReservation.Size = new System.Drawing.Size(260, 52);
            this.btnReservation.TabIndex = 6;
            this.btnReservation.Text = "Reservation Process";
            this.btnReservation.UseVisualStyleBackColor = false;
            this.btnReservation.Click += new System.EventHandler(this.btnReservation_Click);
            //
            // btnInquiry
            //
            this.btnInquiry.BackColor = System.Drawing.Color.Teal;
            this.btnInquiry.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnInquiry.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnInquiry.ForeColor = System.Drawing.Color.White;
            this.btnInquiry.Location = new System.Drawing.Point(370, 254);
            this.btnInquiry.Name = "btnInquiry";
            this.btnInquiry.Size = new System.Drawing.Size(260, 52);
            this.btnInquiry.TabIndex = 7;
            this.btnInquiry.Text = "Inquiry Process";
            this.btnInquiry.UseVisualStyleBackColor = false;
            this.btnInquiry.Click += new System.EventHandler(this.btnInquiry_Click);
            //
            // btnLogout
            //
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnLogout.Location = new System.Drawing.Point(250, 340);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(90, 32);
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Text = "Log Out";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            //
            // btnExit
            //
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnExit.Location = new System.Drawing.Point(350, 340);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(90, 32);
            this.btnExit.TabIndex = 9;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(700, 396);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnInquiry);
            this.Controls.Add(this.btnReservation);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.btnLoan);
            this.Controls.Add(this.btnBooks);
            this.Controls.Add(this.btnUsers);
            this.Controls.Add(this.lblSignedIn);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sarasavi Library Management System";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblSignedIn;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnBooks;
        private System.Windows.Forms.Button btnLoan;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnReservation;
        private System.Windows.Forms.Button btnInquiry;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnExit;
    }
}
