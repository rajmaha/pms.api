using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public class CustomerTransactionAmountCalculate
    {
        decimal billAmount = 0;
        decimal minimunCommissionAmount = 25;
        public decimal Calculate(decimal Amount, decimal BrokerCommission, decimal SeboCommission, decimal DpAmount, string shareType, int IsDpAdd, string BuySellType , decimal CapitalGainTax)
        {

            if (BrokerCommission < minimunCommissionAmount)
                BrokerCommission = minimunCommissionAmount;

            switch (BuySellType)
            {
                case "Buy":
                    return CalculateBuyBillAmount(Amount, BrokerCommission, SeboCommission, DpAmount, IsDpAdd);
                case "Sell":
                    return CalculateSellBillAmount(Amount, BrokerCommission, SeboCommission, CapitalGainTax);
                default:
                    return 0;
            }
        }

        public decimal CalculateBuyBillAmount(decimal Amount, decimal BrokerCommission, decimal SeboCommission, decimal DpAmount, int IsDpAdd)
        {

            if (IsDpAdd == 0)
            {
                billAmount = Amount + BrokerCommission + SeboCommission;
            }
            else
            {
                billAmount = Amount + BrokerCommission + SeboCommission + DpAmount;
            }

            return billAmount;
        }

        public decimal CalculateSellBillAmount(decimal Amount, decimal BrokerCommission, decimal SeboCommission, decimal CapitalGainTax)
        {
            billAmount = Amount - BrokerCommission - SeboCommission - CapitalGainTax;

            return billAmount;
        }
    }
}
