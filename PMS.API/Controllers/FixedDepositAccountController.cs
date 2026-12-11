using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using OfficeOpenXml.Table;
using PMS.API.Infrastructure;
using PMS.Entity.DTO.FixedReturnDto;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class FixedDepositAccountController : Controller
    {

        private IFixedDepositAccountSevice _fixedDepositAccountSevice;

        public FixedDepositAccountController(IFixedDepositAccountSevice fixedDepositAccountSevice)
        {
            _fixedDepositAccountSevice = fixedDepositAccountSevice;
        }

        [HttpGet]
        public async Task<IActionResult> GetFixedDepositAccount(int? clientId, DateTime? fdCreatedDate, DateTime? fdMaturityDate, int? bfiBankId, int? bfiForInterestID, int? bfiBranchId, int pageSize, int pageNo)
        {
            var fixedDepositAccountList = await _fixedDepositAccountSevice.GetAllFixedDepositAccount(clientId, fdCreatedDate, fdMaturityDate, bfiBankId, bfiForInterestID, bfiBranchId, pageSize, pageNo);
            if (fixedDepositAccountList == null)
            {
                return NotFound();
            }

            return Ok(fixedDepositAccountList);
        }

        [HttpGet]
        [Route("IpsFundTransfer")]
        public async Task<IActionResult> GetIpsFundTransfer(int bfiId,int bfiBranchId)
        {
            var fixedDepositAccountList = await _fixedDepositAccountSevice.GetIpsFundTransfer(bfiId,bfiBranchId);
            if (fixedDepositAccountList == null)
            {
                return NotFound();
            }

            return Ok(fixedDepositAccountList);
        }



        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetFixedDepositAccountById(int id)
        {
            var fixedDepositAccount = await _fixedDepositAccountSevice.GetFixedDepositAccountById(id);
            if (fixedDepositAccount == null)
            {
                return NotFound();
            }

            return Ok(fixedDepositAccount);
        }

        /*
                [HttpGet]
                [Route("Search")]
                public async Task<IActionResult> SearchFixedDepositAccount(int? relationManagerId, DateTime? fdCreatedDate, int? bfiForInterestID, int? bfiBankId, int pageSize, int pageNo)
                {
                    var fixedDepositAccount = await _fixedDepositAccountSevice.SearchFixedDepositAccount(relationManagerId, fdCreatedDate, bfiForInterestID, bfiBankId, pageSize, pageNo);
                    if(fixedDepositAccount == null)
                    {
                        return NotFound();
                    }

                    return Ok(fixedDepositAccount);
                }
        */
        [HttpPost]
        [Route("")]
        public async Task<IActionResult> SaveFixedDepositAccount([FromBody] FixedDepositAccountDto fixedDepositAccountDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            //checking bfiLimit
            var modelStateLimit = await _fixedDepositAccountSevice.CheckBfiLimit(fixedDepositAccountDto.BfiId, fixedDepositAccountDto.InvestmentAmount, null);
            ModelState.Merge(modelStateLimit);
            if (ModelState.IsValid)
            {
                var fixedDepositAccount = await _fixedDepositAccountSevice.SaveFixedDepositAccount(fixedDepositAccountDto);
                return Ok(fixedDepositAccount);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateFixedDepositAccount(int id, [FromBody] FixedDepositAccountDto fixedDepositAccountDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            //checking bfiLimit
            var modelStateLimit = await _fixedDepositAccountSevice.CheckBfiLimit(fixedDepositAccountDto.BfiId, fixedDepositAccountDto.InvestmentAmount, id);
            ModelState.Merge(modelStateLimit);

            if (ModelState.IsValid)
            {
                var fixedDepositAccount = await _fixedDepositAccountSevice.UpdateFixedDepositAccount(id, fixedDepositAccountDto);
                return Ok(fixedDepositAccount);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteFixedDepositAccount(int id, string deleteRemarks)
        {
            var result = await _fixedDepositAccountSevice.DeleteFixedDepositAccount(id, deleteRemarks);
            return Ok(result);
        }


        [HttpGet]
        [Route("GetBfiReport")]
        public async Task<IActionResult> GetBFIReport(int pageSize, int pageNo, int? BfiId, int? BfiBranchId, string BfiName, string BfiBranchName)
        {
            var result = await _fixedDepositAccountSevice.GetBFIReport(pageSize, pageNo,BfiId,BfiBranchId,BfiName,BfiBranchName);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }


        [HttpGet]
        [Route("GetExpirationReport")]
        public async Task<IActionResult> GetExpirationReport(int pageSize, int pageNo, int? clientId, DateTime? From, DateTime? To)
        {
            var result = await _fixedDepositAccountSevice.GetExpirationReport(pageSize, pageNo,clientId,From,To);
            if (result == null)
            {
                return NoContent();
            }
            return Ok(result);
        }


        [HttpGet]
        [Route("GetFDInterestDetailsSolo")]
        public async Task<IActionResult> GetFDInterestCalculationClient(int id, DateTime? StartDate, DateTime? EndDate)
        {
            var result = await _fixedDepositAccountSevice.GetInterestClientWiseSolo(id, StartDate, EndDate);
            if (result == null)
            {
                return NoContent();
            }
            return Ok(result);
        }


        /*
        [HttpGet]
        [Route("GetFDInterestDetails")]
        public async Task<IActionResult> GetFDInterestCalculation(int pageSize, int pageNo)
        {
            var result = await _fixedDepositAccountSevice.GetFDInterestDetails(pageSize, pageNo);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet]
        [Route("GetFDInterestDetailsReferred")]
        public async Task<IActionResult> GetFDInterestCalculationReferred(int pageSize, int pageNo)
        {
            var result = await _fixedDepositAccountSevice.GetFDInterestDetailsReferenceBranchOnly(pageSize, pageNo);
            return  Ok(result);
        }
        */

        [HttpGet]
        [Route("GetFRReceipt")]
        public async Task<IActionResult> GetFRReceipt(int id)
        {
            var result = await _fixedDepositAccountSevice.GetFRReceipt(id);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetMemoReport")]
        public async Task<IActionResult> GetMemoReport(int BfiId, int ClientId, string AccountNumber)
        {
            var result = await _fixedDepositAccountSevice.GetMemoData(BfiId, ClientId, AccountNumber);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetFdAccountList")]
        public async Task<IActionResult> GetFdAccountList()
        {
            var result = await _fixedDepositAccountSevice.GetAllFixedDepositAccount();
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet]
        [Route("ExportExcelInterestSolo")]
        public async Task<IActionResult> ExportExcelInterest(int id, DateTime? StartDate, DateTime? EndDate)
        {
            var data = await _fixedDepositAccountSevice.GetInterestClientWiseSolo(id, StartDate, EndDate);
            if (data is null)
                return NotFound();

            var stream = new MemoryStream();
            using (var package = new ExcelPackage(stream))
            {
                var workSheet = package.Workbook.Worksheets.Add("InterestSolo");
                workSheet.Row(3).Style.Font.Bold = true;
                workSheet.Cells[3, 1].Value = "S.N";
                workSheet.Cells[3, 2].Value = "Client Name";
                workSheet.Cells[3, 3].Value = "Investment Amount";
                workSheet.Cells[3, 4].Value = "Placement Bank";
                workSheet.Cells[3, 5].Value = "FD Opening Date";
                workSheet.Cells[3, 6].Value = "Interest Rate(%)";
                workSheet.Cells[3, 7].Value = "Payable Date";
                workSheet.Cells[3, 8].Value = "Tenure";
                workSheet.Cells[3, 9].Value = "Account # with Nabil";
                workSheet.Cells[3, 10].Value = "FD Account No.";
                workSheet.Cells[3, 11].Value = "Interest Start Date";
                workSheet.Cells[3, 12].Value = "Interest End Date";
                workSheet.Cells[3, 13].Value = "Days in #(up to FD Maturity)";

                //merging one cell up
                workSheet.Cells[2, 14].Value = "Calculation as per Bank's FD Rate";
                workSheet.Cells[2, 14].Style.Font.Bold = true;
                workSheet.Cells[2, 14].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                workSheet.Cells[2, 14, 2, 16].Merge = true;
                workSheet.Cells[2, 14, 2, 16].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                workSheet.Cells[2, 14, 2, 16].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                workSheet.Cells[2, 14, 2, 16].Style.Border.Right.Style = ExcelBorderStyle.Thin;


                workSheet.Cells[3, 14].Value = "Bank interest Gross";
                workSheet.Cells[3, 15].Value = "BankTDS";
                workSheet.Cells[3, 16].Value = "Bank Interest Net";

                workSheet.Cells[3, 17].Value = "Guranteed Return";
                workSheet.Cells[3, 18].Value = "Referring Branch";


                //merging one cell up
                workSheet.Cells[2, 19].Value = "Calculation as per Guaranteed Return";
                workSheet.Cells[2, 19].Style.Font.Bold = true;
                workSheet.Cells[2, 19].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                workSheet.Cells[2, 19, 2, 21].Merge = true;
                workSheet.Cells[2, 19, 2, 21].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                workSheet.Cells[2, 19, 2, 21].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                workSheet.Cells[2, 19, 2, 21].Style.Border.Right.Style = ExcelBorderStyle.Thin;

                workSheet.Cells[3, 19].Value = "Gross Int.Payable";
                workSheet.Cells[3, 20].Value = "TDS";
                workSheet.Cells[3, 21].Value = "Net Int.Payable";

                workSheet.Cells[3, 22].Value = "Total Income";
                workSheet.Cells[3, 23].Value = "SEBON Commission";
                workSheet.Cells[3, 24].Value = "Net Commission";
                workSheet.Cells[3, 25].Value = "Share of NI";
                workSheet.Cells[3, 26].Value = "Share of Branch";

                int recordIndex = 4;
                foreach (var item in data.InterestCalculationSoloDetails)
                {
                    workSheet.Cells[recordIndex, 1].Value = item.SN;
                    workSheet.Cells[recordIndex, 2].Value = item.NameofClient;
                    workSheet.Cells[recordIndex, 3].Value = string.Format("{0:#,#.00}", item.InvestmentAmount);
                    workSheet.Cells[recordIndex, 4].Value = item.PlacementBank;
                    workSheet.Cells[recordIndex, 5].Value = item.FDOpeningDate.ToString("MMM dd, yyyy");
                    workSheet.Cells[recordIndex, 6].Value = item.InterestRate;
                    workSheet.Cells[recordIndex, 7].Value = item.PayableDate.ToString("MMM dd, yyyy");
                    workSheet.Cells[recordIndex, 8].Value = item.Tenure;
                    workSheet.Cells[recordIndex, 9].Value = item.AccountwithNabil;
                    workSheet.Cells[recordIndex, 10].Value = item.FdAccountNumber;
                    workSheet.Cells[recordIndex, 11].Value = item.InterestStartDate.ToString("MMM dd, yyyy"); ;
                    workSheet.Cells[recordIndex, 12].Value = item.InterestEndDate.ToString("MMM dd, yyyy"); ;
                    workSheet.Cells[recordIndex, 13].Value = item.DaysInUptoFDMaturity;
                    workSheet.Cells[recordIndex, 14].Value = string.Format("{0:#,#.00}", item.BankInterestGross);
                    workSheet.Cells[recordIndex, 15].Value = string.Format("{0:#,#.00}", item.BankTDS);
                    workSheet.Cells[recordIndex, 16].Value = string.Format("{0:#,#.00}", item.BankInterestNet);
                    workSheet.Cells[recordIndex, 17].Value = item.GuranteedReturn;
                    workSheet.Cells[recordIndex, 18].Value = item.ReferringBranch;
                    workSheet.Cells[recordIndex, 19].Value = string.Format("{0:#,#.00}", item.GrossInterestPayable);
                    workSheet.Cells[recordIndex, 20].Value = string.Format("{0:#,#.00}", item.TDS);
                    workSheet.Cells[recordIndex, 21].Value = item.NetInterestPayable > 0 ? string.Format("{0:#,#.00}", item.NetInterestPayable) : item.NetInterestPayable;
                    workSheet.Cells[recordIndex, 22].Value = item.TotalIncome > 0 ? string.Format("{0:#,#.00}", item.TotalIncome) : item.TotalIncome;
                    workSheet.Cells[recordIndex, 23].Value = item.SebonCommission > 0 ? string.Format("{0:#,#.00}", item.SebonCommission) : item.SebonCommission;
                    workSheet.Cells[recordIndex, 24].Value = item.NetCommission > 0 ? string.Format("{0:#,#.00}", item.NetCommission) : item.NetCommission;
                    workSheet.Cells[recordIndex, 25].Value = item.ShareofNI > 0 ? string.Format("{0:#,#.00}", item.ShareofNI) : item.ShareofNI;
                    workSheet.Cells[recordIndex, 26].Value = item.ShareofBranch > 0 ? string.Format("{0:#,#.00}", item.ShareofBranch) : item.ShareofBranch;
                    recordIndex++;
                }

                workSheet.Cells[$"A{3}:Z{recordIndex - 1}"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                workSheet.Cells[$"A{3}:Z{recordIndex - 1}"].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                workSheet.Cells[$"A{3}:Z{recordIndex - 1}"].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                workSheet.Cells[$"A{3}:Z{recordIndex - 1}"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                recordIndex++;
                var r1 = recordIndex;
                recordIndex++;
                workSheet.Cells[recordIndex, 2, recordIndex, 3].Merge = true;
                workSheet.Cells[recordIndex, 2].Value = data.InterestCalculationSoloDetails.FirstOrDefault().NameofClient;
                workSheet.Cells[recordIndex, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                workSheet.Row(recordIndex).Style.Font.Bold = true;
                workSheet.Row(recordIndex).Style.Font.UnderLine = true;

                recordIndex++;
                workSheet.Cells[recordIndex, 2].Value = "Principal Amount";
                workSheet.Cells[recordIndex, 3].Value = string.Format("{0:#,#.00}", data.InterestCalculationSoloSummary.PrincipalAmount);
                recordIndex++;
                workSheet.Cells[recordIndex, 2].Value = "Net Interest";
                workSheet.Cells[recordIndex, 3].Value = string.Format("{0:#,#.00}", data.InterestCalculationSoloSummary.Interest);
                recordIndex++;
                workSheet.Cells[recordIndex, 2].Value = "Total";
                workSheet.Cells[recordIndex, 3].Value = string.Format("{0:#,#.00}", data.InterestCalculationSoloSummary.Total);
                workSheet.Row(recordIndex).Style.Font.Bold = true;
                recordIndex++;
                workSheet.Cells[recordIndex, 2].Value = "Less:";
                recordIndex++;
                workSheet.Cells[recordIndex, 2].Value = "ExitLoad";
                workSheet.Cells[recordIndex, 3].Value = data.InterestCalculationSoloSummary.ExitLoad;
                recordIndex++;
                workSheet.Cells[recordIndex, 2].Value = "Net Payable(NPR)";
                workSheet.Cells[recordIndex, 3].Value = string.Format("{0:#,#.00}", data.InterestCalculationSoloSummary.NetPayableNPR);
                workSheet.Row(recordIndex).Style.Font.Bold = true;
                var r2 = recordIndex;

                workSheet.Cells[$"B{r1}:C{r2}"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                workSheet.Cells[$"B{r1}:C{r2}"].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                workSheet.Cells[$"B{r1}:C{r2}"].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                workSheet.Cells[$"B{r1}:C{r2}"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                workSheet.Cells[recordIndex, 3].Style.Border.Bottom.Style = ExcelBorderStyle.Double;

                workSheet.Cells[workSheet.Dimension.Address].AutoFitColumns();
                package.Save();
            }
            stream.Position = 0;
            string excelName = $"Interest Calculation Sheet_{data.InterestCalculationSoloDetails.FirstOrDefault().NameofClient}._{DateTime.Now.ToShortDateString()}.xlsx";
            return File(stream, "application/octet-stream", excelName);
        }


    }
}
