
using Microsoft.Data.Sqlite;

public class Repository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public Repository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // Saves a parsed message to the db and hands back the id it was given.
    public long Insert(MT103Message m)
    {
        using var connection = _connectionFactory.CreateConnection();
        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Mt103Messages
                (RawMessage, ReceivedAtUtc, SendersReference, TimeIndication, BankOperationCode,
                InstructionCode, TransactionTypeCode, ValueDateCurrencyAmount, InstructedCurrencyAmount,
                ExchangeRate, OrderingCustomer, SendingInstitution, OrderingInstitution,
                SendersCorrespondent, ReceiversCorrespondent, ThirdReimbursementInstitution,
                IntermediaryInstitution, AccountWithInstitution, BeneficiaryCustomer,
                RemittanceInformation, DetailsOfCharges, SendersCharges, ReceiversCharges,
                SenderToReceiverInformation, RegulatoryReporting)
            VALUES
                ($rawMessage, $receivedAtUtc, $sendersReference, $timeIndication, $bankOperationCode,
                $instructionCode, $transactionTypeCode, $valueDateCurrencyAmount, $instructedCurrencyAmount,
                $exchangeRate, $orderingCustomer, $sendingInstitution, $orderingInstitution,
                $sendersCorrespondent, $receiversCorrespondent, $thirdReimbursementInstitution,
                $intermediaryInstitution, $accountWithInstitution, $beneficiaryCustomer,
                $remittanceInformation, $detailsOfCharges, $sendersCharges, $receiversCharges,
                $senderToReceiverInformation, $regulatoryReporting);
            SELECT last_insert_rowid();
            """;

            cmd.Parameters.AddWithValue("$rawMessage", m.RawMessage ?? "");
            cmd.Parameters.AddWithValue("$receivedAtUtc", m.ReceivedAtUtc.ToString("O"));
            cmd.Parameters.AddWithValue("$sendersReference", (object?)m.SendersReference ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$timeIndication", (object?)m.TimeIndication ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$bankOperationCode", (object?)m.BankOperationCode ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$instructionCode", (object?)m.InstructionCode ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$transactionTypeCode", (object?)m.TransactionTypeCode ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$valueDateCurrencyAmount", (object?)m.ValueDateCurrencyAmount ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$instructedCurrencyAmount", (object?)m.InstructedCurrencyAmount ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$exchangeRate", (object?)m.ExchangeRate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$orderingCustomer", (object?)m.OrderingCustomer ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$sendingInstitution", (object?)m.SendingInstitution ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$orderingInstitution", (object?)m.OrderingInstitution ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$sendersCorrespondent", (object?)m.SendersCorrespondent ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$receiversCorrespondent", (object?)m.ReceiversCorrespondent ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$thirdReimbursementInstitution", (object?)m.ThirdReimbursementInstitution ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$intermediaryInstitution", (object?)m.IntermediaryInstitution ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$accountWithInstitution", (object?)m.AccountWithInstitution ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$beneficiaryCustomer", (object?)m.BeneficiaryCustomer ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$remittanceInformation", (object?)m.RemittanceInformation ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$detailsOfCharges", (object?)m.DetailsOfCharges ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$sendersCharges", (object?)m.SendersCharges ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$receiversCharges", (object?)m.ReceiversCharges ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$senderToReceiverInformation", (object?)m.SenderToReceiverInformation ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$regulatoryReporting", (object?)m.RegulatoryReporting ?? DBNull.Value);

            return (long)cmd.ExecuteScalar()!;
    }



    // Looks up one stored message by its id, or null if we don't have it.
    public MT103Message? GetById(long id)
    {
        using var connection = _connectionFactory.CreateConnection();
        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Mt103Messages WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

     // Grabs every stored message, newest first.
     public List<MT103Message> GetAll()
    {
        using var connection = _connectionFactory.CreateConnection();
        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Mt103Messages ORDER BY Id DESC";

        using var reader = cmd.ExecuteReader();
        var results = new List<MT103Message>();
        while (reader.Read()) results.Add(Map(reader));
        return results;
    }

      // Turns one database row back into an MT103Message object.
      private static MT103Message Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt64(r.GetOrdinal("Id")),
        RawMessage = r["RawMessage"] as string,
        ReceivedAtUtc = DateTime.Parse((string)r["ReceivedAtUtc"]),
        SendersReference = r["SendersReference"] as string,
        TimeIndication = r["TimeIndication"] as string,
        BankOperationCode = r["BankOperationCode"] as string,
        InstructionCode = r["InstructionCode"] as string,
        TransactionTypeCode = r["TransactionTypeCode"] as string,
        ValueDateCurrencyAmount = r["ValueDateCurrencyAmount"] as string,
        InstructedCurrencyAmount = r["InstructedCurrencyAmount"] as string,
        ExchangeRate = r["ExchangeRate"] as string,
        OrderingCustomer = r["OrderingCustomer"] as string,
        SendingInstitution = r["SendingInstitution"] as string,
        OrderingInstitution = r["OrderingInstitution"] as string,
        SendersCorrespondent = r["SendersCorrespondent"] as string,
        ReceiversCorrespondent = r["ReceiversCorrespondent"] as string,
        ThirdReimbursementInstitution = r["ThirdReimbursementInstitution"] as string,
        IntermediaryInstitution = r["IntermediaryInstitution"] as string,
        AccountWithInstitution = r["AccountWithInstitution"] as string,
        BeneficiaryCustomer = r["BeneficiaryCustomer"] as string,
        RemittanceInformation = r["RemittanceInformation"] as string,
        DetailsOfCharges = r["DetailsOfCharges"] as string,
        SendersCharges = r["SendersCharges"] as string,
        ReceiversCharges = r["ReceiversCharges"] as string,
        SenderToReceiverInformation = r["SenderToReceiverInformation"] as string,
        RegulatoryReporting = r["RegulatoryReporting"] as string
    };


}