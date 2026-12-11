using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.Infrastructure
{
    public enum EditDeleteHistoryModules
    {
        ClientKycPersonal = 1,
        ClientKycAddress = 2,
        ClientKycAbroad = 3,
        ClientKycOccupation = 4,
        ClientKycBankAccount = 5,
        ClientKycDocument = 6,

        InstitutionKycPersonal = 7,
        InsititutionKycAddress = 8,

        BrokerSetup = 9,
        ChargeSetup = 10,
        ProductSetup = 11,
        ChargeRateSetup = 12,
        TransactionTypeSetup = 13,
        ClientnBrokerMappingSetup = 14,

        PortfolioAccount = 15,
        PortfolioProduct=16,
        PortfolioTransactions=17,

        Bill = 18,
        BillPayment = 19,

        FloorSheet=20,

        Company=21,
        User=22,
        Receipt=23,
        OrderSheet=24,

        Bank=25,
        FixedDepositAccount=25,
        Appsettings=25,

        BankAssessmentParameter=26,
        BFIBankAccount=27,

        BFIFDLimit=28,
    }
}
