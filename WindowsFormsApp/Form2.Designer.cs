namespace WindowsFormsApp
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.buttonBackToLogin = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textFullName = new System.Windows.Forms.TextBox();
            this.textCity = new System.Windows.Forms.TextBox();
            this.textP_BOX = new System.Windows.Forms.TextBox();
            this.textZ_Code = new System.Windows.Forms.TextBox();
            this.textCountry = new System.Windows.Forms.TextBox();
            this.textSSN = new System.Windows.Forms.TextBox();
            this.buttonSignUp = new System.Windows.Forms.Button();
            this.buttonAddPhone = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelHeaderSubtitle = new System.Windows.Forms.Label();
            this.labelHeaderTitle = new System.Windows.Forms.Label();
            this.labelContactSection = new System.Windows.Forms.Label();
            this.labelAddressSection = new System.Windows.Forms.Label();
            this.labelAdditionalPhones = new System.Windows.Forms.Label();
            this.textPhone = new System.Windows.Forms.TextBox();
            this.bANKDataSet = new WindowsFormsApp.BANKDataSet();
            this.customerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.customerTableAdapter = new WindowsFormsApp.BANKDataSetTableAdapters.CustomerTableAdapter();
            this.tableAdapterManager = new WindowsFormsApp.BANKDataSetTableAdapters.TableAdapterManager();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.comboBoxBranch = new System.Windows.Forms.ComboBox();
            this.comboBoxAccountType = new System.Windows.Forms.ComboBox();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bANKDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.customerBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonBackToLogin
            // 
            this.buttonBackToLogin.BackColor = System.Drawing.Color.White;
            this.buttonBackToLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBackToLogin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.buttonBackToLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBackToLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBackToLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.buttonBackToLogin.Location = new System.Drawing.Point(287, 626);
            this.buttonBackToLogin.Name = "buttonBackToLogin";
            this.buttonBackToLogin.Size = new System.Drawing.Size(160, 42);
            this.buttonBackToLogin.TabIndex = 11;
            this.buttonBackToLogin.Text = "Back to Login";
            this.buttonBackToLogin.UseVisualStyleBackColor = false;
            this.buttonBackToLogin.Click += new System.EventHandler(this.buttonBackToLogin_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(64)))), ((int)(((byte)(84)))));
            this.label1.Location = new System.Drawing.Point(40, 145);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(260, 22);
            this.label1.TabIndex = 1;
            this.label1.Text = "Full Name";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(64)))), ((int)(((byte)(84)))));
            this.label2.Location = new System.Drawing.Point(480, 145);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(260, 22);
            this.label2.TabIndex = 2;
            this.label2.Text = "National ID (SSN)";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(64)))), ((int)(((byte)(84)))));
            this.label4.Location = new System.Drawing.Point(40, 465);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(260, 22);
            this.label4.TabIndex = 4;
            this.label4.Text = "Country";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(64)))), ((int)(((byte)(84)))));
            this.label5.Location = new System.Drawing.Point(480, 465);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(260, 22);
            this.label5.TabIndex = 5;
            this.label5.Text = "City";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(64)))), ((int)(((byte)(84)))));
            this.label6.Location = new System.Drawing.Point(40, 525);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(296, 22);
            this.label6.TabIndex = 6;
            this.label6.Text = "P.O. Box";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(64)))), ((int)(((byte)(84)))));
            this.label7.Location = new System.Drawing.Point(480, 525);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(260, 22);
            this.label7.TabIndex = 7;
            this.label7.Text = "Zip Code";
            // 
            // textFullName
            // 
            this.textFullName.BackColor = System.Drawing.Color.White;
            this.textFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textFullName.Location = new System.Drawing.Point(40, 172);
            this.textFullName.Name = "textFullName";
            this.textFullName.Size = new System.Drawing.Size(260, 25);
            this.textFullName.TabIndex = 1;
            // 
            // textCity
            // 
            this.textCity.BackColor = System.Drawing.Color.White;
            this.textCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textCity.Location = new System.Drawing.Point(480, 492);
            this.textCity.Name = "textCity";
            this.textCity.Size = new System.Drawing.Size(260, 25);
            this.textCity.TabIndex = 8;
            // 
            // textP_BOX
            // 
            this.textP_BOX.BackColor = System.Drawing.Color.White;
            this.textP_BOX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textP_BOX.Location = new System.Drawing.Point(40, 552);
            this.textP_BOX.Name = "textP_BOX";
            this.textP_BOX.Size = new System.Drawing.Size(260, 25);
            this.textP_BOX.TabIndex = 9;
            // 
            // textZ_Code
            // 
            this.textZ_Code.BackColor = System.Drawing.Color.White;
            this.textZ_Code.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textZ_Code.Location = new System.Drawing.Point(480, 552);
            this.textZ_Code.Name = "textZ_Code";
            this.textZ_Code.Size = new System.Drawing.Size(260, 25);
            this.textZ_Code.TabIndex = 10;
            // 
            // textCountry
            // 
            this.textCountry.BackColor = System.Drawing.Color.White;
            this.textCountry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textCountry.Location = new System.Drawing.Point(40, 492);
            this.textCountry.Name = "textCountry";
            this.textCountry.Size = new System.Drawing.Size(260, 25);
            this.textCountry.TabIndex = 7;
            // 
            // textSSN
            // 
            this.textSSN.BackColor = System.Drawing.Color.White;
            this.textSSN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textSSN.Location = new System.Drawing.Point(480, 172);
            this.textSSN.Name = "textSSN";
            this.textSSN.Size = new System.Drawing.Size(260, 25);
            this.textSSN.TabIndex = 2;
            // 
            // buttonSignUp
            // 
            this.buttonSignUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(105)))), ((int)(((byte)(170)))));
            this.buttonSignUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSignUp.FlatAppearance.BorderSize = 0;
            this.buttonSignUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSignUp.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSignUp.ForeColor = System.Drawing.Color.White;
            this.buttonSignUp.Location = new System.Drawing.Point(459, 626);
            this.buttonSignUp.Name = "buttonSignUp";
            this.buttonSignUp.Size = new System.Drawing.Size(160, 42);
            this.buttonSignUp.TabIndex = 12;
            this.buttonSignUp.Text = "Sign Up";
            this.buttonSignUp.UseVisualStyleBackColor = false;
            this.buttonSignUp.Click += new System.EventHandler(this.buttonSignUp_Click);
            // 
            // buttonAddPhone
            // 
            this.buttonAddPhone.BackColor = System.Drawing.Color.White;
            this.buttonAddPhone.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonAddPhone.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.buttonAddPhone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAddPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAddPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(105)))), ((int)(((byte)(170)))));
            this.buttonAddPhone.Location = new System.Drawing.Point(480, 269);
            this.buttonAddPhone.Name = "buttonAddPhone";
            this.buttonAddPhone.Size = new System.Drawing.Size(130, 25);
            this.buttonAddPhone.TabIndex = 4;
            this.buttonAddPhone.Text = "+ Add Phone";
            this.buttonAddPhone.UseVisualStyleBackColor = false;
            this.buttonAddPhone.Click += new System.EventHandler(this.buttonAddPhone_Click);
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.label8.Location = new System.Drawing.Point(40, 117);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(260, 28);
            this.label8.TabIndex = 11;
            this.label8.Text = "Personal Information";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.panelHeader.Controls.Add(this.labelHeaderSubtitle);
            this.panelHeader.Controls.Add(this.labelHeaderTitle);
            this.panelHeader.Location = new System.Drawing.Point(20, 15);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(860, 85);
            this.panelHeader.TabIndex = 0;
            // 
            // labelHeaderSubtitle
            // 
            this.labelHeaderSubtitle.AutoSize = true;
            this.labelHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(238)))));
            this.labelHeaderSubtitle.Location = new System.Drawing.Point(25, 55);
            this.labelHeaderSubtitle.Name = "labelHeaderSubtitle";
            this.labelHeaderSubtitle.Size = new System.Drawing.Size(218, 15);
            this.labelHeaderSubtitle.TabIndex = 1;
            this.labelHeaderSubtitle.Text = "Banking System | Customer Registration";
            // 
            // labelHeaderTitle
            // 
            this.labelHeaderTitle.AutoSize = true;
            this.labelHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.labelHeaderTitle.Location = new System.Drawing.Point(22, 12);
            this.labelHeaderTitle.Name = "labelHeaderTitle";
            this.labelHeaderTitle.Size = new System.Drawing.Size(213, 37);
            this.labelHeaderTitle.TabIndex = 0;
            this.labelHeaderTitle.Text = "Create Account";
            // 
            // labelContactSection
            // 
            this.labelContactSection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelContactSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.labelContactSection.Location = new System.Drawing.Point(40, 212);
            this.labelContactSection.Name = "labelContactSection";
            this.labelContactSection.Size = new System.Drawing.Size(300, 28);
            this.labelContactSection.TabIndex = 12;
            this.labelContactSection.Text = "Contact Information";
            // 
            // labelAddressSection
            // 
            this.labelAddressSection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAddressSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.labelAddressSection.Location = new System.Drawing.Point(36, 437);
            this.labelAddressSection.Name = "labelAddressSection";
            this.labelAddressSection.Size = new System.Drawing.Size(300, 28);
            this.labelAddressSection.TabIndex = 14;
            this.labelAddressSection.Text = "Personal Address Information";
            // 
            // labelAdditionalPhones
            // 
            this.labelAdditionalPhones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAdditionalPhones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(112)))), ((int)(((byte)(133)))));
            this.labelAdditionalPhones.Location = new System.Drawing.Point(477, 247);
            this.labelAdditionalPhones.Name = "labelAdditionalPhones";
            this.labelAdditionalPhones.Size = new System.Drawing.Size(300, 20);
            this.labelAdditionalPhones.TabIndex = 13;
            this.labelAdditionalPhones.Text = "Additional Phone Numbers";
            // 
            // textPhone
            // 
            this.textPhone.BackColor = System.Drawing.Color.White;
            this.textPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textPhone.Location = new System.Drawing.Point(40, 270);
            this.textPhone.Name = "textPhone";
            this.textPhone.Size = new System.Drawing.Size(260, 25);
            this.textPhone.TabIndex = 3;
            // 
            // bANKDataSet
            // 
            this.bANKDataSet.DataSetName = "BANKDataSet";
            this.bANKDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // customerBindingSource
            // 
            this.customerBindingSource.DataMember = "Customer";
            this.customerBindingSource.DataSource = this.bANKDataSet;
            // 
            // customerTableAdapter
            // 
            this.customerTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Customer_PhonesTableAdapter = null;
            this.tableAdapterManager.CustomerTableAdapter = this.customerTableAdapter;
            this.tableAdapterManager.Employee_PhonesTableAdapter = null;
            this.tableAdapterManager.EmployeeTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = WindowsFormsApp.BANKDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(64)))), ((int)(((byte)(84)))));
            this.label9.Location = new System.Drawing.Point(40, 355);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(260, 22);
            this.label9.TabIndex = 16;
            this.label9.Text = "Bank Branch";
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(78)))));
            this.label10.Location = new System.Drawing.Point(36, 318);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(300, 28);
            this.label10.TabIndex = 17;
            this.label10.Text = "Account Details";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(64)))), ((int)(((byte)(84)))));
            this.label3.Location = new System.Drawing.Point(40, 245);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(260, 22);
            this.label3.TabIndex = 3;
            this.label3.Text = "Primary Phone";
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(64)))), ((int)(((byte)(84)))));
            this.label11.Location = new System.Drawing.Point(480, 355);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(260, 22);
            this.label11.TabIndex = 18;
            this.label11.Text = "Account Type";
            // 
            // comboBoxBranch
            // 
            this.comboBoxBranch.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.comboBoxBranch.FormattingEnabled = true;

            this.comboBoxBranch.Location =
                new System.Drawing.Point(40, 380);

            this.comboBoxBranch.Name = "comboBoxBranch";

            this.comboBoxBranch.Size =
                new System.Drawing.Size(257, 25);

            this.comboBoxBranch.TabIndex = 5;
            // 
            // comboBoxAccountType
            // 
            this.comboBoxAccountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAccountType.FormattingEnabled = true;
            this.comboBoxAccountType.Items.AddRange(new object[] {
            "Checking",
            "Saving"});
            this.comboBoxAccountType.Location = new System.Drawing.Point(480, 380);
            this.comboBoxAccountType.Name = "comboBoxAccountType";
            this.comboBoxAccountType.Size = new System.Drawing.Size(260, 25);
            this.comboBoxAccountType.TabIndex = 6;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(920, 680);
            this.Controls.Add(this.comboBoxAccountType);
            this.Controls.Add(this.comboBoxBranch);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.textPhone);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.labelAddressSection);
            this.Controls.Add(this.labelAdditionalPhones);
            this.Controls.Add(this.labelContactSection);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.buttonAddPhone);
            this.Controls.Add(this.buttonSignUp);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textSSN);
            this.Controls.Add(this.textCountry);
            this.Controls.Add(this.textZ_Code);
            this.Controls.Add(this.textP_BOX);
            this.Controls.Add(this.textCity);
            this.Controls.Add(this.textFullName);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonBackToLogin);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create Account";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bANKDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.customerBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonBackToLogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textFullName;
        private System.Windows.Forms.TextBox textCity;
        private System.Windows.Forms.TextBox textP_BOX;
        private System.Windows.Forms.TextBox textZ_Code;
        private System.Windows.Forms.TextBox textCountry;
        private System.Windows.Forms.TextBox textSSN;
        private System.Windows.Forms.Button buttonSignUp;
        private BANKDataSet bANKDataSet;
        private System.Windows.Forms.BindingSource customerBindingSource;
        private BANKDataSetTableAdapters.CustomerTableAdapter customerTableAdapter;
        private BANKDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.Button buttonAddPhone;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelHeaderTitle;
        private System.Windows.Forms.Label labelHeaderSubtitle;
        private System.Windows.Forms.Label labelContactSection;
        private System.Windows.Forms.Label labelAddressSection;
        private System.Windows.Forms.Label labelAdditionalPhones;
        private System.Windows.Forms.TextBox textPhone;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox comboBoxBranch;
        private System.Windows.Forms.ComboBox comboBoxAccountType;
    }
}