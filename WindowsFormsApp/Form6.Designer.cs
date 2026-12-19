
namespace WindowsFormsApp
{
    partial class Form6
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblBankName;
        private System.Windows.Forms.Label lblSettings;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Button btnAccountInfo;
        private System.Windows.Forms.Button btnChangeAccount;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelAccountInfo;
        private System.Windows.Forms.Label lblAccountTitle;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblSSN;
        private System.Windows.Forms.Label lblAccountNumber;
        private System.Windows.Forms.Label lblAccountType;
        private System.Windows.Forms.Label lblBranch;

        private System.Windows.Forms.Label labelNameValue;
        private System.Windows.Forms.Label labelSSNValue;
        private System.Windows.Forms.Label labelAccountValue;
        private System.Windows.Forms.Label labelAccountTypeValue;
        private System.Windows.Forms.Label labelBranchValue;

        private System.Windows.Forms.Panel panelChangePassword;
        private System.Windows.Forms.Label lblPasswordTitle;
        private System.Windows.Forms.Label lblCurrentPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox textCurrentPassword;
        private System.Windows.Forms.TextBox textNewPassword;
        private System.Windows.Forms.TextBox textConfirmPassword;
        private System.Windows.Forms.CheckBox checkShowPassword;
        private System.Windows.Forms.Button btnUpdatePassword;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.lblBankName = new System.Windows.Forms.Label();
            this.btnAccountInfo = new System.Windows.Forms.Button();
            this.btnChangeAccount = new System.Windows.Forms.Button();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblSettings = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();

            this.panelContent = new System.Windows.Forms.Panel();

            this.panelAccountInfo = new System.Windows.Forms.Panel();
            this.lblAccountTitle = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.lblSSN = new System.Windows.Forms.Label();
            this.lblAccountNumber = new System.Windows.Forms.Label();
            this.lblAccountType = new System.Windows.Forms.Label();
            this.lblBranch = new System.Windows.Forms.Label();

            this.labelNameValue = new System.Windows.Forms.Label();
            this.labelSSNValue = new System.Windows.Forms.Label();
            this.labelAccountValue = new System.Windows.Forms.Label();
            this.labelAccountTypeValue = new System.Windows.Forms.Label();
            this.labelBranchValue = new System.Windows.Forms.Label();

            this.panelChangePassword = new System.Windows.Forms.Panel();
            this.lblPasswordTitle = new System.Windows.Forms.Label();
            this.lblCurrentPassword = new System.Windows.Forms.Label();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.textCurrentPassword = new System.Windows.Forms.TextBox();
            this.textNewPassword = new System.Windows.Forms.TextBox();
            this.textConfirmPassword = new System.Windows.Forms.TextBox();
            this.checkShowPassword = new System.Windows.Forms.CheckBox();
            this.btnUpdatePassword = new System.Windows.Forms.Button();

            this.panelSidebar.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelAccountInfo.SuspendLayout();
            this.panelChangePassword.SuspendLayout();
            this.SuspendLayout();

            // panelSidebar
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(20, 35, 60);
            this.panelSidebar.Controls.Add(this.lblBankName);
            this.panelSidebar.Controls.Add(this.btnAccountInfo);
            this.panelSidebar.Controls.Add(this.btnChangeAccount);
            this.panelSidebar.Controls.Add(this.btnChangePassword);
            this.panelSidebar.Controls.Add(this.btnClose);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(230, 613);
            this.panelSidebar.TabIndex = 2;

            // lblBankName
            this.lblBankName.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblBankName.ForeColor = System.Drawing.Color.White;
            this.lblBankName.Location = new System.Drawing.Point(20, 35);
            this.lblBankName.Name = "lblBankName";
            this.lblBankName.Size = new System.Drawing.Size(195, 65);
            this.lblBankName.TabIndex = 0;
            this.lblBankName.Text = "EL SHOROUK\r\nBANK";
            this.lblBankName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnAccountInfo
            this.btnAccountInfo.BackColor = System.Drawing.Color.FromArgb(35, 55, 85);
            this.btnAccountInfo.FlatAppearance.BorderSize = 0;
            this.btnAccountInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccountInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAccountInfo.ForeColor = System.Drawing.Color.White;
            this.btnAccountInfo.Location = new System.Drawing.Point(15, 155);
            this.btnAccountInfo.Name = "btnAccountInfo";
            this.btnAccountInfo.Size = new System.Drawing.Size(200, 45);
            this.btnAccountInfo.TabIndex = 1;
            this.btnAccountInfo.Text = "Account Information";
            this.btnAccountInfo.UseVisualStyleBackColor = false;
            this.btnAccountInfo.Click += new System.EventHandler(this.btnAccountInfo_Click);

