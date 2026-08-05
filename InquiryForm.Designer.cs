namespace SarasaviLibrary.Forms
{
    partial class InquiryForm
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
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblSearchHint = new System.Windows.Forms.Label();
            this.lblBookNumber = new System.Windows.Forms.Label();
            this.txtBookNumber = new System.Windows.Forms.TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.txtAuthor = new System.Windows.Forms.TextBox();
            this.lblPublisher = new System.Windows.Forms.Label();
            this.txtPublisher = new System.Windows.Forms.TextBox();
            this.lblTotalCopies = new System.Windows.Forms.Label();
            this.txtTotalCopies = new System.Windows.Forms.TextBox();
            this.lblBorrowable = new System.Windows.Forms.Label();
            this.txtBorrowable = new System.Windows.Forms.TextBox();
            this.lblReference = new System.Windows.Forms.Label();
            this.txtReference = new System.Windows.Forms.TextBox();
            this.lblAvailable = new System.Windows.Forms.Label();
            this.txtAvailable = new System.Windows.Forms.TextBox();
            this.lblReservations = new System.Windows.Forms.Label();
            this.txtReservations = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblHeading
            //
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F,
                ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.lblHeading.ForeColor = System.Drawing.Color.Navy;
            this.lblHeading.Location = new System.Drawing.Point(0, 18);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(660, 30);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Inquiry Process";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblSearch
            //
            this.lblSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblSearch.Location = new System.Drawing.Point(30, 66);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(150, 20);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Search :";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtSearch
            //
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtSearch.Location = new System.Drawing.Point(196, 65);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(330, 22);
            this.txtSearch.TabIndex = 2;
            //
            // btnSearch
            //
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F,
                System.Drawing.FontStyle.Bold);
            this.btnSearch.Location = new System.Drawing.Point(540, 60);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 32);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // lblSearchHint
            //
            this.lblSearchHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblSearchHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblSearchHint.Location = new System.Drawing.Point(196, 90);
            this.lblSearchHint.Name = "lblSearchHint";
            this.lblSearchHint.Size = new System.Drawing.Size(330, 18);
            this.lblSearchHint.TabIndex = 4;
            this.lblSearchHint.Text = "Accession number, book number, or part of a title or author.";
            //
            // lblBookNumber
            //
            this.lblBookNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblBookNumber.Location = new System.Drawing.Point(30, 125);
            this.lblBookNumber.Name = "lblBookNumber";
            this.lblBookNumber.Size = new System.Drawing.Size(150, 20);
            this.lblBookNumber.TabIndex = 5;
            this.lblBookNumber.Text = "Book Number :";
            this.lblBookNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtBookNumber
            //
            this.txtBookNumber.BackColor = System.Drawing.SystemColors.Control;
            this.txtBookNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtBookNumber.Location = new System.Drawing.Point(196, 124);
            this.txtBookNumber.Name = "txtBookNumber";
            this.txtBookNumber.ReadOnly = true;
            this.txtBookNumber.Size = new System.Drawing.Size(160, 22);
            this.txtBookNumber.TabIndex = 6;
            //
            // lblTitle
            //
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblTitle.Location = new System.Drawing.Point(30, 155);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(150, 20);
            this.lblTitle.TabIndex = 7;
            this.lblTitle.Text = "Title :";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtTitle
            //
            this.txtTitle.BackColor = System.Drawing.SystemColors.Control;
            this.txtTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtTitle.Location = new System.Drawing.Point(196, 154);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.ReadOnly = true;
            this.txtTitle.Size = new System.Drawing.Size(430, 22);
            this.txtTitle.TabIndex = 8;
            //
            // lblAuthor
            //
            this.lblAuthor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblAuthor.Location = new System.Drawing.Point(30, 185);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(150, 20);
            this.lblAuthor.TabIndex = 9;
            this.lblAuthor.Text = "Author :";
            this.lblAuthor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtAuthor
            //
            this.txtAuthor.BackColor = System.Drawing.SystemColors.Control;
            this.txtAuthor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtAuthor.Location = new System.Drawing.Point(196, 184);
            this.txtAuthor.Name = "txtAuthor";
            this.txtAuthor.ReadOnly = true;
            this.txtAuthor.Size = new System.Drawing.Size(430, 22);
            this.txtAuthor.TabIndex = 10;
            //
            // lblPublisher
            //
            this.lblPublisher.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblPublisher.Location = new System.Drawing.Point(30, 215);
            this.lblPublisher.Name = "lblPublisher";
            this.lblPublisher.Size = new System.Drawing.Size(150, 20);
            this.lblPublisher.TabIndex = 11;
            this.lblPublisher.Text = "Publisher :";
            this.lblPublisher.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtPublisher
            //
            this.txtPublisher.BackColor = System.Drawing.SystemColors.Control;
            this.txtPublisher.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtPublisher.Location = new System.Drawing.Point(196, 214);
            this.txtPublisher.Name = "txtPublisher";
            this.txtPublisher.ReadOnly = true;
            this.txtPublisher.Size = new System.Drawing.Size(430, 22);
            this.txtPublisher.TabIndex = 12;
            //
            // lblTotalCopies
            //
            this.lblTotalCopies.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblTotalCopies.Location = new System.Drawing.Point(30, 245);
            this.lblTotalCopies.Name = "lblTotalCopies";
            this.lblTotalCopies.Size = new System.Drawing.Size(150, 20);
            this.lblTotalCopies.TabIndex = 13;
            this.lblTotalCopies.Text = "Total Copies :";
            this.lblTotalCopies.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtTotalCopies
            //
            this.txtTotalCopies.BackColor = System.Drawing.SystemColors.Control;
            this.txtTotalCopies.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtTotalCopies.Location = new System.Drawing.Point(196, 244);
            this.txtTotalCopies.Name = "txtTotalCopies";
            this.txtTotalCopies.ReadOnly = true;
            this.txtTotalCopies.Size = new System.Drawing.Size(80, 22);
            this.txtTotalCopies.TabIndex = 14;
            //
            // lblBorrowable
            //
            this.lblBorrowable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblBorrowable.Location = new System.Drawing.Point(30, 275);
            this.lblBorrowable.Name = "lblBorrowable";
            this.lblBorrowable.Size = new System.Drawing.Size(150, 20);
            this.lblBorrowable.TabIndex = 15;
            this.lblBorrowable.Text = "Borrowable :";
            this.lblBorrowable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtBorrowable
            //
            this.txtBorrowable.BackColor = System.Drawing.SystemColors.Control;
            this.txtBorrowable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtBorrowable.Location = new System.Drawing.Point(196, 274);
            this.txtBorrowable.Name = "txtBorrowable";
            this.txtBorrowable.ReadOnly = true;
            this.txtBorrowable.Size = new System.Drawing.Size(80, 22);
            this.txtBorrowable.TabIndex = 16;
            //
            // lblReference
            //
            this.lblReference.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblReference.Location = new System.Drawing.Point(30, 305);
            this.lblReference.Name = "lblReference";
            this.lblReference.Size = new System.Drawing.Size(150, 20);
            this.lblReference.TabIndex = 17;
            this.lblReference.Text = "Reference Copies :";
            this.lblReference.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtReference
            //
            this.txtReference.BackColor = System.Drawing.SystemColors.Control;
            this.txtReference.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtReference.Location = new System.Drawing.Point(196, 304);
            this.txtReference.Name = "txtReference";
            this.txtReference.ReadOnly = true;
            this.txtReference.Size = new System.Drawing.Size(80, 22);
            this.txtReference.TabIndex = 18;
            //
            // lblAvailable
            //
            this.lblAvailable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblAvailable.Location = new System.Drawing.Point(30, 335);
            this.lblAvailable.Name = "lblAvailable";
            this.lblAvailable.Size = new System.Drawing.Size(150, 20);
            this.lblAvailable.TabIndex = 19;
            this.lblAvailable.Text = "Available :";
            this.lblAvailable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtAvailable
            //
            this.txtAvailable.BackColor = System.Drawing.SystemColors.Control;
            this.txtAvailable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtAvailable.Location = new System.Drawing.Point(196, 334);
            this.txtAvailable.Name = "txtAvailable";
            this.txtAvailable.ReadOnly = true;
            this.txtAvailable.Size = new System.Drawing.Size(80, 22);
            this.txtAvailable.TabIndex = 20;
            //
            // lblReservations
            //
            this.lblReservations.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblReservations.Location = new System.Drawing.Point(30, 365);
            this.lblReservations.Name = "lblReservations";
            this.lblReservations.Size = new System.Drawing.Size(150, 20);
            this.lblReservations.TabIndex = 21;
            this.lblReservations.Text = "Reservations :";
            this.lblReservations.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtReservations
            //
            this.txtReservations.BackColor = System.Drawing.SystemColors.Control;
            this.txtReservations.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtReservations.Location = new System.Drawing.Point(196, 364);
            this.txtReservations.Name = "txtReservations";
            this.txtReservations.ReadOnly = true;
            this.txtReservations.Size = new System.Drawing.Size(80, 22);
            this.txtReservations.TabIndex = 22;
            //
            // lblStatus
            //
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblStatus.Location = new System.Drawing.Point(30, 395);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(150, 20);
            this.lblStatus.TabIndex = 23;
            this.lblStatus.Text = "Status :";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtStatus
            //
            this.txtStatus.BackColor = System.Drawing.SystemColors.Control;
            this.txtStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtStatus.Location = new System.Drawing.Point(196, 394);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.Size = new System.Drawing.Size(430, 22);
            this.txtStatus.TabIndex = 24;
            //
            // btnClear
            //
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnClear.Location = new System.Drawing.Point(240, 440);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 32);
            this.btnClear.TabIndex = 25;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // btnClose
            //
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnClose.Location = new System.Drawing.Point(340, 440);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 32);
            this.btnClose.TabIndex = 26;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // InquiryForm
            //
            this.AcceptButton = this.btnSearch;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(660, 496);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.txtReservations);
            this.Controls.Add(this.lblReservations);
            this.Controls.Add(this.txtAvailable);
            this.Controls.Add(this.lblAvailable);
            this.Controls.Add(this.txtReference);
            this.Controls.Add(this.lblReference);
            this.Controls.Add(this.txtBorrowable);
            this.Controls.Add(this.lblBorrowable);
            this.Controls.Add(this.txtTotalCopies);
            this.Controls.Add(this.lblTotalCopies);
            this.Controls.Add(this.txtPublisher);
            this.Controls.Add(this.lblPublisher);
            this.Controls.Add(this.txtAuthor);
            this.Controls.Add(this.lblAuthor);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtBookNumber);
            this.Controls.Add(this.lblBookNumber);
            this.Controls.Add(this.lblSearchHint);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "InquiryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inquiry Process";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblSearchHint;
        private System.Windows.Forms.Label lblBookNumber;
        private System.Windows.Forms.TextBox txtBookNumber;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.Label lblPublisher;
        private System.Windows.Forms.TextBox txtPublisher;
        private System.Windows.Forms.Label lblTotalCopies;
        private System.Windows.Forms.TextBox txtTotalCopies;
        private System.Windows.Forms.Label lblBorrowable;
        private System.Windows.Forms.TextBox txtBorrowable;
        private System.Windows.Forms.Label lblReference;
        private System.Windows.Forms.TextBox txtReference;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.TextBox txtAvailable;
        private System.Windows.Forms.Label lblReservations;
        private System.Windows.Forms.TextBox txtReservations;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnClose;
    }
}
