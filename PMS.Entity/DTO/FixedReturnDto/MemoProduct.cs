using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO.FixedReturnDto
{
    public class MemoProduct
    {
        public int SN { get; set; }
        public string Name { get; set; }
        public decimal InvestmentAmount { get; set; }
        public double AMC { get; set; }
        public double GuaranteedRate { get; set; }
        public string ReturnPayableBasis { get; set; }
        public string LockInPeriod { get; set; }
        public decimal ExitLoad { get; set; }
        public string ProfitWithdrawlOption { get; set; }
    }
 
    public class MemoClientPortFolio
    {
        public int SN { get; set; }
        public string Name { get; set; }
        public decimal InvestmentAmount { get; set; }
        public string Bank { get; set; }
        public string NatureofInvestment { get; set; }
        public string GuaranteedRateofReturn { get; set; }
        public string BankClass { get; set; }
        public string ResourceManager { get; set; }
        public string BranchName { get; set; }
        public string AccountNumber { get; set; }
        public DateTime FdStartDate { get; set; }
        public string ReferredBy { get; set; }
    }


}
