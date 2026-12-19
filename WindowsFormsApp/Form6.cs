
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public partial class Form6 : Form
    {
        private readonly string customerSSN;
        private int accountNumber;
        private int branchNumber;

        public int SelectedAccountNumber
        {
            get { return accountNumber; }
        }

        public int SelectedBranchNumber
        {
            get { return branchNumber; }
        }

        private static readonly string sql =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=BANK;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public Form6(string ssn, int currentAccountNumber, int currentBranchNumber)
        {
            InitializeComponent();

            customerSSN = (ssn ?? "").Trim();
            accountNumber = currentAccountNumber;
            branchNumber = currentBranchNumber;

            panelAccountInfo.Visible = true;
            panelChangePassword.Visible = false;

            LoadAccountInformation();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
        }

        private void LoadAccountInformation()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(sql))
                using (SqlCommand command = new SqlCommand(
                    @"SELECT c.Name, c.SSN, a.AccountNumber, a.AccountType,
                             b.Name AS BranchName
                      FROM dbo.Customer c
                      INNER JOIN dbo.Account a ON c.SSN = a.Customer_SSN
                      LEFT JOIN dbo.Branch b ON a.Branch_Number = b.Number
                      WHERE c.SSN = @SSN
                      AND a.AccountNumber = @AccountNumber
                      AND a.Branch_Number = @BranchNumber;",
                    connection))
                {
                    command.Parameters.Add("@SSN", SqlDbType.VarChar, 20).Value = customerSSN;
                    command.Parameters.Add("@AccountNumber", SqlDbType.Int).Value = accountNumber;
                    command.Parameters.Add("@BranchNumber", SqlDbType.Int).Value = branchNumber;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            labelNameValue.Text = reader["Name"].ToString();
                            labelSSNValue.Text = reader["SSN"].ToString();
                            labelAccountValue.Text = reader["AccountNumber"].ToString();
                            labelAccountTypeValue.Text = reader["AccountType"].ToString();
                            labelBranchValue.Text = reader["BranchName"] == DBNull.Value
                                ? "Unavailable"
                                : reader["BranchName"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("Account information was not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load account information.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnChangeAccount_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable accounts = new DataTable();

                using (SqlConnection connection = new SqlConnection(sql))
                using (SqlCommand command = new SqlCommand(
                    @"SELECT AccountNumber, Branch_Number, AccountType
                      FROM dbo.Account
                      WHERE Customer_SSN = @SSN;",
                    connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.Add("@SSN", SqlDbType.VarChar, 20).Value = customerSSN;
                    adapter.Fill(accounts);
                }

                if (accounts.Rows.Count == 0)
                {
                    MessageBox.Show("No accounts found.");
                    return;
                }

                using (Form selectionForm = new Form())
                using (ComboBox comboAccounts = new ComboBox())
                using (Button selectButton = new Button())
                {
                    selectionForm.Text = "Change Account";
                    selectionForm.Size = new System.Drawing.Size(350, 180);
                    selectionForm.StartPosition = FormStartPosition.CenterParent;
                    selectionForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                    selectionForm.MaximizeBox = false;

                    comboAccounts.DropDownStyle = ComboBoxStyle.DropDownList;
                    comboAccounts.Location = new System.Drawing.Point(25, 25);
                    comboAccounts.Size = new System.Drawing.Size(280, 30);
                    comboAccounts.DataSource = accounts;
                    comboAccounts.DisplayMember = "AccountNumber";
                    comboAccounts.ValueMember = "AccountNumber";

                    selectButton.Text = "Select Account";
                    selectButton.Location = new System.Drawing.Point(100, 75);
                    selectButton.Size = new System.Drawing.Size(140, 35);

                    selectButton.Click += (s, args) =>
                    {
                        selectionForm.DialogResult = DialogResult.OK;
                        selectionForm.Close();
                    };

                    selectionForm.Controls.Add(comboAccounts);
                    selectionForm.Controls.Add(selectButton);

                    if (selectionForm.ShowDialog(this) == DialogResult.OK)
                    {
                        DataRow selected = ((DataRowView)comboAccounts.SelectedItem).Row;

                        accountNumber = Convert.ToInt32(selected["AccountNumber"]);
                        branchNumber = Convert.ToInt32(selected["Branch_Number"]);

                        LoadAccountInformation();

                        textCurrentPassword.Clear();
                        textNewPassword.Clear();
                        textConfirmPassword.Clear();

                        MessageBox.Show(
                            "Account changed successfully.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to change account.\n" + ex.Message,
                    "Account Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            string oldPassword = textCurrentPassword.Text;
            string newPassword = textNewPassword.Text;
            string confirmPassword = textConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(oldPassword) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please fill in all password fields.");
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("The new passwords do not match.");
                return;
            }

            if (oldPassword == newPassword)
            {
                MessageBox.Show("The new password must be different.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(sql))
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            string storedPassword = null;

                            using (SqlCommand command = new SqlCommand(
                                @"SELECT PasswordValue
                                  FROM dbo.[Password]
                                  WHERE AccountNumber = @AccountNumber
                                  AND Branch_Number = @BranchNumber;",
                                connection, transaction))
                            {
                                command.Parameters.Add("@AccountNumber", SqlDbType.Int).Value = accountNumber;
                                command.Parameters.Add("@BranchNumber", SqlDbType.Int).Value = branchNumber;

                                object result = command.ExecuteScalar();

                                if (result != null && result != DBNull.Value)
                                    storedPassword = result.ToString();
                            }

                            if (storedPassword == null)
                                throw new Exception("Password record not found.");

                            if (storedPassword != oldPassword)
                                throw new Exception("Current password is incorrect.");

                            using (SqlCommand command = new SqlCommand(
                                @"UPDATE dbo.[Password]
                                  SET PasswordValue = @NewPassword
                                  WHERE AccountNumber = @AccountNumber
                                  AND Branch_Number = @BranchNumber;",
                                connection, transaction))
                            {
                                command.Parameters.Add("@NewPassword", SqlDbType.VarChar, 50).Value = newPassword;
                                command.Parameters.Add("@AccountNumber", SqlDbType.Int).Value = accountNumber;
                                command.Parameters.Add("@BranchNumber", SqlDbType.Int).Value = branchNumber;

                                if (command.ExecuteNonQuery() != 1)
                                    throw new Exception("The password could not be updated.");
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            try { transaction.Rollback(); }
                            catch { }

                            throw;
                        }
                    }
                }

                textCurrentPassword.Clear();
                textNewPassword.Clear();
                textConfirmPassword.Clear();

                MessageBox.Show(
                    "Password changed successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Password Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnAccountInfo_Click(object sender, EventArgs e)
        {
            panelAccountInfo.Visible = true;
            panelChangePassword.Visible = false;
            LoadAccountInformation();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            panelAccountInfo.Visible = false;
            panelChangePassword.Visible = true;
            panelChangePassword.BringToFront();
        }

        private void checkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool hide = !checkShowPassword.Checked;

            textCurrentPassword.UseSystemPasswordChar = hide;
            textNewPassword.UseSystemPasswordChar = hide;
            textConfirmPassword.UseSystemPasswordChar = hide;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
