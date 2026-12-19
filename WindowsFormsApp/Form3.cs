
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public partial class Form3 : Form
    {
        private readonly string customerSSN;
        private int currentAccountNumber;
        private int currentBranchNumber;

        private static readonly string sql =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=BANK;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public Form3() : this("Customer", string.Empty, 0, 0)
        {
        }

        public Form3(
            string customerName,
            string ssn,
            int accountNumber,
            int branchNumber)
        {
            InitializeComponent();

            customerSSN = (ssn ?? string.Empty).Trim();
            currentAccountNumber = accountNumber;
            currentBranchNumber = branchNumber;

            LabelWelcome.Text =
                "Welcome, " + (customerName ?? "Customer") + "!";

            panelTransfer.Visible = false;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            LoadAccountInformation();
        }

        private void LoadAccountInformation()
        {
            if (string.IsNullOrWhiteSpace(customerSSN) ||
                currentAccountNumber == 0 ||
                currentBranchNumber == 0)
            {
                ShowUnavailableAccount();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(sql))
                using (SqlCommand command = new SqlCommand(
                    @"SELECT ISNULL(Balance, 0)
                      FROM dbo.Account
                      WHERE Customer_SSN = @SSN
                      AND AccountNumber = @AccountNumber
                      AND Branch_Number = @BranchNumber;",
                    connection))
                {
                    command.Parameters.Add("@SSN", SqlDbType.VarChar, 20)
                        .Value = customerSSN;

                    command.Parameters.Add("@AccountNumber", SqlDbType.Int)
                        .Value = currentAccountNumber;

                    command.Parameters.Add("@BranchNumber", SqlDbType.Int)
                        .Value = currentBranchNumber;

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        ShowUnavailableAccount();
                        return;
                    }

                    decimal balance = Convert.ToDecimal(result);

                    labelAccountNumberValue.Text =
                        currentAccountNumber.ToString();

                    labelBalanceValue.Text =
                        balance.ToString("N2", CultureInfo.CurrentCulture)
                        + " EGP";
                }
            }
            catch (Exception ex)
            {
                ShowUnavailableAccount();

                MessageBox.Show(
                    "Unable to load account information.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ShowUnavailableAccount()
        {
            labelAccountNumberValue.Text = "Unavailable";
            labelBalanceValue.Text = "Unavailable";
        }

        private bool LoadSelectedAccount(
            int accountNumber,
            int branchNumber)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(sql))
                using (SqlCommand command = new SqlCommand(
                    @"SELECT ISNULL(Balance, 0)
                      FROM dbo.Account
                      WHERE AccountNumber = @AccountNumber
                      AND Branch_Number = @BranchNumber
                      AND Customer_SSN = @SSN;",
                    connection))
                {
                    command.Parameters.Add("@AccountNumber", SqlDbType.Int)
                        .Value = accountNumber;

                    command.Parameters.Add("@BranchNumber", SqlDbType.Int)
                        .Value = branchNumber;

                    command.Parameters.Add("@SSN", SqlDbType.VarChar, 20)
                        .Value = customerSSN;

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        MessageBox.Show(
                            "The selected account could not be found.",
                            "Account Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return false;
                    }

                    decimal balance = Convert.ToDecimal(result);

                    currentAccountNumber = accountNumber;
                    currentBranchNumber = branchNumber;

                    labelAccountNumberValue.Text =
                        accountNumber.ToString();

                    labelBalanceValue.Text =
                        balance.ToString("N2", CultureInfo.CurrentCulture)
                        + " EGP";

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load the selected account.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        private void settingsButton_Click(object sender, EventArgs e)
        {
            using (Form6 settingsForm = new Form6(
                customerSSN,
                currentAccountNumber,
                currentBranchNumber))
            {
                settingsForm.ShowDialog(this);

                currentAccountNumber =
                    settingsForm.SelectedAccountNumber;

                currentBranchNumber =
                    settingsForm.SelectedBranchNumber;
            }

            LoadAccountInformation();
        }

        private void buttonTransfer_Click(object sender, EventArgs e)
        {
            if (currentAccountNumber == 0 ||
                currentBranchNumber == 0)
            {
                MessageBox.Show(
                    "There is no current account.",
                    "Transfer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            panelTransfer.Visible = true;
            panelTransfer.BringToFront();

            textReceiverAccount.Clear();
            textTransferAmount.Clear();
            textTransferPassword.Clear();

            checkShowTransferPassword.Checked = false;

            textReceiverAccount.Focus();
        }

        private void btnConfirmTransfer_Click(object sender, EventArgs e)
        {
            int receiverAccountNumber;
            decimal amount;

            if (!int.TryParse(
                textReceiverAccount.Text,
                out receiverAccountNumber) ||
                receiverAccountNumber <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid account number.",
                    "Invalid Account",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!decimal.TryParse(
                textTransferAmount.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out amount) || amount <= 0)
            {
                MessageBox.Show(
                    "The transfer amount must be greater than zero.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (amount != decimal.Round(amount, 2))
            {
                MessageBox.Show(
                    "The amount cannot have more than two decimal places.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(textTransferPassword.Text))
            {
                MessageBox.Show(
                    "Please enter your current account password.",
                    "Password Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            TransferMoney(
                receiverAccountNumber,
                amount,
                textTransferPassword.Text);
        }

        private void checkShowTransferPassword_CheckedChanged(object sender, EventArgs e)
        {
            textTransferPassword.UseSystemPasswordChar =
                !checkShowTransferPassword.Checked;
        }

        private void btnCancelTransfer_Click(object sender, EventArgs e)
        {
            panelTransfer.Visible = false;

            textReceiverAccount.Clear();
            textTransferAmount.Clear();
            textTransferPassword.Clear();

            checkShowTransferPassword.Checked = false;
        }

        private void TransferMoney(
            int receiverAccountNumber,
            decimal amount,
            string password)
        {
            if (amount <= 0 ||
                amount != decimal.Round(amount, 2))
                return;

            if (currentAccountNumber == 0 ||
                currentBranchNumber == 0)
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(sql))
                {
                    connection.Open();

                    using (SqlTransaction transaction =
                        connection.BeginTransaction())
                    {
                        try
                        {
                            string storedPassword = null;

                            using (SqlCommand command = new SqlCommand(
                                @"SELECT PasswordValue
                                  FROM dbo.[Password]
                                  WHERE AccountNumber = @AccountNumber
                                  AND Branch_Number = @BranchNumber;",
                                connection,
                                transaction))
                            {
                                command.Parameters.Add(
                                    "@AccountNumber", SqlDbType.Int)
                                    .Value = currentAccountNumber;

                                command.Parameters.Add(
                                    "@BranchNumber", SqlDbType.Int)
                                    .Value = currentBranchNumber;

                                object result = command.ExecuteScalar();

                                if (result != null && result != DBNull.Value)
                                    storedPassword = result.ToString();
                            }

                            if (storedPassword == null ||
                                storedPassword != password)
                            {
                                transaction.Rollback();

                                MessageBox.Show(
                                    "Incorrect password.",
                                    "Transfer Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                return;
                            }

                            int receiverCount;
                            int receiverBranchNumber = 0;

                            using (SqlCommand command = new SqlCommand(
                                @"SELECT COUNT(*), MIN(Branch_Number)
                                  FROM dbo.Account
                                  WHERE AccountNumber = @AccountNumber;",
                                connection,
                                transaction))
                            {
                                command.Parameters.Add(
                                    "@AccountNumber", SqlDbType.Int)
                                    .Value = receiverAccountNumber;

                                using (SqlDataReader reader =
                                    command.ExecuteReader())
                                {
                                    reader.Read();

                                    receiverCount =
                                        Convert.ToInt32(reader[0]);

                                    if (receiverCount == 1)
                                    {
                                        receiverBranchNumber =
                                            Convert.ToInt32(reader[1]);
                                    }
                                }
                            }

                            if (receiverCount == 0)
                            {
                                transaction.Rollback();

                                MessageBox.Show(
                                    "The receiver account does not exist.",
                                    "Transfer Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                return;
                            }

                            if (receiverCount > 1)
                            {
                                transaction.Rollback();

                                MessageBox.Show(
                                    "This account number exists in more than one branch.",
                                    "Transfer Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                return;
                            }

                            if (receiverAccountNumber == currentAccountNumber &&
                                receiverBranchNumber == currentBranchNumber)
                            {
                                transaction.Rollback();

                                MessageBox.Show(
                                    "You cannot transfer money to the same account.",
                                    "Transfer Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                return;
                            }

                            using (SqlCommand command = new SqlCommand(
                                @"UPDATE dbo.Account
                                  SET Balance = Balance - @Amount
                                  WHERE AccountNumber = @SenderAccount
                                  AND Branch_Number = @SenderBranch
                                  AND Customer_SSN = @SSN
                                  AND Balance >= @Amount;",
                                connection,
                                transaction))
                            {
                                SqlParameter amountParameter =
                                    command.Parameters.Add(
                                        "@Amount", SqlDbType.Decimal);

                                amountParameter.Precision = 15;
                                amountParameter.Scale = 2;
                                amountParameter.Value = amount;

                                command.Parameters.Add(
                                    "@SenderAccount", SqlDbType.Int)
                                    .Value = currentAccountNumber;

                                command.Parameters.Add(
                                    "@SenderBranch", SqlDbType.Int)
                                    .Value = currentBranchNumber;

                                command.Parameters.Add(
                                    "@SSN", SqlDbType.VarChar, 20)
                                    .Value = customerSSN;

                                int rows = command.ExecuteNonQuery();

                                if (rows != 1)
                                {
                                    transaction.Rollback();

                                    MessageBox.Show(
                                        "Insufficient balance or sender account not found.",
                                        "Transfer Failed",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);

                                    return;
                                }
                            }

                            using (SqlCommand command = new SqlCommand(
                                @"UPDATE dbo.Account
                                  SET Balance = Balance + @Amount
                                  WHERE AccountNumber = @ReceiverAccount
                                  AND Branch_Number = @ReceiverBranch;",
                                connection,
                                transaction))
                            {
                                SqlParameter amountParameter =
                                    command.Parameters.Add(
                                        "@Amount", SqlDbType.Decimal);

                                amountParameter.Precision = 15;
                                amountParameter.Scale = 2;
                                amountParameter.Value = amount;

                                command.Parameters.Add(
                                    "@ReceiverAccount", SqlDbType.Int)
                                    .Value = receiverAccountNumber;

                                command.Parameters.Add(
                                    "@ReceiverBranch", SqlDbType.Int)
                                    .Value = receiverBranchNumber;

                                int rows = command.ExecuteNonQuery();

                                if (rows != 1)
                                    throw new Exception(
                                        "Unable to update the receiver account.");
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            try
                            {
                                transaction.Rollback();
                            }
                            catch
                            {
                            }

                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    "Transfer completed successfully.",
                    "Transfer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                panelTransfer.Visible = false;

                textReceiverAccount.Clear();
                textTransferAmount.Clear();
                textTransferPassword.Clear();

                checkShowTransferPassword.Checked = false;

                LoadSelectedAccount(
                    currentAccountNumber,
                    currentBranchNumber);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to complete the transfer.\n" + ex.Message,
                    "Transfer Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonDeposit_Click(object sender, EventArgs e)
        {
            using (Form4 depositForm = new Form4(
                customerSSN,
                currentAccountNumber,
                currentBranchNumber))
            {
                depositForm.ShowDialog(this);
            }

            LoadSelectedAccount(
                currentAccountNumber,
                currentBranchNumber);
        }

        private void buttonWithdraw_Click(object sender, EventArgs e)
        {
            using (Form5 withdrawForm = new Form5(
                customerSSN,
                currentAccountNumber,
                currentBranchNumber))
            {
                withdrawForm.ShowDialog(this);
            }

            LoadSelectedAccount(
                currentAccountNumber,
                currentBranchNumber);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            Form1 loginForm = new Form1();

            Hide();

            loginForm.FormClosed += (s, args) => Close();

            loginForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Transaction history will be available soon.",
                "Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
