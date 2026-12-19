using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public partial class Form2 : Form
    {
        private static readonly string sql =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=BANK;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        private TextBox additionalPhoneTextBox;
        private Point addPhoneButtonLocation;

        private static readonly Random random = new Random();

        public Form2()
        {
            InitializeComponent();

            addPhoneButtonLocation = buttonAddPhone.Location;

            comboBoxAccountType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBranch.DropDownStyle = ComboBoxStyle.DropDownList;

            textSSN.MaxLength = 14;
            textPhone.MaxLength = 11;
            textFullName.MaxLength = 100;
            textCountry.MaxLength = 50;
            textCity.MaxLength = 50;
        }

        private void LoadBranch()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(sql))
                {
                    connection.Open();

                    string query = @"
                        SELECT Number, Name, City, Street, BuildingNumber, BanK_Name
                        FROM dbo.Branch";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable branches = new DataTable();

                        adapter.Fill(branches);

                        comboBoxBranch.DataSource = branches;
                        comboBoxBranch.DisplayMember = "Name";
                        comboBoxBranch.ValueMember = "Number";
                        comboBoxBranch.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                comboBoxBranch.DataSource = null;

                MessageBox.Show(
                    "Unable to load branches.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadCustomers()
        {
            using (SqlConnection connection = new SqlConnection(sql))
            {
                connection.Open();

                string query = @"
                    SELECT SSN, Name, City, Country, P_O_Box, Zip_code
                    FROM dbo.Customer";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    bANKDataSet.Customer.Clear();
                    adapter.Fill(bANKDataSet.Customer);
                }
            }
        }

        private void AddPhoneBox()
        {
            additionalPhoneTextBox = new TextBox
            {
                Width = 260,
                Height = 30,
                MaxLength = 11,
                Font = new Font("Segoe UI", 10F),
                Name = "additionalPhone",
                Location = addPhoneButtonLocation
            };

            buttonAddPhone.Parent.Controls.Add(additionalPhoneTextBox);

            additionalPhoneTextBox.BringToFront();

            buttonAddPhone.Location = new Point(
                addPhoneButtonLocation.X,
                addPhoneButtonLocation.Y + 40);

            buttonAddPhone.Text = "Remove Phone";
            buttonAddPhone.BringToFront();
        }

        private void RemovePhoneBox()
        {
            buttonAddPhone.Parent.Controls.Remove(additionalPhoneTextBox);

            additionalPhoneTextBox.Dispose();
            additionalPhoneTextBox = null;

            buttonAddPhone.Location = addPhoneButtonLocation;
            buttonAddPhone.Text = "Add Phone";
        }

        private void buttonAddPhone_Click(object sender, EventArgs e)
        {
            if (additionalPhoneTextBox == null)
                AddPhoneBox();
            else
                RemovePhoneBox();
        }

        private int GenerateAccountNumber(
            SqlConnection connection,
            SqlTransaction transaction)
        {
            for (int i = 0; i < 100; i++)
            {
                int accountNumber = random.Next(10000000, 100000000);

                string query = @"
                    SELECT COUNT(*)
                    FROM dbo.Account
                    WHERE AccountNumber = @AccountNumber";

                int count = Convert.ToInt32(
                    ExecuteScalar(
                        query,
                        connection,
                        transaction,
                        new SqlParameter("@AccountNumber", SqlDbType.Int)
                        {
                            Value = accountNumber
                        }));

                if (count == 0)
                    return accountNumber;
            }

            throw new Exception("Could not generate a unique account number.");
        }

        private bool IsValidPhone(string phone)
        {
            return Regex.IsMatch(phone, @"^01[0125][0-9]{8}$");
        }

        private bool IsValidText(string value)
        {
            return Regex.IsMatch(
                value,
                @"^[\p{L}]+(?:[ '\-][\p{L}]+)*$");
        }

        private void ShowValidationError(string message, Control control)
        {
            MessageBox.Show(
                message,
                "Invalid Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            control.Focus();
        }

        private object ExecuteScalar(
            string query,
            SqlConnection connection,
            SqlTransaction transaction,
            params SqlParameter[] parameters)
        {
            using (SqlCommand command =
                new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddRange(parameters);

                return command.ExecuteScalar();
            }
        }

        private void ExecuteNonQuery(
            string query,
            SqlConnection connection,
            SqlTransaction transaction,
            params SqlParameter[] parameters)
        {
            using (SqlCommand command =
                new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddRange(parameters);
                command.ExecuteNonQuery();
            }
        }

        private void buttonSignUp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textFullName.Text) ||
                string.IsNullOrWhiteSpace(textSSN.Text) ||
                string.IsNullOrWhiteSpace(textPhone.Text) ||
                string.IsNullOrWhiteSpace(textP_BOX.Text) ||
                string.IsNullOrWhiteSpace(textZ_Code.Text) ||
                string.IsNullOrWhiteSpace(textCountry.Text) ||
                string.IsNullOrWhiteSpace(textCity.Text) ||
                comboBoxAccountType.SelectedIndex == -1 ||
                comboBoxBranch.SelectedIndex == -1)
            {
                InvalidData();
                return;
            }

            string ssn = textSSN.Text.Trim();

            if (!Regex.IsMatch(ssn, @"^[0-9]{14}$"))
            {
                ShowValidationError(
                    "SSN must contain exactly 14 digits.",
                    textSSN);

                return;
            }

            string phone = textPhone.Text.Trim();

            if (!IsValidPhone(phone))
            {
                ShowValidationError(
                    "Please enter a valid Egyptian phone number.",
                    textPhone);

                return;
            }

            string additionalPhone = null;

            if (additionalPhoneTextBox != null &&
                !string.IsNullOrWhiteSpace(additionalPhoneTextBox.Text))
            {
                additionalPhone = additionalPhoneTextBox.Text.Trim();

                if (!IsValidPhone(additionalPhone))
                {
                    ShowValidationError(
                        "Please enter a valid additional phone number.",
                        additionalPhoneTextBox);

                    return;
                }

                if (additionalPhone == phone)
                {
                    ShowValidationError(
                        "The additional phone number must be different.",
                        additionalPhoneTextBox);

                    return;
                }
            }

            int pOBox;
            int zipCode;

            if (!int.TryParse(textP_BOX.Text.Trim(), out pOBox) ||
                !int.TryParse(textZ_Code.Text.Trim(), out zipCode))
            {
                InvalidData();
                return;
            }

            string customerName = textFullName.Text.Trim();
            string country = textCountry.Text.Trim();
            string city = textCity.Text.Trim();

            if (!IsValidText(customerName) ||
                !IsValidText(country) ||
                !IsValidText(city))
            {
                InvalidData();
                return;
            }

            string accountType = comboBoxAccountType.Text;

            int branchNumber;

            if (!int.TryParse(
                Convert.ToString(comboBoxBranch.SelectedValue),
                out branchNumber))
            {
                InvalidData();
                return;
            }

            int accountNumber;
            bool isSecondAccount = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(sql))
                {
                    connection.Open();

                    using (SqlTransaction transaction =
                        connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            string checkCustomerQuery = @"
                                SELECT COUNT(*)
                                FROM dbo.Customer
                                WHERE SSN = @SSN";

                            int customerCount = Convert.ToInt32(
                                ExecuteScalar(
                                    checkCustomerQuery,
                                    connection,
                                    transaction,
                                    new SqlParameter("@SSN", SqlDbType.VarChar, 14)
                                    {
                                        Value = ssn
                                    }));

                            if (customerCount > 0)
                            {
                                isSecondAccount = true;

                                string checkInfoQuery = @"
                                    SELECT COUNT(*)
                                    FROM dbo.Customer
                                    WHERE SSN = @SSN
                                    AND Name = @Name
                                    AND City = @City
                                    AND Country = @Country
                                    AND P_O_Box = @P_O_Box
                                    AND Zip_code = @Zip_code";

                                int infoCount = Convert.ToInt32(
                                    ExecuteScalar(
                                        checkInfoQuery,
                                        connection,
                                        transaction,

                                        new SqlParameter("@SSN", SqlDbType.VarChar, 14)
                                        {
                                            Value = ssn
                                        },

                                        new SqlParameter("@Name", SqlDbType.VarChar, 100)
                                        {
                                            Value = customerName
                                        },

                                        new SqlParameter("@City", SqlDbType.VarChar, 50)
                                        {
                                            Value = city
                                        },

                                        new SqlParameter("@Country", SqlDbType.VarChar, 50)
                                        {
                                            Value = country
                                        },

                                        new SqlParameter("@P_O_Box", SqlDbType.VarChar, 20)
                                        {
                                            Value = textP_BOX.Text.Trim()
                                        },

                                        new SqlParameter("@Zip_code", SqlDbType.VarChar, 20)
                                        {
                                            Value = textZ_Code.Text.Trim()
                                        }));

                                if (infoCount == 0)
                                {
                                    throw new Exception(
                                        "This SSN already exists, but the entered information does not match the existing customer.");
                                }

                                string phoneCheckQuery = @"
                                    SELECT
                                        (SELECT COUNT(*)
                                         FROM dbo.Customer_Phones
                                         WHERE Customer_SSN = @SSN)
                                        AS ExistingPhoneCount,

                                        (SELECT COUNT(*)
                                         FROM dbo.Customer_Phones
                                         WHERE Customer_SSN = @SSN
                                         AND Phone IN (@Phone, @AdditionalPhone))
                                        AS MatchingPhoneCount";

                                int submittedPhoneCount =
                                    string.IsNullOrWhiteSpace(additionalPhone) ? 1 : 2;

                                using (SqlCommand command =
                                    new SqlCommand(phoneCheckQuery, connection, transaction))
                                {
                                    command.Parameters.Add("@SSN", SqlDbType.VarChar, 14)
                                        .Value = ssn;

                                    command.Parameters.Add("@Phone", SqlDbType.VarChar, 20)
                                        .Value = phone;

                                    command.Parameters.Add("@AdditionalPhone", SqlDbType.VarChar, 20)
                                        .Value = (object)additionalPhone ?? DBNull.Value;

                                    using (SqlDataReader reader = command.ExecuteReader())
                                    {
                                        reader.Read();

                                        int existingPhoneCount =
                                            Convert.ToInt32(reader["ExistingPhoneCount"]);

                                        int matchingPhoneCount =
                                            Convert.ToInt32(reader["MatchingPhoneCount"]);

                                        if (existingPhoneCount != submittedPhoneCount ||
                                            matchingPhoneCount != submittedPhoneCount)
                                        {
                                            throw new Exception(
                                                "The phone numbers do not match the existing customer information.");
                                        }
                                    }
                                }

                                string countAccountsQuery = @"
                                    SELECT COUNT(*)
                                    FROM dbo.Account
                                    WHERE Customer_SSN = @SSN";

                                int accountCount = Convert.ToInt32(
                                    ExecuteScalar(
                                        countAccountsQuery,
                                        connection,
                                        transaction,
                                        new SqlParameter("@SSN", SqlDbType.VarChar, 14)
                                        {
                                            Value = ssn
                                        }));

                                if (accountCount >= 5)
                                {
                                    throw new Exception(
                                        "This customer has reached the maximum limit of 5 accounts.");
                                }
                            }
                            else
                            {
                                string customerQuery = @"
                                    INSERT INTO dbo.Customer
                                    (SSN, Name, City, Country, P_O_Box, Zip_code)
                                    VALUES
                                    (@SSN, @Name, @City, @Country, @P_O_Box, @Zip_code)";

                                ExecuteNonQuery(
                                    customerQuery,
                                    connection,
                                    transaction,

                                    new SqlParameter("@SSN", SqlDbType.VarChar, 14)
                                    {
                                        Value = ssn
                                    },

                                    new SqlParameter("@Name", SqlDbType.VarChar, 100)
                                    {
                                        Value = customerName
                                    },

                                    new SqlParameter("@City", SqlDbType.VarChar, 50)
                                    {
                                        Value = city
                                    },

                                    new SqlParameter("@Country", SqlDbType.VarChar, 50)
                                    {
                                        Value = country
                                    },

                                    new SqlParameter("@P_O_Box", SqlDbType.VarChar, 20)
                                    {
                                        Value = textP_BOX.Text.Trim()
                                    },

                                    new SqlParameter("@Zip_code", SqlDbType.VarChar, 20)
                                    {
                                        Value = textZ_Code.Text.Trim()
                                    });

                                string phoneQuery = @"
                                    INSERT INTO dbo.Customer_Phones
                                    (Customer_SSN, Phone)
                                    VALUES
                                    (@Customer_SSN, @Phone)";

                                ExecuteNonQuery(
                                    phoneQuery,
                                    connection,
                                    transaction,

                                    new SqlParameter("@Customer_SSN", SqlDbType.VarChar, 14)
                                    {
                                        Value = ssn
                                    },

                                    new SqlParameter("@Phone", SqlDbType.VarChar, 20)
                                    {
                                        Value = phone
                                    });

                                if (!string.IsNullOrWhiteSpace(additionalPhone))
                                {
                                    ExecuteNonQuery(
                                        phoneQuery,
                                        connection,
                                        transaction,

                                        new SqlParameter("@Customer_SSN", SqlDbType.VarChar, 14)
                                        {
                                            Value = ssn
                                        },

                                        new SqlParameter("@Phone", SqlDbType.VarChar, 20)
                                        {
                                            Value = additionalPhone
                                        });
                                }
                            }

                            accountNumber = GenerateAccountNumber(
                                connection,
                                transaction);

                            string accountQuery = @"
                                INSERT INTO dbo.Account
                                (AccountNumber, Branch_Number, AccountType, Customer_SSN)
                                VALUES
                                (@AccountNumber, @Branch_Number, @AccountType, @Customer_SSN)";

                            ExecuteNonQuery(
                                accountQuery,
                                connection,
                                transaction,

                                new SqlParameter("@AccountNumber", SqlDbType.Int)
                                {
                                    Value = accountNumber
                                },

                                new SqlParameter("@Branch_Number", SqlDbType.Int)
                                {
                                    Value = branchNumber
                                },

                                new SqlParameter("@AccountType", SqlDbType.VarChar, 50)
                                {
                                    Value = accountType
                                },

                                new SqlParameter("@Customer_SSN", SqlDbType.VarChar, 20)
                                {
                                    Value = ssn
                                });

                            string passwordQuery = @"
                                INSERT INTO dbo.[Password]
                                (AccountNumber, Branch_Number, PasswordValue)
                                VALUES
                                (@AccountNumber, @Branch_Number, @PasswordValue)";

                            ExecuteNonQuery(
                                passwordQuery,
                                connection,
                                transaction,

                                new SqlParameter("@AccountNumber", SqlDbType.Int)
                                {
                                    Value = accountNumber
                                },

                                new SqlParameter("@Branch_Number", SqlDbType.Int)
                                {
                                    Value = branchNumber
                                },

                                new SqlParameter("@PasswordValue", SqlDbType.VarChar, 50)
                                {
                                    Value = ssn
                                });

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Registration Failed!\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            try
            {
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Customer was registered, but the customer list could not be refreshed.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            ClearForm();

            string successMessage = isSecondAccount
                ? "Second Account Created Successfully!"
                : "Customer and Account Created Successfully!";

            MessageBox.Show(
                successMessage +
                "\nYour Account Number is: " + accountNumber +
                "\nYour initial password is your SSN." +
                "\nPlease go back and log in.",
                "Registration Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Form1 formBackLogin = new Form1();

            Hide();

            formBackLogin.FormClosed += (s, args) => Close();

            formBackLogin.Show();
        }

        private void InvalidData()
        {
            MessageBox.Show(
                "Please check your information and make sure all fields are completed correctly.",
                "Invalid Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void ClearForm()
        {
            if (additionalPhoneTextBox != null)
                RemovePhoneBox();

            textFullName.Clear();
            textSSN.Clear();
            textPhone.Clear();
            textP_BOX.Clear();
            textZ_Code.Clear();
            textCountry.Clear();
            textCity.Clear();

            comboBoxAccountType.SelectedIndex = -1;
            comboBoxBranch.SelectedIndex = -1;
        }

        private void buttonBackToLogin_Click(object sender, EventArgs e)
        {
            Form1 formBackLogin = new Form1();

            Hide();

            formBackLogin.FormClosed += (s, args) => Close();

            formBackLogin.Show();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadBranch();

            comboBoxAccountType.Items.Clear();
            comboBoxAccountType.Items.Add("Saving");
            comboBoxAccountType.Items.Add("Checking");
            comboBoxAccountType.SelectedIndex = -1;

            try
            {
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load customers.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void customerBindingNavigatorSaveItem_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                Validate();
                customerBindingSource.EndEdit();

                using (SqlConnection connection = new SqlConnection(sql))
                {
                    connection.Open();

                    string query = @"SELECT SSN, Name, City, Country, P_O_Box, Zip_code FROM dbo.Customer";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        adapter.MissingSchemaAction =
                            MissingSchemaAction.AddWithKey;

                        using (SqlCommandBuilder builder =
                            new SqlCommandBuilder(adapter))
                        {
                            DataTable changes =
                                bANKDataSet.Customer.GetChanges();

                            if (changes != null)
                            {
                                adapter.Update(changes);
                                bANKDataSet.Customer.AcceptChanges();
                            }
                        }
                    }
                }

                MessageBox.Show(
                    "Customer changes saved successfully.",
                    "Save",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save customer changes.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void customerDataGridView_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }
    }
}
