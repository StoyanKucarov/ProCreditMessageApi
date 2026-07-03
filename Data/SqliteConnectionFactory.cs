using Microsoft.Data.Sqlite;

public class SqliteConnectionFactory
{
    private readonly string _connectionString;

    public SqliteConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Mt103Db")
            ?? "Data Source=mt103.db";
    }

    // Opens a fresh connection to the sqlite db — caller is expected to dispose it.
    public SqliteConnection CreateConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

     // Creates the messages table if it doesn't already exist, so we can start fresh on a new machine.
     public void EnsureSchema()
    {
        using var connection = CreateConnection();
        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Mt103Messages (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                RawMessage TEXT NOT NULL,
                ReceivedAtUtc TEXT NOT NULL,
                SendersReference TEXT,
                TimeIndication TEXT,
                BankOperationCode TEXT,
                InstructionCode TEXT,
                TransactionTypeCode TEXT,
                ValueDateCurrencyAmount TEXT,
                InstructedCurrencyAmount TEXT,
                ExchangeRate TEXT,
                OrderingCustomer TEXT,
                SendingInstitution TEXT,
                OrderingInstitution TEXT,
                SendersCorrespondent TEXT,
                ReceiversCorrespondent TEXT,
                ThirdReimbursementInstitution TEXT,
                IntermediaryInstitution TEXT,
                AccountWithInstitution TEXT,
                BeneficiaryCustomer TEXT,
                RemittanceInformation TEXT,
                DetailsOfCharges TEXT,
                SendersCharges TEXT,
                ReceiversCharges TEXT,
                SenderToReceiverInformation TEXT,
                RegulatoryReporting TEXT
            );
            """;
        cmd.ExecuteNonQuery();
    }
}