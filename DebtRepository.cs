using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace PersonalFinanceDashboard
{
    public class DebtRepository
    {
        private const int DefaultUserId = 1;
        private const string DatabaseName = "PersonalFinanceDashboardDB";

        private const string MasterConnectionString =
            @"Server=DESKTOP-F5ATA0B\SQLEXPRESS;Database=master;Integrated Security=True;TrustServerCertificate=True;";

        private const string ProjectConnectionString =
            @"Server=DESKTOP-F5ATA0B\SQLEXPRESS;Database=PersonalFinanceDashboardDB;Integrated Security=True;TrustServerCertificate=True;";

        public void InitializeDatabase()
        {
            try
            {
                // Connect to master first because the project database might not exist yet.
                using SqlConnection masterConnection = new SqlConnection(MasterConnectionString);
                using SqlCommand createDatabaseCommand = new SqlCommand(
                    $"IF DB_ID(N'{DatabaseName}') IS NULL CREATE DATABASE [{DatabaseName}];",
                    masterConnection);

                masterConnection.Open();
                createDatabaseCommand.ExecuteNonQuery();

                // After the database exists, connect to it and create the required tables.
                using SqlConnection projectConnection = new SqlConnection(ProjectConnectionString);
                projectConnection.Open();

                CreateTables(projectConnection);
                InsertDefaultUserIfNeeded(projectConnection);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Database connection failed. Please check that SQL Server Express is running.",
                    ex);
            }
        }

        public void AddTransaction(Transaction transaction)
        {
            const string query = @"
                INSERT INTO FinanceTransactions
                    (UserId, TransactionDate, TransactionType, Category, Amount, Notes)
                VALUES
                    (@UserId, @TransactionDate, @TransactionType, @Category, @Amount, @Notes);";

            try
            {
                using SqlConnection connection = new SqlConnection(ProjectConnectionString);
                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@UserId", DefaultUserId);
                command.Parameters.AddWithValue("@TransactionDate", transaction.Date.Date);
                command.Parameters.AddWithValue("@TransactionType", transaction.Type);
                command.Parameters.AddWithValue("@Category", transaction.Category);
                command.Parameters.AddWithValue("@Amount", transaction.Amount);
                command.Parameters.AddWithValue("@Notes", GetNullableText(transaction.Note));

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Could not add transaction.", ex);
            }
        }

        public List<Transaction> GetAllTransactions()
        {
            List<Transaction> transactions = new List<Transaction>();

            const string query = @"
                SELECT TransactionId, UserId, TransactionDate, TransactionType, Category, Amount, Notes
                FROM FinanceTransactions
                WHERE UserId = @UserId
                ORDER BY TransactionDate DESC, TransactionId DESC;";

            try
            {
                using SqlConnection connection = new SqlConnection(ProjectConnectionString);
                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@UserId", DefaultUserId);

                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    transactions.Add(ReadTransaction(reader));
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Could not load transactions.", ex);
            }

            return transactions;
        }

        public void DeleteTransaction(int transactionId)
        {
            const string query = @"
                DELETE FROM FinanceTransactions
                WHERE TransactionId = @TransactionId AND UserId = @UserId;";

            try
            {
                using SqlConnection connection = new SqlConnection(ProjectConnectionString);
                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@TransactionId", transactionId);
                command.Parameters.AddWithValue("@UserId", DefaultUserId);

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Could not delete transaction.", ex);
            }
        }

        public void AddDebt(Debt debt)
        {
            const string query = @"
                INSERT INTO Debts
                    (UserId, Name, DebtType, OriginalAmount, InterestRate, AmountPaid, DueDate)
                VALUES
                    (@UserId, @Name, @DebtType, @OriginalAmount, @InterestRate, @AmountPaid, @DueDate);";

            try
            {
                using SqlConnection connection = new SqlConnection(ProjectConnectionString);
                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@UserId", DefaultUserId);
                command.Parameters.AddWithValue("@Name", debt.Name);
                command.Parameters.AddWithValue("@DebtType", debt.Type);
                command.Parameters.AddWithValue("@OriginalAmount", debt.OriginalAmount);
                command.Parameters.AddWithValue("@InterestRate", debt.InterestRate);
                command.Parameters.AddWithValue("@AmountPaid", debt.AmountPaid);
                command.Parameters.AddWithValue("@DueDate", debt.DueDate.Date);

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Could not add debt.", ex);
            }
        }

        public List<Debt> GetAllDebts()
        {
            List<Debt> debts = new List<Debt>();

            const string query = @"
                SELECT DebtId, UserId, Name, DebtType, OriginalAmount, InterestRate, AmountPaid, DueDate, CreatedAt
                FROM Debts
                WHERE UserId = @UserId
                ORDER BY DueDate, Name;";

            try
            {
                using SqlConnection connection = new SqlConnection(ProjectConnectionString);
                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@UserId", DefaultUserId);

                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    debts.Add(ReadDebt(reader));
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Could not load debts.", ex);
            }

            return debts;
        }

        public Debt? GetDebtById(int debtId)
        {
            const string query = @"
                SELECT DebtId, UserId, Name, DebtType, OriginalAmount, InterestRate, AmountPaid, DueDate, CreatedAt
                FROM Debts
                WHERE DebtId = @DebtId AND UserId = @UserId;";

            try
            {
                using SqlConnection connection = new SqlConnection(ProjectConnectionString);
                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@DebtId", debtId);
                command.Parameters.AddWithValue("@UserId", DefaultUserId);

                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return ReadDebt(reader);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Could not load selected debt.", ex);
            }

            return null;
        }

        public void AddDebtPayment(DebtPayment payment)
        {
            try
            {
                using SqlConnection connection = new SqlConnection(ProjectConnectionString);
                connection.Open();

                using SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    Debt? debt = GetDebtById(connection, transaction, payment.DebtId);
                    if (debt == null)
                    {
                        throw new InvalidOperationException("Selected debt was not found.");
                    }

                    if (payment.PaymentAmount > debt.Outstanding)
                    {
                        throw new InvalidOperationException("Payment amount cannot exceed the outstanding balance.");
                    }

                    const string insertPaymentQuery = @"
                        INSERT INTO DebtPayments (DebtId, UserId, PaymentAmount, PaymentDate)
                        VALUES (@DebtId, @UserId, @PaymentAmount, @PaymentDate);";

                    using SqlCommand insertPayment = new SqlCommand(insertPaymentQuery, connection, transaction);
                    insertPayment.Parameters.AddWithValue("@DebtId", payment.DebtId);
                    insertPayment.Parameters.AddWithValue("@UserId", DefaultUserId);
                    insertPayment.Parameters.AddWithValue("@PaymentAmount", payment.PaymentAmount);
                    insertPayment.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate.Date);
                    insertPayment.ExecuteNonQuery();

                    const string updateDebtQuery = @"
                        UPDATE Debts
                        SET AmountPaid = AmountPaid + @PaymentAmount
                        WHERE DebtId = @DebtId AND UserId = @UserId;";

                    using SqlCommand updateDebt = new SqlCommand(updateDebtQuery, connection, transaction);
                    updateDebt.Parameters.AddWithValue("@DebtId", payment.DebtId);
                    updateDebt.Parameters.AddWithValue("@UserId", DefaultUserId);
                    updateDebt.Parameters.AddWithValue("@PaymentAmount", payment.PaymentAmount);
                    updateDebt.ExecuteNonQuery();

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Could not save payment.", ex);
            }
        }

        public List<DebtPayment> GetPaymentsByDebtId(int debtId)
        {
            List<DebtPayment> payments = new List<DebtPayment>();

            const string query = @"
                SELECT PaymentId, DebtId, UserId, PaymentAmount, PaymentDate
                FROM DebtPayments
                WHERE DebtId = @DebtId AND UserId = @UserId
                ORDER BY PaymentDate DESC, PaymentId DESC;";

            try
            {
                using SqlConnection connection = new SqlConnection(ProjectConnectionString);
                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@DebtId", debtId);
                command.Parameters.AddWithValue("@UserId", DefaultUserId);

                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    payments.Add(ReadDebtPayment(reader));
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Could not load payments.", ex);
            }

            return payments;
        }

        public void DeleteDebt(int debtId)
        {
            const string query = @"
                DELETE FROM Debts
                WHERE DebtId = @DebtId AND UserId = @UserId;";

            try
            {
                using SqlConnection connection = new SqlConnection(ProjectConnectionString);
                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@DebtId", debtId);
                command.Parameters.AddWithValue("@UserId", DefaultUserId);

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Could not delete debt.", ex);
            }
        }

        private static void CreateTables(SqlConnection connection)
        {
            // Each CREATE TABLE is guarded with OBJECT_ID so the app can start repeatedly.
            string[] tableCommands =
            {
                @"
                IF OBJECT_ID(N'Users', N'U') IS NULL
                BEGIN
                    CREATE TABLE Users
                    (
                        UserId INT IDENTITY(1,1) PRIMARY KEY,
                        FullName NVARCHAR(100) NOT NULL,
                        Email NVARCHAR(100) NULL,
                        CreatedAt DATETIME DEFAULT GETDATE()
                    );
                END;",
                @"
                IF OBJECT_ID(N'FinanceTransactions', N'U') IS NULL
                BEGIN
                    CREATE TABLE FinanceTransactions
                    (
                        TransactionId INT IDENTITY(1,1) PRIMARY KEY,
                        UserId INT NOT NULL,
                        TransactionDate DATE NOT NULL,
                        TransactionType NVARCHAR(20) NOT NULL,
                        Category NVARCHAR(50) NOT NULL,
                        Amount DECIMAL(18,2) NOT NULL,
                        Notes NVARCHAR(255) NULL,
                        CONSTRAINT FK_FinanceTransactions_Users
                            FOREIGN KEY (UserId) REFERENCES Users(UserId)
                    );
                END;",
                @"
                IF OBJECT_ID(N'Debts', N'U') IS NULL
                BEGIN
                    CREATE TABLE Debts
                    (
                        DebtId INT IDENTITY(1,1) PRIMARY KEY,
                        UserId INT NOT NULL,
                        Name NVARCHAR(100) NOT NULL,
                        DebtType NVARCHAR(20) NOT NULL,
                        OriginalAmount DECIMAL(18,2) NOT NULL,
                        InterestRate DECIMAL(5,2) NOT NULL,
                        AmountPaid DECIMAL(18,2) NOT NULL DEFAULT 0,
                        DueDate DATE NOT NULL,
                        CreatedAt DATETIME DEFAULT GETDATE(),
                        CONSTRAINT FK_Debts_Users
                            FOREIGN KEY (UserId) REFERENCES Users(UserId)
                    );
                END;",
                @"
                IF OBJECT_ID(N'DebtPayments', N'U') IS NULL
                BEGIN
                    CREATE TABLE DebtPayments
                    (
                        PaymentId INT IDENTITY(1,1) PRIMARY KEY,
                        DebtId INT NOT NULL,
                        UserId INT NOT NULL,
                        PaymentAmount DECIMAL(18,2) NOT NULL,
                        PaymentDate DATE NOT NULL,
                        CONSTRAINT FK_DebtPayments_Debts
                            FOREIGN KEY (DebtId) REFERENCES Debts(DebtId) ON DELETE CASCADE,
                        CONSTRAINT FK_DebtPayments_Users
                            FOREIGN KEY (UserId) REFERENCES Users(UserId)
                    );
                END;"
            };

            foreach (string tableCommandText in tableCommands)
            {
                using SqlCommand command = new SqlCommand(tableCommandText, connection);
                command.ExecuteNonQuery();
            }
        }

        private static void InsertDefaultUserIfNeeded(SqlConnection connection)
        {
            const string query = @"
                IF NOT EXISTS (SELECT 1 FROM Users WHERE UserId = 1)
                BEGIN
                    SET IDENTITY_INSERT Users ON;

                    INSERT INTO Users (UserId, FullName, Email)
                    VALUES (1, N'Default User', N'default@example.com');

                    SET IDENTITY_INSERT Users OFF;
                END;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.ExecuteNonQuery();
        }

        private static Debt? GetDebtById(SqlConnection connection, SqlTransaction transaction, int debtId)
        {
            const string query = @"
                SELECT DebtId, UserId, Name, DebtType, OriginalAmount, InterestRate, AmountPaid, DueDate, CreatedAt
                FROM Debts
                WHERE DebtId = @DebtId AND UserId = @UserId;";

            using SqlCommand command = new SqlCommand(query, connection, transaction);
            command.Parameters.AddWithValue("@DebtId", debtId);
            command.Parameters.AddWithValue("@UserId", DefaultUserId);

            using SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                return ReadDebt(reader);
            }

            return null;
        }

        private static object GetNullableText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return DBNull.Value;
            }

            return text.Trim();
        }

        private static Transaction ReadTransaction(SqlDataReader reader)
        {
            return new Transaction
            {
                TransactionId = Convert.ToInt32(reader["TransactionId"]),
                UserId = Convert.ToInt32(reader["UserId"]),
                Date = Convert.ToDateTime(reader["TransactionDate"]),
                Type = reader["TransactionType"].ToString() ?? string.Empty,
                Category = reader["Category"].ToString() ?? string.Empty,
                Amount = Convert.ToDecimal(reader["Amount"]),
                Note = reader["Notes"] == DBNull.Value ? string.Empty : reader["Notes"].ToString() ?? string.Empty
            };
        }

        private static Debt ReadDebt(SqlDataReader reader)
        {
            return new Debt
            {
                DebtId = Convert.ToInt32(reader["DebtId"]),
                UserId = Convert.ToInt32(reader["UserId"]),
                Name = reader["Name"].ToString() ?? string.Empty,
                Type = reader["DebtType"].ToString() ?? string.Empty,
                OriginalAmount = Convert.ToDecimal(reader["OriginalAmount"]),
                InterestRate = Convert.ToDecimal(reader["InterestRate"]),
                AmountPaid = Convert.ToDecimal(reader["AmountPaid"]),
                DueDate = Convert.ToDateTime(reader["DueDate"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };
        }

        private static DebtPayment ReadDebtPayment(SqlDataReader reader)
        {
            return new DebtPayment
            {
                PaymentId = Convert.ToInt32(reader["PaymentId"]),
                DebtId = Convert.ToInt32(reader["DebtId"]),
                UserId = Convert.ToInt32(reader["UserId"]),
                PaymentAmount = Convert.ToDecimal(reader["PaymentAmount"]),
                PaymentDate = Convert.ToDateTime(reader["PaymentDate"])
            };
        }
    }
}
