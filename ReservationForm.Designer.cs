namespace SarasaviLibrary.Forms
{
    partial class ReservationForm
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
            this.gbPlace = new System.Windows.Forms.GroupBox();
            this.lblResUser = new System.Windows.Forms.Label();
            this.txtResUser = new System.Windows.Forms.TextBox();
            this.lblResBook = new System.Windows.Forms.Label();
            this.txtResBook = new System.Windows.Forms.TextBox();
            this.btnReserve = new System.Windows.Forms.Button();
            this.gbCancel = new System.Windows.Forms.GroupBox();
            this.lblCanUser = new System.Windows.Forms.Label();
            this.txtCanUser = new System.Windows.Forms.TextBox();
            this.lblCanBook = new System.Windows.Forms.Label();
            this.txtCanBook = new System.Windows.Forms.TextBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.gbRelease = new System.Windows.Forms.GroupBox();
            this.lblRelAccession = new System.Windows.Forms.Label();
            this.txtRelAccession = new System.Windows.Forms.TextBox();
            this.btnRelease = new System.Windows.Forms.Button();
            this.lblReleaseHint = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.gbPlace.SuspendLayout();
            this.gbCancel.SuspendLayout();
            this.gbRelease.SuspendLayout();
            this.SuspendLayout();
            //
            // lblHeading
            //
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F,
                ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.lblHeading.ForeColor = System.Drawing.Color.Navy;
            this.lblHeading.Location = new System.Drawing.Point(0, 18);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(620, 30);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Reservation Process";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // gbPlace
            //
            this.gbPlace.Controls.Add(this.lblResUser);
            this.gbPlace.Controls.Add(this.txtResUser);
            this.gbPlace.Controls.Add(this.lblResBook);
            this.gbPlace.Controls.Add(this.txtResBook);
            this.gbPlace.Controls.Add(this.btnReserve);
            this.gbPlace.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F,
                System.Drawing.FontStyle.Bold);
            this.gbPlace.ForeColor = System.Drawing.Color.Navy;
            this.gbPlace.Location = new System.Drawing.Point(30, 62);
            this.gbPlace.Name = "gbPlace";
            this.gbPlace.Size = new System.Drawing.Size(560, 140);
            this.gbPlace.TabIndex = 1;
            this.gbPlace.TabStop = false;
            this.gbPlace.Text = "Place a reservation";
            //
            // lblResUser
            //
            this.lblResUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblResUser.ForeColor = System.Drawing.Color.Black;
            this.lblResUser.Location = new System.Drawing.Point(20, 32);
            this.lblResUser.Name = "lblResUser";
            this.lblResUser.Size = new System.Drawing.Size(150, 20);
            this.lblResUser.TabIndex = 0;
            this.lblResUser.Text = "User Number :";
            this.lblResUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtResUser
            //
            this.txtResUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtResUser.ForeColor = System.Drawing.Color.Black;
            this.txtResUser.Location = new System.Drawing.Point(186, 31);
            this.txtResUser.Name = "txtResUser";
            this.txtResUser.Size = new System.Drawing.Size(200, 22);
            this.txtResUser.TabIndex = 1;
            //
            // lblResBook
            //
            this.lblResBook.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblResBook.ForeColor = System.Drawing.Color.Black;
            this.lblResBook.Location = new System.Drawing.Point(20, 62);
            this.lblResBook.Name = "lblResBook";
            this.lblResBook.Size = new System.Drawing.Size(150, 20);
            this.lblResBook.TabIndex = 2;
            this.lblResBook.Text = "Book Number :";
            this.lblResBook.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtResBook
            //
            this.txtResBook.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtResBook.ForeColor = System.Drawing.Color.Black;
            this.txtResBook.Location = new System.Drawing.Point(186, 61);
            this.txtResBook.Name = "txtResBook";
            this.txtResBook.Size = new System.Drawing.Size(200, 22);
            this.txtResBook.TabIndex = 3;
            //
            // btnReserve
            //
            this.btnReserve.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnReserve.ForeColor = System.Drawing.Color.Black;
            this.btnReserve.Location = new System.Drawing.Point(186, 94);
            this.btnReserve.Name = "btnReserve";
            this.btnReserve.Size = new System.Drawing.Size(110, 32);
            this.btnReserve.TabIndex = 4;
            this.btnReserve.Text = "Reserve";
            this.btnReserve.UseVisualStyleBackColor = true;
            this.btnReserve.Click += new System.EventHandler(this.btnReserve_Click);
            //
            // gbCancel
            //
            this.gbCancel.Controls.Add(this.lblCanUser);
            this.gbCancel.Controls.Add(this.txtCanUser);
            this.gbCancel.Controls.Add(this.lblCanBook);
            this.gbCancel.Controls.Add(this.txtCanBook);
            this.gbCancel.Controls.Add(this.btnCancel);
            this.gbCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F,
                System.Drawing.FontStyle.Bold);
            this.gbCancel.ForeColor = System.Drawing.Color.Navy;
            this.gbCancel.Location = new System.Drawing.Point(30, 214);
            this.gbCancel.Name = "gbCancel";
            this.gbCancel.Size = new System.Drawing.Size(560, 140);
            this.gbCancel.TabIndex = 2;
            this.gbCancel.TabStop = false;
            this.gbCancel.Text = "Cancel a reservation";
            //
            // lblCanUser
            //
            this.lblCanUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblCanUser.ForeColor = System.Drawing.Color.Black;
            this.lblCanUser.Location = new System.Drawing.Point(20, 32);
            this.lblCanUser.Name = "lblCanUser";
            this.lblCanUser.Size = new System.Drawing.Size(150, 20);
            this.lblCanUser.TabIndex = 0;
            this.lblCanUser.Text = "User Number :";
            this.lblCanUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtCanUser
            //
            this.txtCanUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtCanUser.ForeColor = System.Drawing.Color.Black;
            this.txtCanUser.Location = new System.Drawing.Point(186, 31);
            this.txtCanUser.Name = "txtCanUser";
            this.txtCanUser.Size = new System.Drawing.Size(200, 22);
            this.txtCanUser.TabIndex = 1;
            //
            // lblCanBook
            //
            this.lblCanBook.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblCanBook.ForeColor = System.Drawing.Color.Black;
            this.lblCanBook.Location = new System.Drawing.Point(20, 62);
            this.lblCanBook.Name = "lblCanBook";
            this.lblCanBook.Size = new System.Drawing.Size(150, 20);
            this.lblCanBook.TabIndex = 2;
            this.lblCanBook.Text = "Book Number :";
            this.lblCanBook.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtCanBook
            //
            this.txtCanBook.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtCanBook.ForeColor = System.Drawing.Color.Black;
            this.txtCanBook.Location = new System.Drawing.Point(186, 61);
            this.txtCanBook.Name = "txtCanBook";
            this.txtCanBook.Size = new System.Drawing.Size(200, 22);
            this.txtCanBook.TabIndex = 3;
            //
            // btnCancel
            //
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.Location = new System.Drawing.Point(186, 94);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 32);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // gbRelease
            //
            this.gbRelease.Controls.Add(this.lblRelAccession);
            this.gbRelease.Controls.Add(this.txtRelAccession);
            this.gbRelease.Controls.Add(this.btnRelease);
            this.gbRelease.Controls.Add(this.lblReleaseHint);
            this.gbRelease.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F,
                System.Drawing.FontStyle.Bold);
            this.gbRelease.ForeColor = System.Drawing.Color.Navy;
            this.gbRelease.Location = new System.Drawing.Point(30, 366);
            this.gbRelease.Name = "gbRelease";
            this.gbRelease.Size = new System.Drawing.Size(560, 130);
            this.gbRelease.TabIndex = 3;
            this.gbRelease.TabStop = false;
            this.gbRelease.Text = "Reserved copy collected";
            //
            // lblRelAccession
            //
            this.lblRelAccession.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblRelAccession.ForeColor = System.Drawing.Color.Black;
            this.lblRelAccession.Location = new System.Drawing.Point(20, 32);
            this.lblRelAccession.Name = "lblRelAccession";
            this.lblRelAccession.Size = new System.Drawing.Size(150, 20);
            this.lblRelAccession.TabIndex = 0;
            this.lblRelAccession.Text = "Accession Number :";
            this.lblRelAccession.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtRelAccession
            //
            this.txtRelAccession.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtRelAccession.ForeColor = System.Drawing.Color.Black;
            this.txtRelAccession.Location = new System.Drawing.Point(186, 31);
            this.txtRelAccession.Name = "txtRelAccession";
            this.txtRelAccession.Size = new System.Drawing.Size(200, 22);
            this.txtRelAccession.TabIndex = 1;
            //
            // btnRelease
            //
            this.btnRelease.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnRelease.ForeColor = System.Drawing.Color.Black;
            this.btnRelease.Location = new System.Drawing.Point(186, 62);
            this.btnRelease.Name = "btnRelease";
            this.btnRelease.Size = new System.Drawing.Size(130, 32);
            this.btnRelease.TabIndex = 2;
            this.btnRelease.Text = "Release Copy";
            this.btnRelease.UseVisualStyleBackColor = true;
            this.btnRelease.Click += new System.EventHandler(this.btnRelease_Click);
            //
            // lblReleaseHint
            //
            this.lblReleaseHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblReleaseHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblReleaseHint.Location = new System.Drawing.Point(20, 102);
            this.lblReleaseHint.Name = "lblReleaseHint";
            this.lblReleaseHint.Size = new System.Drawing.Size(520, 18);
            this.lblReleaseHint.TabIndex = 3;
            this.lblReleaseHint.Text = "Returns the held copy to the shelf once the member has taken it.";
            this.lblReleaseHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnClose
            //
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnClose.Location = new System.Drawing.Point(265, 512);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 32);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // ReservationForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(620, 560);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.gbRelease);
            this.Controls.Add(this.gbCancel);
            this.Controls.Add(this.gbPlace);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ReservationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reservation Process";
            this.gbPlace.ResumeLayout(false);
            this.gbPlace.PerformLayout();
            this.gbCancel.ResumeLayout(false);
            this.gbCancel.PerformLayout();
            this.gbRelease.ResumeLayout(false);
            this.gbRelease.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.GroupBox gbPlace;
        private System.Windows.Forms.Label lblResUser;
        private System.Windows.Forms.TextBox txtResUser;
        private System.Windows.Forms.Label lblResBook;
        private System.Windows.Forms.TextBox txtResBook;
        private System.Windows.Forms.Button btnReserve;
        private System.Windows.Forms.GroupBox gbCancel;
        private System.Windows.Forms.Label lblCanUser;
        private System.Windows.Forms.TextBox txtCanUser;
        private System.Windows.Forms.Label lblCanBook;
        private System.Windows.Forms.TextBox txtCanBook;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox gbRelease;
        private System.Windows.Forms.Label lblRelAccession;
        private System.Windows.Forms.TextBox txtRelAccession;
        private System.Windows.Forms.Button btnRelease;
        private System.Windows.Forms.Label lblReleaseHint;
        private System.Windows.Forms.Button btnClose;
    }
}