            // btnChangeAccount
            this.btnChangeAccount.BackColor = System.Drawing.Color.FromArgb(35, 55, 85);
            this.btnChangeAccount.FlatAppearance.BorderSize = 0;
            this.btnChangeAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangeAccount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnChangeAccount.ForeColor = System.Drawing.Color.White;
            this.btnChangeAccount.Location = new System.Drawing.Point(15, 215);
            this.btnChangeAccount.Name = "btnChangeAccount";
            this.btnChangeAccount.Size = new System.Drawing.Size(200, 45);
            this.btnChangeAccount.TabIndex = 2;
            this.btnChangeAccount.Text = "Change Account";
            this.btnChangeAccount.UseVisualStyleBackColor = false;
            this.btnChangeAccount.Click += new System.EventHandler(this.btnChangeAccount_Click);

            // btnChangePassword
            this.btnChangePassword.BackColor = System.Drawing.Color.FromArgb(35, 55, 85);
            this.btnChangePassword.FlatAppearance.BorderSize = 0;
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Location = new System.Drawing.Point(15, 275);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(200, 45);
            this.btnChangePassword.TabIndex = 3;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);

            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(180, 55, 55);
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(15, 535);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(200, 45);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Back to Dashboard";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.lblSettings);
            this.panelHeader.Controls.Add(this.lblSubtitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(230, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(670, 105);
            this.panelHeader.TabIndex = 1;

            // lblSettings
            this.lblSettings.AutoSize = true;
            this.lblSettings.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSettings.ForeColor = System.Drawing.Color.FromArgb(20, 35, 60);
            this.lblSettings.Location = new System.Drawing.Point(30, 15);
            this.lblSettings.Name = "lblSettings";
            this.lblSettings.Size = new System.Drawing.Size(122, 37);
            this.lblSettings.TabIndex = 0;
            this.lblSettings.Text = "Settings";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(34, 60);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(234, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Manage your account and security settings";

            // panelContent
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(240, 244, 249);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(230, 105);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(25);
            this.panelContent.Size = new System.Drawing.Size(670, 508);
            this.panelContent.TabIndex = 0;
            this.panelContent.Controls.Add(this.panelAccountInfo);
            this.panelContent.Controls.Add(this.panelChangePassword);

            // panelAccountInfo
            this.panelAccountInfo.BackColor = System.Drawing.Color.White;
            this.panelAccountInfo.Location = new System.Drawing.Point(25, 25);
            this.panelAccountInfo.Name = "panelAccountInfo";
            this.panelAccountInfo.Size = new System.Drawing.Size(590, 185);
            this.panelAccountInfo.TabIndex = 0;
            this.panelAccountInfo.Controls.Add(this.lblAccountTitle);
            this.panelAccountInfo.Controls.Add(this.lblCustomerName);
            this.panelAccountInfo.Controls.Add(this.lblSSN);
            this.panelAccountInfo.Controls.Add(this.lblAccountNumber);
            this.panelAccountInfo.Controls.Add(this.lblAccountType);
            this.panelAccountInfo.Controls.Add(this.lblBranch);
            this.panelAccountInfo.Controls.Add(this.labelNameValue);
            this.panelAccountInfo.Controls.Add(this.labelSSNValue);
            this.panelAccountInfo.Controls.Add(this.labelAccountValue);
            this.panelAccountInfo.Controls.Add(this.labelAccountTypeValue);
            this.panelAccountInfo.Controls.Add(this.labelBranchValue);

            // lblAccountTitle
            this.lblAccountTitle.AutoSize = true;
            this.lblAccountTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblAccountTitle.ForeColor = System.Drawing.Color.FromArgb(20, 45, 78);
            this.lblAccountTitle.Location = new System.Drawing.Point(20, 15);
            this.lblAccountTitle.Name = "lblAccountTitle";
            this.lblAccountTitle.Size = new System.Drawing.Size(185, 25);
            this.lblAccountTitle.TabIndex = 0;
            this.lblAccountTitle.Text = "Account Information";

            // Account labels
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCustomerName.Location = new System.Drawing.Point(25, 65);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(105, 15);
            this.lblCustomerName.Text = "Customer Name:";

            this.lblSSN.AutoSize = true;
            this.lblSSN.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSSN.Location = new System.Drawing.Point(25, 95);
            this.lblSSN.Name = "lblSSN";
            this.lblSSN.Size = new System.Drawing.Size(75, 15);
            this.lblSSN.Text = "National ID:";

            this.lblAccountNumber.AutoSize = true;
            this.lblAccountNumber.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAccountNumber.Location = new System.Drawing.Point(310, 65);
            this.lblAccountNumber.Name = "lblAccountNumber";
            this.lblAccountNumber.Size = new System.Drawing.Size(110, 15);
            this.lblAccountNumber.Text = "Account Number:";

            this.lblAccountType.AutoSize = true;
            this.lblAccountType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAccountType.Location = new System.Drawing.Point(310, 95);
            this.lblAccountType.Name = "lblAccountType";
            this.lblAccountType.Size = new System.Drawing.Size(90, 15);
            this.lblAccountType.Text = "Account Type:";

            this.lblBranch.AutoSize = true;
            this.lblBranch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBranch.Location = new System.Drawing.Point(25, 135);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(50, 15);
            this.lblBranch.Text = "Branch:";

            // Account value labels
            this.labelNameValue.AutoSize = true;
            this.labelNameValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelNameValue.ForeColor = System.Drawing.Color.FromArgb(23, 105, 170);
            this.labelNameValue.Location = new System.Drawing.Point(145, 65);
            this.labelNameValue.Name = "labelNameValue";
            this.labelNameValue.Size = new System.Drawing.Size(20, 15);
            this.labelNameValue.Text = "...";

            this.labelSSNValue.AutoSize = true;
            this.labelSSNValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelSSNValue.ForeColor = System.Drawing.Color.FromArgb(23, 105, 170);
            this.labelSSNValue.Location = new System.Drawing.Point(145, 95);
            this.labelSSNValue.Name = "labelSSNValue";
            this.labelSSNValue.Size = new System.Drawing.Size(20, 15);
            this.labelSSNValue.Text = "...";

            this.labelAccountValue.AutoSize = true;
            this.labelAccountValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelAccountValue.ForeColor = System.Drawing.Color.FromArgb(23, 105, 170);
            this.labelAccountValue.Location = new System.Drawing.Point(430, 65);
            this.labelAccountValue.Name = "labelAccountValue";
            this.labelAccountValue.Size = new System.Drawing.Size(20, 15);
            this.labelAccountValue.Text = "...";

            this.labelAccountTypeValue.AutoSize = true;
            this.labelAccountTypeValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelAccountTypeValue.ForeColor = System.Drawing.Color.FromArgb(23, 105, 170);
            this.labelAccountTypeValue.Location = new System.Drawing.Point(430, 95);
            this.labelAccountTypeValue.Name = "labelAccountTypeValue";
            this.labelAccountTypeValue.Size = new System.Drawing.Size(20, 15);
            this.labelAccountTypeValue.Text = "...";

            this.labelBranchValue.AutoSize = true;
            this.labelBranchValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelBranchValue.ForeColor = System.Drawing.Color.FromArgb(23, 105, 170);
            this.labelBranchValue.Location = new System.Drawing.Point(145, 135);
            this.labelBranchValue.Name = "labelBranchValue";
            this.labelBranchValue.Size = new System.Drawing.Size(20, 15);
            this.labelBranchValue.Text = "...";

            // panelChangePassword
            this.panelChangePassword.BackColor = System.Drawing.Color.White;
            this.panelChangePassword.Location = new System.Drawing.Point(25, 230);
            this.panelChangePassword.Name = "panelChangePassword";
            this.panelChangePassword.Size = new System.Drawing.Size(590, 255);
            this.panelChangePassword.TabIndex = 1;
            this.panelChangePassword.Visible = false;
            this.panelChangePassword.Controls.Add(this.lblPasswordTitle);
            this.panelChangePassword.Controls.Add(this.lblCurrentPassword);
            this.panelChangePassword.Controls.Add(this.lblNewPassword);
            this.panelChangePassword.Controls.Add(this.lblConfirmPassword);
            this.panelChangePassword.Controls.Add(this.textCurrentPassword);
            this.panelChangePassword.Controls.Add(this.textNewPassword);
            this.panelChangePassword.Controls.Add(this.textConfirmPassword);
            this.panelChangePassword.Controls.Add(this.checkShowPassword);
            this.panelChangePassword.Controls.Add(this.btnUpdatePassword);

            this.lblPasswordTitle.AutoSize = true;
            this.lblPasswordTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblPasswordTitle.ForeColor = System.Drawing.Color.FromArgb(20, 45, 78);
            this.lblPasswordTitle.Location = new System.Drawing.Point(20, 12);
            this.lblPasswordTitle.Name = "lblPasswordTitle";
            this.lblPasswordTitle.Size = new System.Drawing.Size(180, 25);
            this.lblPasswordTitle.Text = "Change Password";

            this.lblCurrentPassword.AutoSize = true;
            this.lblCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCurrentPassword.Location = new System.Drawing.Point(25, 55);
            this.lblCurrentPassword.Name = "lblCurrentPassword";
            this.lblCurrentPassword.Size = new System.Drawing.Size(110, 15);
            this.lblCurrentPassword.Text = "Current Password:";

            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNewPassword.Location = new System.Drawing.Point(25, 100);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(90, 15);
            this.lblNewPassword.Text = "New Password:";

            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.Location = new System.Drawing.Point(25, 145);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(120, 15);
            this.lblConfirmPassword.Text = "Confirm Password:";

            this.textCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.textCurrentPassword.Location = new System.Drawing.Point(200, 52);
            this.textCurrentPassword.Name = "textCurrentPassword";
            this.textCurrentPassword.Size = new System.Drawing.Size(300, 25);
            this.textCurrentPassword.TabIndex = 2;
            this.textCurrentPassword.MaxLength = 50;
            this.textCurrentPassword.UseSystemPasswordChar = true;

            this.textNewPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.textNewPassword.Location = new System.Drawing.Point(200, 97);
            this.textNewPassword.Name = "textNewPassword";
            this.textNewPassword.Size = new System.Drawing.Size(300, 25);
            this.textNewPassword.TabIndex = 3;
            this.textNewPassword.MaxLength = 50;
            this.textNewPassword.UseSystemPasswordChar = true;

            this.textConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.textConfirmPassword.Location = new System.Drawing.Point(200, 142);
            this.textConfirmPassword.Name = "textConfirmPassword";
            this.textConfirmPassword.Size = new System.Drawing.Size(300, 25);
            this.textConfirmPassword.TabIndex = 4;
            this.textConfirmPassword.MaxLength = 50;
            this.textConfirmPassword.UseSystemPasswordChar = true;

            this.checkShowPassword.AutoSize = true;
            this.checkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkShowPassword.Location = new System.Drawing.Point(200, 175);
            this.checkShowPassword.Name = "checkShowPassword";
            this.checkShowPassword.Size = new System.Drawing.Size(108, 19);
            this.checkShowPassword.TabIndex = 5;
            this.checkShowPassword.Text = "Show Password";
            this.checkShowPassword.UseVisualStyleBackColor = true;
            this.checkShowPassword.CheckedChanged += new System.EventHandler(this.checkShowPassword_CheckedChanged);

            this.btnUpdatePassword.BackColor = System.Drawing.Color.FromArgb(20, 90, 150);
            this.btnUpdatePassword.FlatAppearance.BorderSize = 0;
            this.btnUpdatePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdatePassword.ForeColor = System.Drawing.Color.White;
            this.btnUpdatePassword.Location = new System.Drawing.Point(200, 205);
            this.btnUpdatePassword.Name = "btnUpdatePassword";
            this.btnUpdatePassword.Size = new System.Drawing.Size(180, 35);
            this.btnUpdatePassword.TabIndex = 6;
            this.btnUpdatePassword.Text = "Update Password";
            this.btnUpdatePassword.UseVisualStyleBackColor = false;
            this.btnUpdatePassword.Click += new System.EventHandler(this.buttonUpdate_Click);

            // Form6
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 249);
            this.ClientSize = new System.Drawing.Size(900, 613);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form6";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EL SHOROUK BANK - Settings";
            this.Load += new System.EventHandler(this.Form6_Load);

            this.panelSidebar.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelAccountInfo.ResumeLayout(false);
            this.panelAccountInfo.PerformLayout();
            this.panelChangePassword.ResumeLayout(false);
            this.panelChangePassword.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
