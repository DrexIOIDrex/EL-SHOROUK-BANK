using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public partial class Form5 : Form
    {
        private readonly string customerSSN;
        private readonly int currentAccountNumber;
        private readonly int currentBranchNumber;

        private static readonly string sql =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=BANK;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public Form5(string ssn, int accountNumber, int branchNumber)
        {
            InitializeComponent();

            customerSSN = ssn;
            currentAccountNumber = accountNumber;
            currentBranchNumber = branchNumber;
        }

        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(customerSSN) ||
                currentAccountNumber <= 0 ||
                currentBranchNumber <= 0)
                return;

            try
            {
                decimal balance = GetBalance();

                lblBalance.Text =
                    "Current Balance: " + balance.ToString("N2") + " EGP";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Account Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private decimal GetBalance()
        {
            using (SqlConnection con = new SqlConnection(sql))
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT ISNULL(Balance, 0)
                  FROM dbo.Account
                  WHERE AccountNumber = @AccountNumber
                  AND Branch_Number = @BranchNumber
                  AND Customer_SSN = @SSN;",
                con))
            {
                cmd.Parameters.Add("@AccountNumber", SqlDbType.Int)
                    .Value = currentAccountNumber;

                cmd.Parameters.Add("@BranchNumber", SqlDbType.Int)
                    .Value = currentBranchNumber;

                cmd.Parameters.Add("@SSN", SqlDbType.VarChar, 14)
                    .Value = customerSSN;

                con.Open();

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    throw new Exception("Account not found.");

                return Convert.ToDecimal(result);
            }
        }

        private bool VerifyAccountPassword(string password)
        {
            using (SqlConnection con = new SqlConnection(sql))
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT PasswordValue
                  FROM dbo.[Password]
                  WHERE AccountNumber = @AccountNumber
                  AND Branch_Number = @BranchNumber;",
                con))
            {
                cmd.Parameters.Add("@AccountNumber", SqlDbType.Int)
                    .Value = currentAccountNumber;

                cmd.Parameters.Add("@BranchNumber", SqlDbType.Int)
                    .Value = currentBranchNumber;

                con.Open();

                object result = cmd.ExecuteScalar();

                return result != null &&
                       result != DBNull.Value &&
                       result.ToString() == password;
            }
        }

        private decimal WithdrawMoney(decimal amount)
        {
            using (SqlConnection con = new SqlConnection(sql))
            {
                con.Open();

                using (SqlTransaction transaction =
                    con.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        string updateQuery = @"
                            UPDATE dbo.Account
                            SET Balance = ISNULL(Balance, 0) - @Amount
                            WHERE AccountNumber = @AccountNumber
                            AND Branch_Number = @BranchNumber
                            AND Customer_SSN = @SSN
                            AND ISNULL(Balance, 0) >= @Amount;";

                        using (SqlCommand cmd =
                            new SqlCommand(updateQuery, con, transaction))
                        {
                            SqlParameter amountParameter =
                                cmd.Parameters.Add("@Amount", SqlDbType.Decimal);

                            amountParameter.Precision = 15;
                            amountParameter.Scale = 2;
                            amountParameter.Value = amount;

                            cmd.Parameters.Add("@AccountNumber", SqlDbType.Int)
                                .Value = currentAccountNumber;

                            cmd.Parameters.Add("@BranchNumber", SqlDbType.Int)
                                .Value = currentBranchNumber;

                            cmd.Parameters.Add("@SSN", SqlDbType.VarChar, 14)
                                .Value = customerSSN;

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                throw new Exception(
                                    "Insufficient balance or account not found.");
                            }
                        }

                        decimal newBalance;

                        using (SqlCommand cmd = new SqlCommand(
                            @"SELECT Balance
                              FROM dbo.Account
                              WHERE AccountNumber = @AccountNumber
                              AND Branch_Number = @BranchNumber
                              AND Customer_SSN = @SSN;",
                            con,
                            transaction))
                        {
                            cmd.Parameters.Add("@AccountNumber", SqlDbType.Int)
                                .Value = currentAccountNumber;

                            cmd.Parameters.Add("@BranchNumber", SqlDbType.Int)
                                .Value = currentBranchNumber;

                            cmd.Parameters.Add("@SSN", SqlDbType.VarChar, 14)
                                .Value = customerSSN;

                            newBalance = Convert.ToDecimal(
                                cmd.ExecuteScalar());
                        }

                        transaction.Commit();

                        return newBalance;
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
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            decimal amount;

            if (!decimal.TryParse(txtAmount.Text, out amount) ||
                amount <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid amount.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAmount.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show(
                    "Please enter your password.",
                    "Password Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Focus();
                return;
            }

            try
            {
                if (!VerifyAccountPassword(txtPassword.Text))
                {
                    MessageBox.Show(
                        "Incorrect password.",
                        "Authentication Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                decimal newBalance = WithdrawMoney(amount);

                lblBalance.Text =
                    "Current Balance: " + newBalance.ToString("N2") + " EGP";

                MessageBox.Show(
                    "Withdrawal completed successfully!\n" +
                    "Withdrawn Amount: " + amount.ToString("N2") + " EGP\n" +
                    "Remaining Balance: " + newBalance.ToString("N2") + " EGP",
                    "Withdraw Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtAmount.Clear();
                txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Withdrawal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
