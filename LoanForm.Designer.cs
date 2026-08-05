namespace SarasaviLibrary.Forms
{
    partial class LoanForm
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
            this.grpBorrower = new System.Windows.Forms.GroupBox();
            this.lblUserNumber = new System.Windows.Forms.Label();
            this.txtUserNumber = new System.Windows.Forms.TextBox();
            this.btnCheck = new System.Windows.Forms.Button();
            this.lblNameCaption = new System.Windows.Forms.Label();
            this.lblNameValue = new System.Windows.Forms.Label();
            this.lblPrivilegesCaption = new System.Windows.Forms.Label();
            this.lblPrivilegesValue = new System.Windows.Forms.Label();
            this.lblBooksHeldCaption = new System.Windows.Forms.Label();
            this.lblBooksHeldValue = new System.Windows.Forms.Label();
            this.lblStatusCaption = new System.Windows.Forms.Label();
            this.lblStatusValue = new System.Windows.Forms.Label();
            this.grpCopies = new System.Windows.Forms.GroupBox();
            this.lblAccessions = new System.Windows.Forms.Label();
            this.txtAccessions = new System.Windows.Forms.TextBox();
            this.lblAccessionsHint = new System.Windows.Forms.Label();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpBorrower.SuspendLayout();
            this.grpCopies.SuspendLayout();
            this.SuspendLayout();
            //
            // lblHeading
            //
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F,
                ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.lblHeading.ForeColor = System.Drawing.Color.Navy;
            this.lblHeading.Location = new System.Drawing.Point(0, 18);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(640, 30);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Loan Process";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // grpBorrower
            //
            this.grpBorrower.Controls.Add(this.lblUserNumber);
            this.grpBorrower.Controls.Add(this.txtUserNumber);
            this.grpBorrower.Controls.Add(this.btnCheck);
            this.grpBorrower.Controls.Add(this.lblNameCaption);
            this.grpBorrower.Controls.Add(this.lblNameValue);
            this.grpBorrower.Controls.Add(this.lblPrivilegesCaption);
            this.grpBorrower.Controls.Add(this.lblPrivilegesValue);
            this.grpBorrower.Controls.Add(this.lblBooksHeldCaption);
            this.grpBorrower.Controls.Add(this.lblBooksHeldValue);
            this.grpBorrower.Controls.Add(this.lblStatusCaption);
            this.grpBorrower.Controls.Add(this.lblStatusValue);
            this.grpBorrower.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.grpBorrower.Location = new System.Drawing.Point(30, 60);
            this.grpBorrower.Name = "grpBorrower";
            this.grpBorrower.Size = new System.Drawing.Size(580, 180);
            this.grpBorrower.TabIndex = 1;
            this.grpBorrower.TabStop = false;
            this.grpBorrower.Text = "Borrower";
            //
            // lblUserNumber
            //
            this.lblUserNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblUserNumber.Location = new System.Drawing.Point(20, 30);
            this.lblUserNumber.Name = "lblUserNumber";
            this.lblUserNumber.Size = new System.Drawing.Size(150, 20);
            this.lblUserNumber.TabIndex = 0;
            this.lblUserNumber.Text = "User Number :";
            this.lblUserNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtUserNumber
            //
            this.txtUserNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtUserNumber.Location = new System.Drawing.Point(186, 29);
            this.txtUserNumber.Name = "txtUserNumber";
            this.txtUserNumber.Size = new System.Drawing.Size(200, 22);
            this.txtUserNumber.TabIndex = 1;
            //
            // btnCheck
            //
            this.btnCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnCheck.Location = new System.Drawing.Point(396, 27);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(90, 26);
            this.btnCheck.TabIndex = 2;
            this.btnCheck.Text = "Check";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            //
            // lblNameCaption
            //
            this.lblNameCaption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblNameCaption.Location = new System.Drawing.Point(20, 66);
            this.lblNameCaption.Name = "lblNameCaption";
            this.lblNameCaption.Size = new System.Drawing.Size(150, 20);
            this.lblNameCaption.TabIndex = 3;
            this.lblNameCaption.Text = "Name :";
            this.lblNameCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblNameValue
            //
            this.lblNameValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblNameValue.Location = new System.Drawing.Point(186, 66);
            this.lblNameValue.Name = "lblNameValue";
            this.lblNameValue.Size = new System.Drawing.Size(370, 20);
            this.lblNameValue.TabIndex = 4;
            this.lblNameValue.Text = "";
            this.lblNameValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPrivilegesCaption
            //
            this.lblPrivilegesCaption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblPrivilegesCaption.Location = new System.Drawing.Point(20, 92);
            this.lblPrivilegesCaption.Name = "lblPrivilegesCaption";
            this.lblPrivilegesCaption.Size = new System.Drawing.Size(150, 20);
            this.lblPrivilegesCaption.TabIndex = 5;
            this.lblPrivilegesCaption.Text = "Privileges :";
            this.lblPrivilegesCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblPrivilegesValue
            //
            this.lblPrivilegesValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblPrivilegesValue.Location = new System.Drawing.Point(186, 92);
            this.lblPrivilegesValue.Name = "lblPrivilegesValue";
            this.lblPrivilegesValue.Size = new System.Drawing.Size(370, 20);
            this.lblPrivilegesValue.TabIndex = 6;
            this.lblPrivilegesValue.Text = "";
            this.lblPrivilegesValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblBooksHeldCaption
            //
            this.lblBooksHeldCaption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblBooksHeldCaption.Location = new System.Drawing.Point(20, 118);
            this.lblBooksHeldCaption.Name = "lblBooksHeldCaption";
            this.lblBooksHeldCaption.Size = new System.Drawing.Size(150, 20);
            this.lblBooksHeldCaption.TabIndex = 7;
            this.lblBooksHeldCaption.Text = "Books Held :";
            this.lblBooksHeldCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblBooksHeldValue
            //
            this.lblBooksHeldValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblBooksHeldValue.Location = new System.Drawing.Point(186, 118);
            this.lblBooksHeldValue.Name = "lblBooksHeldValue";
            this.lblBooksHeldValue.Size = new System.Drawing.Size(370, 20);
            this.lblBooksHeldValue.TabIndex = 8;
            this.lblBooksHeldValue.Text = "";
            this.lblBooksHeldValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblStatusCaption
            //
            this.lblStatusCaption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblStatusCaption.Location = new System.Drawing.Point(20, 144);
            this.lblStatusCaption.Name = "lblStatusCaption";
            this.lblStatusCaption.Size = new System.Drawing.Size(150, 20);
            this.lblStatusCaption.TabIndex = 9;
            this.lblStatusCaption.Text = "Status :";
            this.lblStatusCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblStatusValue
            //
            this.lblStatusValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblStatusValue.Location = new System.Drawing.Point(186, 144);
            this.lblStatusValue.Name = "lblStatusValue";
            this.lblStatusValue.Size = new System.Drawing.Size(370, 20);
            this.lblStatusValue.TabIndex = 10;
            this.lblStatusValue.Text = "";
            this.lblStatusValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grpCopies
            //
            this.grpCopies.Controls.Add(this.lblAccessions);
            this.grpCopies.Controls.Add(this.txtAccessions);
            this.grpCopies.Controls.Add(this.lblAccessionsHint);
            this.grpCopies.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.grpCopies.Location = new System.Drawing.Point(30, 252);
            this.grpCopies.Name = "grpCopies";
            this.grpCopies.Size = new System.Drawing.Size(580, 88);
            this.grpCopies.TabIndex = 2;
            this.grpCopies.TabStop = false;
            this.grpCopies.Text = "Copies to issue";
            //
            // lblAccessions
            //
            this.lblAccessions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblAccessions.Location = new System.Drawing.Point(20, 30);
            this.lblAccessions.Name = "lblAccessions";
            this.lblAccessions.Size = new System.Drawing.Size(150, 20);
            this.lblAccessions.TabIndex = 0;
            this.lblAccessions.Text = "Accession Numbers :";
            this.lblAccessions.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtAccessions
            //
            this.txtAccessions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtAccessions.Location = new System.Drawing.Point(186, 29);
            this.txtAccessions.Name = "txtAccessions";
            this.txtAccessions.Size = new System.Drawing.Size(370, 22);
            this.txtAccessions.TabIndex = 1;
            //
            // lblAccessionsHint
            //
            this.lblAccessionsHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblAccessionsHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblAccessionsHint.Location = new System.Drawing.Point(186, 56);
            this.lblAccessionsHint.Name = "lblAccessionsHint";
            this.lblAccessionsHint.Size = new System.Drawing.Size(370, 18);
            this.lblAccessionsHint.TabIndex = 2;
            this.lblAccessionsHint.Text = "Separate several with commas.  Maximum 5 books held at a time.";
            this.lblAccessionsHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnConfirm
            //
            this.btnConfirm.Enabled = false;
            this.btnConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F,
                System.Drawing.FontStyle.Bold);
            this.btnConfirm.Location = new System.Drawing.Point(145, 360);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(110, 32);
            this.btnConfirm.TabIndex = 3;
            this.btnConfirm.Text = "Confirm Loan";
            this.btnConfirm.UseVisualStyleBackColor = true;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            //
            // btnCancel
            //
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnCancel.Location = new System.Drawing.Point(265, 360);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(130, 32);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel Request";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnClose
            //
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnClose.Location = new System.Drawing.Point(405, 360);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 32);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // LoanForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(640, 412);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.grpCopies);
            this.Controls.Add(this.grpBorrower);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoanForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Loan Process";
            this.grpBorrower.ResumeLayout(false);
            this.grpBorrower.PerformLayout();
            this.grpCopies.ResumeLayout(false);
            this.grpCopies.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.GroupBox grpBorrower;
        private System.Windows.Forms.Label lblUserNumber;
        private System.Windows.Forms.TextBox txtUserNumber;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Label lblNameCaption;
        private System.Windows.Forms.Label lblNameValue;
        private System.Windows.Forms.Label lblPrivilegesCaption;
        private System.Windows.Forms.Label lblPrivilegesValue;
        private System.Windows.Forms.Label lblBooksHeldCaption;
        private System.Windows.Forms.Label lblBooksHeldValue;
        private System.Windows.Forms.Label lblStatusCaption;
        private System.Windows.Forms.Label lblStatusValue;
        private System.Windows.Forms.GroupBox grpCopies;
        private System.Windows.Forms.Label lblAccessions;
        private System.Windows.Forms.TextBox txtAccessions;
        private System.Windows.Forms.Label lblAccessionsHint;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnClose;
    }
}
