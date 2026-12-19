Create database BANK;

use BANK;


--Bank Table

CREATE TABLE Bank (
    Name VARCHAR(100) PRIMARY KEY
);


--Branch Table
CREATE TABLE Branch (
    Number INT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    City VARCHAR(50),
    Street VARCHAR(100),
    BuildingNumber VARCHAR(20),
    BanK_Name VARCHAR(100) NOT NULL,
    FOREIGN KEY (Bank_Name) REFERENCES Bank(Name) ON DELETE CASCADE ON UPDATE CASCADE
);


--Branch Phones Table
CREATE TABLE Branch_Phones (
    Branch_Number INT,
    Phone VARCHAR(20),
    PRIMARY KEY (Branch_Number, Phone),
    FOREIGN KEY (Branch_Number) REFERENCES Branch(Number) ON DELETE CASCADE ON UPDATE CASCADE
);

--Department Table

CREATE TABLE Department (
    ID INT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Location VARCHAR(100)
);


--Employee Table

CREATE TABLE Employee (
    ID INT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Address VARCHAR(255),
    BanK_Name VARCHAR(100) NOT NULL,
    Dep_ID INT NOT NULL,
    FOREIGN KEY (BanK_Name) REFERENCES Bank(Name) ON DELETE NO ACTION ON UPDATE CASCADE,
    FOREIGN KEY (Dep_ID) REFERENCES Department(ID) ON DELETE NO ACTION ON UPDATE CASCADE
);

--Employee Phones Table

CREATE TABLE Employee_Phones (
    Emp_Id INT,
    Phone VARCHAR(20),
    PRIMARY KEY (Emp_Id, Phone),
    FOREIGN KEY (Emp_Id) REFERENCES Employee(ID) ON DELETE CASCADE ON UPDATE CASCADE
);


--Customer Table

CREATE TABLE Customer (
    SSN VARCHAR(20) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    City VARCHAR(50),
    Country VARCHAR(50),
    P_O_Box VARCHAR(20),
    Zip_code VARCHAR(20)
);

--Customer Phones Table

CREATE TABLE Customer_Phones (
    Customer_SSN VARCHAR(20),
    Phone VARCHAR(20),
    PRIMARY KEY (Customer_SSN, Phone),
    FOREIGN KEY (Customer_SSN) REFERENCES Customer(SSN) ON DELETE CASCADE ON UPDATE CASCADE
);


--Account Table

CREATE TABLE Account (
    AccountNumber INT,
    Branch_Number INT,
    AccountType VARCHAR(50) NOT NULL,
    Balance DECIMAL(15, 2) DEFAULT 0.00,
    Customer_SSN VARCHAR(20) NOT NULL,
    Emp_Id INT NULL,
    PRIMARY KEY (AccountNumber, Branch_Number), --Accounts are unique in Branchs 
    FOREIGN KEY (Branch_Number) REFERENCES Branch(Number) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (Customer_SSN) REFERENCES Customer(SSN) ON DELETE NO ACTION ON UPDATE CASCADE,
    FOREIGN KEY (Emp_Id) REFERENCES Employee(ID) ON DELETE SET NULL ON UPDATE NO ACTION,
    CHECK (Balance >= 0)
);

CREATE TABLE dbo.[Password]
(
    AccountNumber INT NOT NULL,
    Branch_Number INT NOT NULL,
    PasswordValue VARCHAR(50) NOT NULL,

    CONSTRAINT PK_Password
        PRIMARY KEY (AccountNumber, Branch_Number),

    CONSTRAINT FK_Password_Account
        FOREIGN KEY (AccountNumber, Branch_Number)
        REFERENCES dbo.Account (AccountNumber, Branch_Number)
);

INSERT INTO dbo.Branch
    (Number, Name, City, Street, BuildingNumber, BanK_Name)
VALUES
    (1, 'Alexandria Branch', 'Alexandria', 'Corniche Road', '10', 'EL SHOROUK BANK'),

    (2, 'Giza Branch', 'Giza', 'Pyramids Road', '20', 'EL SHOROUK BANK'),

    (3, 'Cairo Branch', 'Cairo', 'Nasr Road', '30', 'EL SHOROUK BANK');


INSERT INTO dbo.Bank (Name ) Values ('EL SHOROUK BANK');







