using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public partial class Form1 : Form
    {
        private static readonly string sql =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=BANK;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
            textPassword.UseSystemPasswordChar = true;
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            Form2 registerForm = new Form2();

            Hide();

            registerForm.FormClosed += (s, args) => Close();

            registerForm.Show();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string name = textUsername.Text.Trim();
            string password = textPassword.Text;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            LoginCustomer(name, password);
        }

        private void LoginCustomer(string name, string password)
        {
            try
            {
                bool hasAccounts = false;
                bool accountFound = false;

                string fullName = "";
                string customerSSN = "";
                int accountNumber = 0;
                int branchNumber = 0;

                using (SqlConnection connection = new SqlConnection(sql))
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            Customer.Name,
                            Customer.SSN,
                            Account.AccountNumber,
                            Account.Branch_Number,
                            dbo.[Password].PasswordValue
                        FROM dbo.Customer
                        INNER JOIN dbo.Account
                            ON Customer.SSN = Account.Customer_SSN
                        INNER JOIN dbo.[Password]
                            ON Account.AccountNumber = dbo.[Password].AccountNumber
                            AND Account.Branch_Number = dbo.[Password].Branch_Number
                        WHERE Customer.Name = @Name";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@Name",
                            SqlDbType.VarChar,
                            100).Value = name;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                hasAccounts = true;

                                string storedPassword =
                                    reader["PasswordValue"].ToString();

                                if (storedPassword == password)
                                {
                                    fullName = reader["Name"].ToString();
                                    customerSSN = reader["SSN"].ToString();

                                    accountNumber = Convert.ToInt32(
                                        reader["AccountNumber"]);

                                    branchNumber = Convert.ToInt32(
                                        reader["Branch_Number"]);

                                    accountFound = true;
                                    break;
                                }
                            }
                        }
                    }
                }

                if (!hasAccounts)
                {
                    MessageBox.Show(
                        "No accounts found for this username.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (!accountFound)
                {
                    MessageBox.Show(
                        "Invalid username or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                string customerName = fullName.Trim().Split(
                    new[] { ' ' },
                    StringSplitOptions.RemoveEmptyEntries)[0];

                Form3 dashboard = new Form3(
                    customerName,
                    customerSSN,
                    accountNumber,
                    branchNumber);

                Hide();

                dashboard.FormClosed += (s, args) => Close();

                dashboard.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to complete customer login.\n" + ex.Message,
                    "Server Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void checkShowPassword_CheckedChanged(
            object sender,
            EventArgs e)
        {
            textPassword.UseSystemPasswordChar =
                !checkShowPassword.Checked;
        }
    }
}
