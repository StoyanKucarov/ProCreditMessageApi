using System.Text;
using System.Text.RegularExpressions;

public class MT103Parser{

    private static readonly Regex TaglineRegex =
        new(@"^:(?<tag>[0-9]{2}[A-Z]?):", RegexOptions.Compiled);

    // Takes the raw SWIFT text off the wire and turns it into a proper MT103Message.
    public MT103Message Parse(string rawMessage){
        var body = BlockSplitter.ExtractBlock4(rawMessage);
        var fields = SplitIntoFields(body);

        var message = new MT103Message{
            RawMessage = rawMessage,
            ReceivedAtUtc = DateTime.UtcNow
        };
    
    
    foreach(var (tag, value) in fields){
        switch(tag)
        {
            case "20":
                message.SendersReference = value;
                break;
           case "13C":
                message.TimeIndication = value;
                break;
            case "23B":
                message.BankOperationCode = value;
                break;
            case "23E":
                message.InstructionCode = value;
                break;
            case "26T":
                message.TransactionTypeCode = value;
                break;
            case "32A":
                message.ValueDateCurrencyAmount = value;
                break;
            case "33B":
                message.InstructedCurrencyAmount = value;
                break;
            case "36":
                message.ExchangeRate = value;
                break;
            case "50A":
            case "50F":
            case "50K":
                message.OrderingCustomer = value;
                break;
            case "51A":
                message.SendingInstitution = value;
                break;
            case "52A":
            case "52D":
                message.OrderingInstitution = value;
                break;
            case "53A":
            case "53B":
            case "53D":
                message.SendersCorrespondent = value;
                break;
            case "54A":
            case "54B":
            case "54D":
                message.ReceiversCorrespondent = value;
                break;
            
            case "55A":
            case "55B":
            case "55D":
                message.ThirdReimbursementInstitution = value;
                break;

            case "56A":
            case "56C":
            case "56D":
                message.IntermediaryInstitution = value;
                break;
          
            case "57A":
            case "57B":
            case "57C":
            case "57D":
                message.AccountWithInstitution = value;
                break;
            case "59":
            case "59A":
            case "59F":
                message.BeneficiaryCustomer = value;
                break;

            case "70": 
                message.RemittanceInformation = value;
                break;
            case "71A":
                message.DetailsOfCharges = value;
                break;
            case "71F":
                message.SendersCharges = value;
                break;
            case "71G":
                message.ReceiversCharges = value;
                break;
            case "72":
                message.SenderToReceiverInformation = value;
                break;
            case "77B":
                message.RegulatoryReporting = value;
                break;
            default:
                break;

        }
    }
    Validate(message);
    return message;

    }

    // Walks the block 4 body line by line and groups everything under its field tag.
    private static List<(string tag, string value)> SplitIntoFields(string body){
       var lines = body.Replace("\r\n", "\n").Split('\n');
       var res = new List<(string, string)>();

       string? currTag = null;
       StringBuilder? currValue = null;

       foreach(var line in lines)
        {
            var match = TaglineRegex.Match(line);
            if (match.Success)
            {
                if(currTag != null)
                {
                    res.Add((currTag, currValue!.ToString().TrimEnd()));
                }
                currTag = match.Groups["tag"].Value;
                currValue = new StringBuilder(line[match.Length..]);
            }
            else if(currTag != null)
            {
                if (currValue!.Length > 0) currValue.Append('\n');
                currValue.Append(line);            
            }
        
        }

        if(currTag != null)
        {
            res.Add((currTag, currValue!.ToString().TrimEnd()));
        }
        return res;
    }

    // Makes sure the message actually has the fields we can't live without before we save it.
    private static void Validate(MT103Message message)
    {
        var missing = new List<string>();
        if(string.IsNullOrWhiteSpace(message.SendersReference)) missing.Add("20");
        if(string.IsNullOrWhiteSpace(message.BankOperationCode)) missing.Add("23B");
        if(string.IsNullOrWhiteSpace(message.ValueDateCurrencyAmount)) missing.Add("32A");
        if(string.IsNullOrWhiteSpace(message.OrderingCustomer)) missing.Add("50A");
        if(string.IsNullOrWhiteSpace(message.BeneficiaryCustomer)) missing.Add("59A");
        if(string.IsNullOrWhiteSpace(message.DetailsOfCharges)) missing.Add("71A");
        
        if(missing.Count > 0)
        {
            throw new InvalidDataException($"Missing required fields: {string.Join(", ", missing)}");
        }

    }

}