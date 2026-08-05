namespace SarasaviLibrary.Forms
{
    partial class BookRegistrationForm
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
            this.lblClassification = new System.Windows.Forms.Label();
            this.txtClassification = new System.Windows.Forms.TextBox();
            this.lblClassificationHint = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.txtAuthor = new System.Windows.Forms.TextBox();
            this.lblPublisher = new System.Windows.Forms.Label();
            this.txtPublisher = new System.Windows.Forms.TextBox();
            this.lblIsbn = new System.Windows.Forms.Label();
            this.txtIsbn = new System.Windows.Forms.TextBox();
            this.lblBookNumber = new System.Windows.Forms.Label();
            this.txtBookNumber = new System.Windows.Forms.TextBox();
            this.lblBookNumberHint = new System.Windows.Forms.Label();
            this.lblBorrowable = new System.Windows.Forms.Label();
            this.numBorrowable = new System.Windows.Forms.NumericUpDown();
            this.lblReference = new System.Windows.Forms.Label();
            this.numReference = new System.Windows.Forms.NumericUpDown();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnAddCopies = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numBorrowable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numReference)).BeginInit();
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
            this.lblHeading.Text = "Book Registration";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblClassification
            //
            this.lblClassification.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblClassification.Location = new System.Drawing.Point(60, 70);
            this.lblClassification.Name = "lblClassification";
            this.lblClassification.Size = new System.Drawing.Size(150, 20);
            this.lblClassification.TabIndex = 1;
            this.lblClassification.Text = "Classification :";
            this.lblClassification.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtClassification
            //
            this.txtClassification.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtClassification.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtClassification.Location = new System.Drawing.Point(225, 69);
            this.txtClassification.MaxLength = 1;
            this.txtClassification.Name = "txtClassification";
            this.txtClassification.Size = new System.Drawing.Size(40, 22);
            this.txtClassification.TabIndex = 2;
            //
            // lblClassificationHint
            //
            this.lblClassificationHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblClassificationHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblClassificationHint.Location = new System.Drawing.Point(275, 70);
            this.lblClassificationHint.Name = "lblClassificationHint";
            this.lblClassificationHint.Size = new System.Drawing.Size(270, 20);
            this.lblClassificationHint.TabIndex = 3;
            this.lblClassificationHint.Text = "One letter A to Z. The book number becomes X9999.";
            this.lblClassificationHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTitle
            //
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblTitle.Location = new System.Drawing.Point(60, 106);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(150, 20);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "Book Title :";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtTitle
            //
            this.txtTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtTitle.Location = new System.Drawing.Point(225, 105);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(320, 22);
            this.txtTitle.TabIndex = 5;
            //
            // lblAuthor
            //
            this.lblAuthor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblAuthor.Location = new System.Drawing.Point(60, 142);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(150, 20);
            this.lblAuthor.TabIndex = 6;
            this.lblAuthor.Text = "Author :";
            this.lblAuthor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtAuthor
            //
            this.txtAuthor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtAuthor.Location = new System.Drawing.Point(225, 141);
            this.txtAuthor.Name = "txtAuthor";
            this.txtAuthor.Size = new System.Drawing.Size(320, 22);
            this.txtAuthor.TabIndex = 7;
            //
            // lblPublisher
            //
            this.lblPublisher.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblPublisher.Location = new System.Drawing.Point(60, 178);
            this.lblPublisher.Name = "lblPublisher";
            this.lblPublisher.Size = new System.Drawing.Size(150, 20);
            this.lblPublisher.TabIndex = 8;
            this.lblPublisher.Text = "Publisher :";
            this.lblPublisher.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtPublisher
            //
            this.txtPublisher.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtPublisher.Location = new System.Drawing.Point(225, 177);
            this.txtPublisher.Name = "txtPublisher";
            this.txtPublisher.Size = new System.Drawing.Size(320, 22);
            this.txtPublisher.TabIndex = 9;
            //
            // lblIsbn
            //
            this.lblIsbn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblIsbn.Location = new System.Drawing.Point(60, 214);
            this.lblIsbn.Name = "lblIsbn";
            this.lblIsbn.Size = new System.Drawing.Size(150, 20);
            this.lblIsbn.TabIndex = 10;
            this.lblIsbn.Text = "ISBN (optional) :";
            this.lblIsbn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtIsbn
            //
            this.txtIsbn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtIsbn.Location = new System.Drawing.Point(225, 213);
            this.txtIsbn.Name = "txtIsbn";
            this.txtIsbn.Size = new System.Drawing.Size(320, 22);
            this.txtIsbn.TabIndex = 11;
            //
            // lblBookNumber
            //
            this.lblBookNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblBookNumber.Location = new System.Drawing.Point(60, 250);
            this.lblBookNumber.Name = "lblBookNumber";
            this.lblBookNumber.Size = new System.Drawing.Size(150, 20);
            this.lblBookNumber.TabIndex = 12;
            this.lblBookNumber.Text = "Book Number :";
            this.lblBookNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtBookNumber
            //
            this.txtBookNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtBookNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtBookNumber.Location = new System.Drawing.Point(225, 249);
            this.txtBookNumber.MaxLength = 5;
            this.txtBookNumber.Name = "txtBookNumber";
            this.txtBookNumber.Size = new System.Drawing.Size(120, 22);
            this.txtBookNumber.TabIndex = 13;
            //
            // lblBookNumberHint
            //
            this.lblBookNumberHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblBookNumberHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblBookNumberHint.Location = new System.Drawing.Point(355, 250);
            this.lblBookNumberHint.Name = "lblBookNumberHint";
            this.lblBookNumberHint.Size = new System.Drawing.Size(240, 20);
            this.lblBookNumberHint.TabIndex = 14;
            this.lblBookNumberHint.Text = "An existing title. Used by Add Copies only.";
            this.lblBookNumberHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblBorrowable
            //
            this.lblBorrowable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblBorrowable.Location = new System.Drawing.Point(60, 286);
            this.lblBorrowable.Name = "lblBorrowable";
            this.lblBorrowable.Size = new System.Drawing.Size(150, 20);
            this.lblBorrowable.TabIndex = 15;
            this.lblBorrowable.Text = "Borrowable Copies :";
            this.lblBorrowable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // numBorrowable
            //
            this.numBorrowable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.numBorrowable.Location = new System.Drawing.Point(225, 285);
            this.numBorrowable.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numBorrowable.Name = "numBorrowable";
            this.numBorrowable.Size = new System.Drawing.Size(60, 22);
            this.numBorrowable.TabIndex = 16;
            this.numBorrowable.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numBorrowable.ValueChanged += new System.EventHandler(this.numBorrowable_ValueChanged);
            //
            // lblReference
            //
            this.lblReference.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblReference.Location = new System.Drawing.Point(300, 286);
            this.lblReference.Name = "lblReference";
            this.lblReference.Size = new System.Drawing.Size(150, 20);
            this.lblReference.TabIndex = 17;
            this.lblReference.Text = "Reference Copies :";
            this.lblReference.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // numReference
            //
            this.numReference.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.numReference.Location = new System.Drawing.Point(465, 285);
            this.numReference.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numReference.Name = "numReference";
            this.numReference.Size = new System.Drawing.Size(60, 22);
            this.numReference.TabIndex = 18;
            this.numReference.ValueChanged += new System.EventHandler(this.numReference_ValueChanged);
            //
            // lblTotal
            //
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblTotal.ForeColor = System.Drawing.Color.Navy;
            this.lblTotal.Location = new System.Drawing.Point(225, 322);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(360, 20);
            this.lblTotal.TabIndex = 19;
            this.lblTotal.Text = "Total: 1 of 10 allowed";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnRegister
            //
            this.btnRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F,
                System.Drawing.FontStyle.Bold);
            this.btnRegister.Location = new System.Drawing.Point(36, 372);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(130, 32);
            this.btnRegister.TabIndex = 20;
            this.btnRegister.Text = "Register Book";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            //
            // btnAddCopies
            //
            this.btnAddCopies.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnAddCopies.Location = new System.Drawing.Point(182, 372);
            this.btnAddCopies.Name = "btnAddCopies";
            this.btnAddCopies.Size = new System.Drawing.Size(130, 32);
            this.btnAddCopies.TabIndex = 21;
            this.btnAddCopies.Text = "Add Copies";
            this.btnAddCopies.UseVisualStyleBackColor = true;
            this.btnAddCopies.Click += new System.EventHandler(this.btnAddCopies_Click);
            //
            // btnClear
            //
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnClear.Location = new System.Drawing.Point(328, 372);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(130, 32);
            this.btnClear.TabIndex = 22;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // btnClose
            //
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnClose.Location = new System.Drawing.Point(474, 372);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 32);
            this.btnClose.TabIndex = 23;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // BookRegistrationForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(640, 430);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnAddCopies);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.numReference);
            this.Controls.Add(this.lblReference);
            this.Controls.Add(this.numBorrowable);
            this.Controls.Add(this.lblBorrowable);
            this.Controls.Add(this.lblBookNumberHint);
            this.Controls.Add(this.txtBookNumber);
            this.Controls.Add(this.lblBookNumber);
            this.Controls.Add(this.txtIsbn);
            this.Controls.Add(this.lblIsbn);
            this.Controls.Add(this.txtPublisher);
            this.Controls.Add(this.lblPublisher);
            this.Controls.Add(this.txtAuthor);
            this.Controls.Add(this.lblAuthor);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblClassificationHint);
            this.Controls.Add(this.txtClassification);
            this.Controls.Add(this.lblClassification);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "BookRegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Book Registration";
            this.Load += new System.EventHandler(this.BookRegistrationForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numBorrowable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numReference)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblClassification;
        private System.Windows.Forms.TextBox txtClassification;
        private System.Windows.Forms.Label lblClassificationHint;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.Label lblPublisher;
        private System.Windows.Forms.TextBox txtPublisher;
        private System.Windows.Forms.Label lblIsbn;
        private System.Windows.Forms.TextBox txtIsbn;
        private System.Windows.Forms.Label lblBookNumber;
        private System.Windows.Forms.TextBox txtBookNumber;
        private System.Windows.Forms.Label lblBookNumberHint;
        private System.Windows.Forms.Label lblBorrowable;
        private System.Windows.Forms.NumericUpDown numBorrowable;
        private System.Windows.Forms.Label lblReference;
        private System.Windows.Forms.NumericUpDown numReference;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnAddCopies;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnClose;
    }
}
