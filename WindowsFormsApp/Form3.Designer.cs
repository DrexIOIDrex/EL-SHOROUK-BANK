
namespace WindowsFormsApp
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label bankNameLabel;
        private System.Windows.Forms.Label LabelWelcome;

        private System.Windows.Forms.Panel balancePanel;
        private System.Windows.Forms.Label balanceTitleLabel;
        private System.Windows.Forms.Label labelBalanceValue;

        private System.Windows.Forms.Panel accountPanel;
        private System.Windows.Forms.Label accountTitleLabel;
        private System.Windows.Forms.Label labelAccountNumberValue;

        private System.Windows.Forms.Button buttonTransfer;
        private System.Windows.Forms.Button buttonTransactions;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button buttonDeposit;
        private System.Windows.Forms.Button buttonWithdraw;

        private System.Windows.Forms.Panel panelTransfer;
        private System.Windows.Forms.Label lblTransferTitle;
        private System.Windows.Forms.Label lblReceiverAccount;
        private System.Windows.Forms.Label lblTransferAmount;
        private System.Windows.Forms.Label lblTransferPassword;
        private System.Windows.Forms.TextBox textReceiverAccount;
        private System.Windows.Forms.TextBox textTransferAmount;
        private System.Windows.Forms.TextBox textTransferPassword;
        private System.Windows.Forms.CheckBox checkShowTransferPassword;
        private System.Windows.Forms.Button btnConfirmTransfer;
        private System.Windows.Forms.Button btnCancelTransfer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.headerPanel = new System.Windows.Forms.Panel();
            this.bankNameLabel = new System.Windows.Forms.Label();
            this.LabelWelcome = new System.Windows.Forms.Label();
            this.balancePanel = new System.Windows.Forms.Panel();
            this.balanceTitleLabel = new System.Windows.Forms.Label();
            this.labelBalanceValue = new System.Windows.Forms.Label();
            this.accountPanel = new System.Windows.Forms.Panel();
            this.accountTitleLabel = new System.Windows.Forms.Label();
            this.labelAccountNumberValue = new System.Windows.Forms.Label();
            this.buttonTransfer = new System.Windows.Forms.Button();
            this.buttonTransactions = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.buttonDeposit = new System.Windows.Forms.Button();
            this.buttonWithdraw = new System.Windows.Forms.Button();

            this.panelTransfer = new System.Windows.Forms.Panel();
            this.lblTransferTitle = new System.Windows.Forms.Label();
            this.lblReceiverAccount = new System.Windows.Forms.Label();
            this.lblTransferAmount = new System.Windows.Forms.Label();
            this.lblTransferPassword = new System.Windows.Forms.Label();
            this.textReceiverAccount = new System.Windows.Forms.TextBox();
            this.textTransferAmount = new System.Windows.Forms.TextBox();
            this.textTransferPassword = new System.Windows.Forms.TextBox();
            this.checkShowTransferPassword = new System.Windows.Forms.CheckBox();
            this.btnConfirmTransfer = new System.Windows.Forms.Button();
            this.btnCancelTransfer = new System.Windows.Forms.Button();

            this.headerPanel.SuspendLayout();
            this.balancePanel.SuspendLayout();
            this.accountPanel.SuspendLayout();
            this.panelTransfer.SuspendLayout();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(20, 45, 75);
            this.headerPanel.Controls.Add(this.bankNameLabel);
            this.headerPanel.Controls.Add(this.LabelWelcome);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(771, 104);

            // bankNameLabel
            this.bankNameLabel.AutoSize = true;
            this.bankNameLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.bankNameLabel.ForeColor = System.Drawing.Color.White;
            this.bankNameLabel.Location = new System.Drawing.Point(21, 13);
            this.bankNameLabel.Name = "bankNameLabel";
            this.bankNameLabel.Text = "EL SHOROUK BANK";

            // LabelWelcome
            this.LabelWelcome.AutoSize = true;
            this.LabelWelcome.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.LabelWelcome.ForeColor = System.Drawing.Color.White;
            this.LabelWelcome.Location = new System.Drawing.Point(24, 56);
            this.LabelWelcome.Name = "LabelWelcome";
            this.LabelWelcome.Text = "Welcome, Customer!";

            // balancePanel
            this.balancePanel.BackColor = System.Drawing.Color.White;
            this.balancePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.balancePanel.Controls.Add(this.balanceTitleLabel);
            this.balancePanel.Controls.Add(this.labelBalanceValue);
            this.balancePanel.Location = new System.Drawing.Point(34, 143);
            this.balancePanel.Name = "balancePanel";
            this.balancePanel.Size = new System.Drawing.Size(335, 117);

            // balanceTitleLabel
            this.balanceTitleLabel.AutoSize = true;
            this.balanceTitleLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.balanceTitleLabel.Location = new System.Drawing.Point(17, 17);
            this.balanceTitleLabel.Name = "balanceTitleLabel";
            this.balanceTitleLabel.Text = "TOTAL BALANCE";

            // labelBalanceValue
            this.labelBalanceValue.AutoSize = true;
            this.labelBalanceValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelBalanceValue.ForeColor = System.Drawing.Color.FromArgb(20, 45, 75);
            this.labelBalanceValue.Location = new System.Drawing.Point(17, 56);
            this.labelBalanceValue.Name = "labelBalanceValue";
            this.labelBalanceValue.Text = "Loading...";

            // accountPanel
            this.accountPanel.BackColor = System.Drawing.Color.White;
            this.accountPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.accountPanel.Controls.Add(this.accountTitleLabel);
            this.accountPanel.Controls.Add(this.labelAccountNumberValue);
            this.accountPanel.Location = new System.Drawing.Point(403, 143);
            this.accountPanel.Name = "accountPanel";
            this.accountPanel.Size = new System.Drawing.Size(335, 117);

            // accountTitleLabel
            this.accountTitleLabel.AutoSize = true;
            this.accountTitleLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.accountTitleLabel.Location = new System.Drawing.Point(17, 17);
            this.accountTitleLabel.Name = "accountTitleLabel";
            this.accountTitleLabel.Text = "ACCOUNT NUMBER";

            // labelAccountNumberValue
            this.labelAccountNumberValue.AutoSize = true;
            this.labelAccountNumberValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.labelAccountNumberValue.ForeColor = System.Drawing.Color.FromArgb(20, 45, 75);
            this.labelAccountNumberValue.Location = new System.Drawing.Point(17, 56);
            this.labelAccountNumberValue.Name = "labelAccountNumberValue";
            this.labelAccountNumberValue.Text = "Loading...";

            // buttonTransfer
            this.buttonTransfer.BackColor = System.Drawing.Color.FromArgb(20, 45, 75);
            this.buttonTransfer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTransfer.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.buttonTransfer.ForeColor = System.Drawing.Color.White;
            this.buttonTransfer.Location = new System.Drawing.Point(34, 312);
            this.buttonTransfer.Name = "buttonTransfer";
            this.buttonTransfer.Size = new System.Drawing.Size(154, 43);
            this.buttonTransfer.Text = "Transfer Money";
            this.buttonTransfer.UseVisualStyleBackColor = false;
            this.buttonTransfer.Click += new System.EventHandler(this.buttonTransfer_Click);

            // buttonTransactions
            this.buttonTransactions.BackColor = System.Drawing.Color.FromArgb(20, 45, 75);
            this.buttonTransactions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTransactions.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.buttonTransactions.ForeColor = System.Drawing.Color.White;
            this.buttonTransactions.Location = new System.Drawing.Point(214, 312);
            this.buttonTransactions.Name = "buttonTransactions";
            this.buttonTransactions.Size = new System.Drawing.Size(154, 43);
            this.buttonTransactions.Text = "Transaction History";
            this.buttonTransactions.UseVisualStyleBackColor = false;
            this.buttonTransactions.Click += new System.EventHandler(this.button3_Click);

            // button6
            this.button6.BackColor = System.Drawing.Color.Gray;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.button6.ForeColor = System.Drawing.Color.White;
            this.button6.Location = new System.Drawing.Point(403, 312);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(154, 43);
            this.button6.Text = "Settings";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.settingsButton_Click);

            // button5
            this.button5.BackColor = System.Drawing.Color.Firebrick;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.button5.ForeColor = System.Drawing.Color.White;
            this.button5.Location = new System.Drawing.Point(574, 312);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(137, 43);
            this.button5.Text = "Logout";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);

            // buttonDeposit
            this.buttonDeposit.BackColor = System.Drawing.Color.FromArgb(25, 85, 150);
            this.buttonDeposit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDeposit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.buttonDeposit.ForeColor = System.Drawing.Color.White;
            this.buttonDeposit.Location = new System.Drawing.Point(214, 390);
            this.buttonDeposit.Name = "buttonDeposit";
            this.buttonDeposit.Size = new System.Drawing.Size(154, 43);
            this.buttonDeposit.Text = "Deposit";
            this.buttonDeposit.UseVisualStyleBackColor = false;
            this.buttonDeposit.Click += new System.EventHandler(this.buttonDeposit_Click);

            // buttonWithdraw
            this.buttonWithdraw.BackColor = System.Drawing.Color.FromArgb(20, 45, 75);
            this.buttonWithdraw.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonWithdraw.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.buttonWithdraw.ForeColor = System.Drawing.Color.White;
            this.buttonWithdraw.Location = new System.Drawing.Point(403, 390);
            this.buttonWithdraw.Name = "buttonWithdraw";
            this.buttonWithdraw.Size = new System.Drawing.Size(154, 43);
            this.buttonWithdraw.Text = "Withdraw";
            this.buttonWithdraw.UseVisualStyleBackColor = false;
            this.buttonWithdraw.Click += new System.EventHandler(this.buttonWithdraw_Click);

            // panelTransfer
            this.panelTransfer.BackColor = System.Drawing.Color.White;
            this.panelTransfer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTransfer.Controls.Add(this.lblTransferTitle);
            this.panelTransfer.Controls.Add(this.lblReceiverAccount);
            this.panelTransfer.Controls.Add(this.textReceiverAccount);
            this.panelTransfer.Controls.Add(this.lblTransferAmount);
            this.panelTransfer.Controls.Add(this.textTransferAmount);
            this.panelTransfer.Controls.Add(this.lblTransferPassword);
            this.panelTransfer.Controls.Add(this.textTransferPassword);
            this.panelTransfer.Controls.Add(this.checkShowTransferPassword);
            this.panelTransfer.Controls.Add(this.btnConfirmTransfer);
            this.panelTransfer.Controls.Add(this.btnCancelTransfer);
            this.panelTransfer.Location = new System.Drawing.Point(175, 120);
            this.panelTransfer.Name = "panelTransfer";
            this.panelTransfer.Size = new System.Drawing.Size(420, 330);
            this.panelTransfer.Visible = false;

            // lblTransferTitle
            this.lblTransferTitle.AutoSize = true;
            this.lblTransferTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTransferTitle.ForeColor = System.Drawing.Color.FromArgb(20, 45, 75);
            this.lblTransferTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTransferTitle.Name = "lblTransferTitle";
            this.lblTransferTitle.Text = "Transfer Money";

            // lblReceiverAccount
            this.lblReceiverAccount.AutoSize = true;
            this.lblReceiverAccount.Location = new System.Drawing.Point(25, 65);
            this.lblReceiverAccount.Name = "lblReceiverAccount";
            this.lblReceiverAccount.Text = "Receiver Account Number";

            // textReceiverAccount
            this.textReceiverAccount.Location = new System.Drawing.Point(25, 88);
            this.textReceiverAccount.Name = "textReceiverAccount";
            this.textReceiverAccount.Size = new System.Drawing.Size(350, 23);

            // lblTransferAmount
            this.lblTransferAmount.AutoSize = true;
            this.lblTransferAmount.Location = new System.Drawing.Point(25, 125);
            this.lblTransferAmount.Name = "lblTransferAmount";
            this.lblTransferAmount.Text = "Amount (EGP)";

            // textTransferAmount
            this.textTransferAmount.Location = new System.Drawing.Point(25, 148);
            this.textTransferAmount.Name = "textTransferAmount";
            this.textTransferAmount.Size = new System.Drawing.Size(350, 23);

            // lblTransferPassword
            this.lblTransferPassword.AutoSize = true;
            this.lblTransferPassword.Location = new System.Drawing.Point(25, 185);
            this.lblTransferPassword.Name = "lblTransferPassword";
            this.lblTransferPassword.Text = "Current Account Password";

            // textTransferPassword
            this.textTransferPassword.Location = new System.Drawing.Point(25, 208);
            this.textTransferPassword.Name = "textTransferPassword";
            this.textTransferPassword.Size = new System.Drawing.Size(350, 23);
            this.textTransferPassword.UseSystemPasswordChar = true;

            // checkShowTransferPassword
            this.checkShowTransferPassword.AutoSize = true;
            this.checkShowTransferPassword.Location = new System.Drawing.Point(25, 238);
            this.checkShowTransferPassword.Name = "checkShowTransferPassword";
            this.checkShowTransferPassword.Text = "Show Password";
            this.checkShowTransferPassword.CheckedChanged += new System.EventHandler(this.checkShowTransferPassword_CheckedChanged);

            // btnConfirmTransfer
            this.btnConfirmTransfer.BackColor = System.Drawing.Color.FromArgb(20, 45, 75);
            this.btnConfirmTransfer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmTransfer.ForeColor = System.Drawing.Color.White;
            this.btnConfirmTransfer.Location = new System.Drawing.Point(115, 275);
            this.btnConfirmTransfer.Name = "btnConfirmTransfer";
            this.btnConfirmTransfer.Size = new System.Drawing.Size(130, 35);
            this.btnConfirmTransfer.Text = "Confirm Transfer";
            this.btnConfirmTransfer.UseVisualStyleBackColor = false;
            this.btnConfirmTransfer.Click += new System.EventHandler(this.btnConfirmTransfer_Click);

            // btnCancelTransfer
            this.btnCancelTransfer.Location = new System.Drawing.Point(260, 275);
            this.btnCancelTransfer.Name = "btnCancelTransfer";
            this.btnCancelTransfer.Size = new System.Drawing.Size(100, 35);
            this.btnCancelTransfer.Text = "Cancel";
            this.btnCancelTransfer.Click += new System.EventHandler(this.btnCancelTransfer_Click);

            // Form3
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(771, 520);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.balancePanel);
            this.Controls.Add(this.accountPanel);
            this.Controls.Add(this.buttonTransfer);
            this.Controls.Add(this.buttonTransactions);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.buttonDeposit);
            this.Controls.Add(this.buttonWithdraw);
            this.Controls.Add(this.panelTransfer);
            this.MinimumSize = new System.Drawing.Size(602, 439);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EL SHOROUK BANK - Customer Dashboard";
            this.Load += new System.EventHandler(this.Form3_Load);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.balancePanel.ResumeLayout(false);
            this.balancePanel.PerformLayout();
            this.accountPanel.ResumeLayout(false);
            this.accountPanel.PerformLayout();
            this.panelTransfer.ResumeLayout(false);
            this.panelTransfer.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
