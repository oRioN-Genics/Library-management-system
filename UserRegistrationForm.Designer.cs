namespace SarasaviLibrary.Forms
{
    partial class UserRegistrationForm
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
            this.lblUserNumber = new System.Windows.Forms.Label();
            this.txtUserNumber = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblSex = new System.Windows.Forms.Label();
            this.cboSex = new System.Windows.Forms.ComboBox();
            this.lblNic = new System.Windows.Forms.Label();
            this.txtNic = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblUserType = new System.Windows.Forms.Label();
            this.rdoMember = new System.Windows.Forms.RadioButton();
            this.rdoVisitor = new System.Windows.Forms.RadioButton();
            this.lblPrivilegesCaption = new System.Windows.Forms.Label();
            this.lblPrivileges = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnActivate = new System.Windows.Forms.Button();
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
            this.lblHeading.Size = new System.Drawing.Size(640, 30);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "User Registration";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblUserNumber
            //
            this.lblUserNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblUserNumber.Location = new System.Drawing.Point(60, 70);
            this.lblUserNumber.Name = "lblUserNumber";
            this.lblUserNumber.Size = new System.Drawing.Size(150, 20);
            this.lblUserNumber.TabIndex = 1;
            this.lblUserNumber.Text = "User Number :";
            this.lblUserNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtUserNumber
            //
            this.txtUserNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtUserNumber.Location = new System.Drawing.Point(225, 69);
            this.txtUserNumber.Name = "txtUserNumber";
            this.txtUserNumber.Size = new System.Drawing.Size(160, 22);
            this.txtUserNumber.TabIndex = 2;
            //
            // btnSearch
            //
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnSearch.Location = new System.Drawing.Point(395, 67);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 26);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // lblName
            //
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblName.Location = new System.Drawing.Point(60, 106);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(150, 20);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Full Name :";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtName
            //
            this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtName.Location = new System.Drawing.Point(225, 105);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(320, 22);
            this.txtName.TabIndex = 5;
            //
            // lblSex
            //
            this.lblSex.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblSex.Location = new System.Drawing.Point(60, 142);
            this.lblSex.Name = "lblSex";
            this.lblSex.Size = new System.Drawing.Size(150, 20);
            this.lblSex.TabIndex = 6;
            this.lblSex.Text = "Sex :";
            this.lblSex.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboSex
            //
            this.cboSex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSex.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.cboSex.FormattingEnabled = true;
            this.cboSex.Location = new System.Drawing.Point(225, 141);
            this.cboSex.Name = "cboSex";
            this.cboSex.Size = new System.Drawing.Size(160, 24);
            this.cboSex.TabIndex = 7;
            //
            // lblNic
            //
            this.lblNic.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblNic.Location = new System.Drawing.Point(60, 178);
            this.lblNic.Name = "lblNic";
            this.lblNic.Size = new System.Drawing.Size(150, 20);
            this.lblNic.TabIndex = 8;
            this.lblNic.Text = "NIC Number :";
            this.lblNic.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtNic
            //
            this.txtNic.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtNic.Location = new System.Drawing.Point(225, 177);
            this.txtNic.Name = "txtNic";
            this.txtNic.Size = new System.Drawing.Size(320, 22);
            this.txtNic.TabIndex = 9;
            //
            // lblAddress
            //
            this.lblAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblAddress.Location = new System.Drawing.Point(60, 214);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(150, 20);
            this.lblAddress.TabIndex = 10;
            this.lblAddress.Text = "Address :";
            this.lblAddress.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtAddress
            //
            this.txtAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtAddress.Location = new System.Drawing.Point(225, 213);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(320, 22);
            this.txtAddress.TabIndex = 11;
            //
            // lblUserType
            //
            this.lblUserType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblUserType.Location = new System.Drawing.Point(60, 250);
            this.lblUserType.Name = "lblUserType";
            this.lblUserType.Size = new System.Drawing.Size(150, 20);
            this.lblUserType.TabIndex = 12;
            this.lblUserType.Text = "User Type :";
            this.lblUserType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // rdoMember
            //
            this.rdoMember.Checked = true;
            this.rdoMember.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.rdoMember.Location = new System.Drawing.Point(225, 250);
            this.rdoMember.Name = "rdoMember";
            this.rdoMember.Size = new System.Drawing.Size(180, 22);
            this.rdoMember.TabIndex = 13;
            this.rdoMember.TabStop = true;
            this.rdoMember.Text = "Registered Member";
            this.rdoMember.UseVisualStyleBackColor = true;
            this.rdoMember.CheckedChanged += new System.EventHandler(this.rdoMember_CheckedChanged);
            //
            // rdoVisitor
            //
            this.rdoVisitor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.rdoVisitor.Location = new System.Drawing.Point(415, 250);
            this.rdoVisitor.Name = "rdoVisitor";
            this.rdoVisitor.Size = new System.Drawing.Size(180, 22);
            this.rdoVisitor.TabIndex = 14;
            this.rdoVisitor.Text = "Registered Visitor";
            this.rdoVisitor.UseVisualStyleBackColor = true;
            this.rdoVisitor.CheckedChanged += new System.EventHandler(this.rdoVisitor_CheckedChanged);
            //
            // lblPrivilegesCaption
            //
            this.lblPrivilegesCaption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblPrivilegesCaption.Location = new System.Drawing.Point(60, 286);
            this.lblPrivilegesCaption.Name = "lblPrivilegesCaption";
            this.lblPrivilegesCaption.Size = new System.Drawing.Size(150, 20);
            this.lblPrivilegesCaption.TabIndex = 15;
            this.lblPrivilegesCaption.Text = "Privileges :";
            this.lblPrivilegesCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblPrivileges
            //
            this.lblPrivileges.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblPrivileges.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblPrivileges.Location = new System.Drawing.Point(225, 286);
            this.lblPrivileges.Name = "lblPrivileges";
            this.lblPrivileges.Size = new System.Drawing.Size(360, 40);
            this.lblPrivileges.TabIndex = 16;
            this.lblPrivileges.Text = "";
            this.lblPrivileges.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnRegister
            //
            this.btnRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F,
                System.Drawing.FontStyle.Bold);
            this.btnRegister.Location = new System.Drawing.Point(26, 350);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(130, 32);
            this.btnRegister.TabIndex = 17;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            //
            // btnClear
            //
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnClear.Location = new System.Drawing.Point(172, 350);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(130, 32);
            this.btnClear.TabIndex = 18;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // btnActivate
            //
            this.btnActivate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnActivate.Location = new System.Drawing.Point(318, 350);
            this.btnActivate.Name = "btnActivate";
            this.btnActivate.Size = new System.Drawing.Size(150, 32);
            this.btnActivate.TabIndex = 19;
            this.btnActivate.Text = "Activate / Deactivate";
            this.btnActivate.UseVisualStyleBackColor = true;
            this.btnActivate.Click += new System.EventHandler(this.btnActivate_Click);
            //
            // btnClose
            //
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnClose.Location = new System.Drawing.Point(484, 350);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 32);
            this.btnClose.TabIndex = 20;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // UserRegistrationForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(640, 410);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnActivate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.lblPrivileges);
            this.Controls.Add(this.lblPrivilegesCaption);
            this.Controls.Add(this.rdoVisitor);
            this.Controls.Add(this.rdoMember);
            this.Controls.Add(this.lblUserType);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtNic);
            this.Controls.Add(this.lblNic);
            this.Controls.Add(this.cboSex);
            this.Controls.Add(this.lblSex);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtUserNumber);
            this.Controls.Add(this.lblUserNumber);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "UserRegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Registration";
            this.Load += new System.EventHandler(this.UserRegistrationForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblUserNumber;
        private System.Windows.Forms.TextBox txtUserNumber;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblSex;
        private System.Windows.Forms.ComboBox cboSex;
        private System.Windows.Forms.Label lblNic;
        private System.Windows.Forms.TextBox txtNic;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblUserType;
        private System.Windows.Forms.RadioButton rdoMember;
        private System.Windows.Forms.RadioButton rdoVisitor;
        private System.Windows.Forms.Label lblPrivilegesCaption;
        private System.Windows.Forms.Label lblPrivileges;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnActivate;
        private System.Windows.Forms.Button btnClose;
    }
}
