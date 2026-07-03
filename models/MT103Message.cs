public class MT103Message
{
    public long Id { get; set; }

    public string? RawMessage { get; set; }
    public DateTime ReceivedAtUtc { get; set; }

    public string? SendersReference { get; set; }        
    public string? TimeIndication { get; set; }           
    public string? BankOperationCode { get; set; }      
    public string? InstructionCode { get; set; }          
    public string? TransactionTypeCode { get; set; }     
    public string? ValueDateCurrencyAmount { get; set; }  
    public string? InstructedCurrencyAmount { get; set; }
    public string? ExchangeRate { get; set; }              
    public string? OrderingCustomer { get; set; }        
    public string? SendingInstitution { get; set; }       
    public string? OrderingInstitution { get; set; }       
    public string? SendersCorrespondent { get; set; }     
    public string? ReceiversCorrespondent { get; set; }   
    public string? ThirdReimbursementInstitution { get; set; } 
    public string? IntermediaryInstitution { get; set; }  
    public string? AccountWithInstitution { get; set; }    
    public string? BeneficiaryCustomer { get; set; }       
    public string? RemittanceInformation { get; set; }     
    public string? DetailsOfCharges { get; set; }          
    public string? SendersCharges { get; set; }            
    public string? ReceiversCharges { get; set; }           
    public string? SenderToReceiverInformation { get; set; } 
    public string? RegulatoryReporting { get; set; }        

}