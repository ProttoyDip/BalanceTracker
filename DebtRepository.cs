using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace PersonalFinanceDashboard
{
    public class DebtRepository
    {
        private const string DatabaseName = "PersonalFinanceDashboard";
        private string connectionString = string.Empty;

        private readonly string[] serverConnectionStrings =
        {
            @"Data Source=.\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;",
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;"
        };

        public DebtRepository()
        {
            CreateDatabaseAndTables();
        }

        public void AddDebt(Debt debt)
        {
            const string query = @"
                INSERT INTO Debts (Name, Type, OriginalAmount, InterestRate, AmountPaid, DueDate)
                VALUES (@Name, @Type, @OriginalAmount, @InterestRate, @AmountPaid, @DueDate);";

            using SqlConnection connection = new SqlConnection(connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", debt.Name);
            command.Parameters.AddWithValue("@Type", debt.Type);
            command.Parameters.AddWithValue("@OriginalAmount", debt.OriginalAmount);
            command.Parameters.AddWithValue("@InterestRate", debt.InterestRate);
            command.Parameters.AddWithValue("@AmountPaid", debt.AmountPaid);
            command.Parameters.AddWithValue("@DueDate", debt.DueDate.Date);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<Debt> GetAllDebts()
        {
            List<Debt> debts = new List<Debt>();
            const string query = @"
                SELECT DebtId, Name, Type, OriginalAmount, InterestRate, AmountPaid, DueDate
                FROM Debts
                ORDER BY DueDate, Name;";

            using SqlConnection connection = new SqlConnection(connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                debts.Add(ReadDebt(reader));
            }

            return debts;
        }

        public void AddPayment(DebtPayment payment)
        {
            const string query = @"
                INSERT INTO DebtPayments (DebtId, PaymentAmount, PaymentDate)
                VALUES (@DebtId, @PaymentAmount, @PaymentDate);";

            using SqlConnection connection = new SqlConnection(connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DebtId", payment.DebtId);
            command.Parameters.AddWithValue("@PaymentAmount", payment.PaymentAmount);
            command.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate.Date);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void UpdateDebtAmountPaid(int debtId, decimal paymentAmount)
        {
            const string query = @"
                UPDATE Debts
                SET AmountPaid = AmountPaid + @PaymentAmount
                WHERE DebtId = @DebtId;";

            using SqlConnection connection = new SqlConnection(connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DebtId", debtId);
            command.Parameters.AddWithValue("@PaymentAmount", paymentAmount);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void DeleteDebt(int debtId)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                using SqlCommand deletePayments = new SqlCommand(
                    "DELETE FROM DebtPayments WHERE DebtId = @DebtId;",
                    connection,
                    transaction);
                deletePayments.Parameters.AddWithValue("@DebtId", debtId);
                deletePayments.ExecuteNonQuery();

                using SqlCommand deleteDebt = new SqlCommand(
                    "DELETE FROM Debts WHERE DebtId = @DebtId;",
                    connection,
                    transaction);
                deleteDebt.Parameters.AddWithValue("@DebtId", debtId);
                deleteDebt.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public Debt? GetDebtById(int debtId)
        {
            const string query = @"
                SELECT DebtId, Name, Type, OriginalAmount, InterestRate, AmountPaid, DueDate
                FROM Debts
                WHERE DebtId = @DebtId;";

            using SqlConnection connection = new SqlConnection(connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DebtId", debtId);

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return ReadDebt(reader);
            }

            return null;
        }

        private void CreateDatabaseAndTables()
        {
            Exception? lastException = null;

            foreach (string masterConnectionString in serverConnectionStrings)
            {
                try
                {
                    using SqlConnection masterConnection = new SqlConnection(masterConnectionString);
                    using SqlCommand createDatabase = new SqlCommand(
                        $"IF DB_ID(N'{DatabaseName}') IS NULL CREATE DATABASE [{DatabaseName}];",
                        masterConnection);

                    masterConnection.Open();
                    createDatabase.ExecuteNonQuery();

                    SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(masterConnectionString)
                    {
                        InitialCatalog = DatabaseName
                    };

                    connectionString = builder.ConnectionString;
                    CreateTables();
                    return;
                }
                catch (Exception ex)
                {
                    lastException = ex;
                }
            }

            throw new InvalidOperationException(
                "Could not connect to SQL Server Express or LocalDB. Please make sure SQL Server is installed and running.",
                lastException);
        }

        private void CreateTables()
        {
            const string createDebtsTable = @"
                IF OBJECT_ID(N'Debts', N'U') IS NULL
                BEGIN
                    CREATE TABLE Debts
                    (
                        DebtId INT IDENTITY(1,1) PRIMARY KEY,
                        Name NVARCHAR(100) NOT NULL,
                        Type NVARCHAR(20) NOT NULL,
                        OriginalAmount DECIMAL(18,2) NOT NULL,
                        InterestRate DECIMAL(5,2) NOT NULL,
                        AmountPaid DECIMAL(18,2) NOT NULL DEFAULT 0,
                        DueDate DATE NOT NULL
                    );
                END;";

            const string createPaymentsTable = @"
                IF OBJECT_ID(N'DebtPayments', N'U') IS NULL
                BEGIN
                    CREATE TABLE DebtPayments
                    (
                        PaymentId INT IDENTITY(1,1) PRIMARY KEY,
                        DebtId INT NOT NULL,
                        PaymentAmount DECIMAL(18,2) NOT NULL,
                        PaymentDate DATE NOT NULL,
                        CONSTRAINT FK_DebtPayments_Debts
                            FOREIGN KEY (DebtId) REFERENCES Debts(DebtId)
                    );
                END;";

            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            using SqlCommand debtsCommand = new SqlCommand(createDebtsTable, connection);
            debtsCommand.ExecuteNonQuery();

            using SqlCommand paymentsCommand = new SqlCommand(createPaymentsTable, connection);
            paymentsCommand.ExecuteNonQuery();
        }

        private static Debt ReadDebt(SqlDataReader reader)
        {
            return new Debt
            {
                DebtId = Convert.ToInt32(reader["DebtId"]),
                Name = reader["Name"].ToString() ?? string.Empty,
                Type = reader["Type"].ToString() ?? string.Empty,
                OriginalAmount = Convert.ToDecimal(reader["OriginalAmount"]),
                InterestRate = Convert.ToDecimal(reader["InterestRate"]),
                AmountPaid = Convert.ToDecimal(reader["AmountPaid"]),
                DueDate = Convert.ToDateTime(reader["DueDate"])
            };
        }
    }
}
