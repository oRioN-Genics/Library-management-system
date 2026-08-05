namespace SarasaviLibrary.Forms
{
    partial class ReturnForm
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
            this.lblAccession = new System.Windows.Forms.Label();
            this.txtAccession = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.lblBorrower = new System.Windows.Forms.Label();
            this.txtBorrower = new System.Windows.Forms.TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblLoanedOn = new System.Windows.Forms.Label();
            this.txtLoanedOn = new System.Windows.Forms.TextBox();
            this.lblDueBack = new System.Windows.Forms.Label();
            this.txtDueBack = new System.Windows.Forms.TextBox();
            this.lblOverdue = new System.Windows.Forms.Label();
            this.txtOverdue = new System.Windows.Forms.TextBox();
            this.chkLost = new System.Windows.Forms.CheckBox();
            this.btnAccept = new System.Windows.Forms.Button();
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
            this.lblHeading.Size = new System.Drawing.Size(620, 30);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Return Process";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblAccession
            //
            this.lblAccession.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblAccession.Location = new System.Drawing.Point(50, 76);
            this.lblAccession.Name = "lblAccession";
            this.lblAccession.Size = new System.Drawing.Size(150, 20);
            this.lblAccession.TabIndex = 1;
            this.lblAccession.Text = "Accession Number :";
            this.lblAccession.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtAccession
            //
            this.txtAccession.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtAccession.Location = new System.Drawing.Point(216, 75);
            this.txtAccession.Name = "txtAccession";
            this.txtAccession.Size = new System.Drawing.Size(200, 22);
            this.txtAccession.TabIndex = 2;
            //
            // btnFind
            //
            this.btnFind.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnFind.Location = new System.Drawing.Point(426, 73);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(100, 26);
            this.btnFind.TabIndex = 3;
            this.btnFind.Text = "Find Loan";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            //
            // lblBorrower
            //
            this.lblBorrower.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblBorrower.Location = new System.Drawing.Point(50, 116);
            this.lblBorrower.Name = "lblBorrower";
            this.lblBorrower.Size = new System.Drawing.Size(150, 20);
            this.lblBorrower.TabIndex = 4;
            this.lblBorrower.Text = "Borrower :";
            this.lblBorrower.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtBorrower
            //
            this.txtBorrower.BackColor = System.Drawing.SystemColors.Control;
            this.txtBorrower.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtBorrower.Location = new System.Drawing.Point(216, 115);
            this.txtBorrower.Name = "txtBorrower";
            this.txtBorrower.ReadOnly = true;
            this.txtBorrower.Size = new System.Drawing.Size(310, 22);
            this.txtBorrower.TabIndex = 5;
            //
            // lblTitle
            //
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblTitle.Location = new System.Drawing.Point(50, 148);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(150, 20);
            this.lblTitle.TabIndex = 6;
            this.lblTitle.Text = "Book Title :";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtTitle
            //
            this.txtTitle.BackColor = System.Drawing.SystemColors.Control;
            this.txtTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtTitle.Location = new System.Drawing.Point(216, 147);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.ReadOnly = true;
            this.txtTitle.Size = new System.Drawing.Size(310, 22);
            this.txtTitle.TabIndex = 7;
            //
            // lblLoanedOn
            //
            this.lblLoanedOn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblLoanedOn.Location = new System.Drawing.Point(50, 180);
            this.lblLoanedOn.Name = "lblLoanedOn";
            this.lblLoanedOn.Size = new System.Drawing.Size(150, 20);
            this.lblLoanedOn.TabIndex = 8;
            this.lblLoanedOn.Text = "Loaned On :";
            this.lblLoanedOn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtLoanedOn
            //
            this.txtLoanedOn.BackColor = System.Drawing.SystemColors.Control;
            this.txtLoanedOn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtLoanedOn.Location = new System.Drawing.Point(216, 179);
            this.txtLoanedOn.Name = "txtLoanedOn";
            this.txtLoanedOn.ReadOnly = true;
            this.txtLoanedOn.Size = new System.Drawing.Size(150, 22);
            this.txtLoanedOn.TabIndex = 9;
            //
            // lblDueBack
            //
            this.lblDueBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblDueBack.Location = new System.Drawing.Point(50, 212);
            this.lblDueBack.Name = "lblDueBack";
            this.lblDueBack.Size = new System.Drawing.Size(150, 20);
            this.lblDueBack.TabIndex = 10;
            this.lblDueBack.Text = "Due Back :";
            this.lblDueBack.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtDueBack
            //
            this.txtDueBack.BackColor = System.Drawing.SystemColors.Control;
            this.txtDueBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtDueBack.Location = new System.Drawing.Point(216, 211);
            this.txtDueBack.Name = "txtDueBack";
            this.txtDueBack.ReadOnly = true;
            this.txtDueBack.Size = new System.Drawing.Size(150, 22);
            this.txtDueBack.TabIndex = 11;
            //
            // lblOverdue
            //
            this.lblOverdue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblOverdue.Location = new System.Drawing.Point(50, 244);
            this.lblOverdue.Name = "lblOverdue";
            this.lblOverdue.Size = new System.Drawing.Size(150, 20);
            this.lblOverdue.TabIndex = 12;
            this.lblOverdue.Text = "Overdue :";
            this.lblOverdue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtOverdue
            //
            this.txtOverdue.BackColor = System.Drawing.SystemColors.Control;
            this.txtOverdue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtOverdue.Location = new System.Drawing.Point(216, 243);
            this.txtOverdue.Name = "txtOverdue";
            this.txtOverdue.ReadOnly = true;
            this.txtOverdue.Size = new System.Drawing.Size(150, 22);
            this.txtOverdue.TabIndex = 13;
            //
            // chkLost
            //
            this.chkLost.Enabled = false;
            this.chkLost.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.chkLost.Location = new System.Drawing.Point(216, 278);
            this.chkLost.Name = "chkLost";
            this.chkLost.Size = new System.Drawing.Size(310, 22);
            this.chkLost.TabIndex = 14;
            this.chkLost.Text = "The copy is lost or unusable";
            this.chkLost.UseVisualStyleBackColor = true;
            //
            // btnAccept
            //
            this.btnAccept.Enabled = false;
            this.btnAccept.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F,
                System.Drawing.FontStyle.Bold);
            this.btnAccept.Location = new System.Drawing.Point(145, 320);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(130, 32);
            this.btnAccept.TabIndex = 15;
            this.btnAccept.Text = "Accept Return";
            this.btnAccept.UseVisualStyleBackColor = true;
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
            //
            // btnClear
            //
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnClear.Location = new System.Drawing.Point(285, 320);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 32);
            this.btnClear.TabIndex = 16;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // btnClose
            //
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnClose.Location = new System.Drawing.Point(385, 320);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 32);
            this.btnClose.TabIndex = 17;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // ReturnForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(620, 372);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnAccept);
            this.Controls.Add(this.chkLost);
            this.Controls.Add(this.txtOverdue);
            this.Controls.Add(this.lblOverdue);
            this.Controls.Add(this.txtDueBack);
            this.Controls.Add(this.lblDueBack);
            this.Controls.Add(this.txtLoanedOn);
            this.Controls.Add(this.lblLoanedOn);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtBorrower);
            this.Controls.Add(this.lblBorrower);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.txtAccession);
            this.Controls.Add(this.lblAccession);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ReturnForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Return Process";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblAccession;
        private System.Windows.Forms.TextBox txtAccession;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label lblBorrower;
        private System.Windows.Forms.TextBox txtBorrower;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblLoanedOn;
        private System.Windows.Forms.TextBox txtLoanedOn;
        private System.Windows.Forms.Label lblDueBack;
        private System.Windows.Forms.TextBox txtDueBack;
        private System.Windows.Forms.Label lblOverdue;
        private System.Windows.Forms.TextBox txtOverdue;
        private System.Windows.Forms.CheckBox chkLost;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnClose;
    }
}
