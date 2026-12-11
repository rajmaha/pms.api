using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class VoucherApiMapping
    {
        public static VoucherApiDto ToAPIDto(this VoucherDto voucher)
        {
            if (voucher is null)
                return null;

            var voucherInfo = new VoucherApiDto();
            voucherInfo.VoucherID = voucher.Id;
            voucherInfo.VoucherDate = voucher.TransactionDate.Date.ToShortDateString();
            voucherInfo.ReferenceNum = voucher.ReferenceNo;
            voucherInfo.Notes = voucher.Remarks;
            voucherInfo.voucherDetails = new List<VoucherDetailsApiDto>();
           
            foreach (var VoucherApiDetails in voucher.VoucherDetails)
            {
                var voucherDetails = new VoucherDetailsApiDto();
                voucherDetails.VoucherDetailID = VoucherApiDetails.Id;
                voucherDetails.AccountCode = VoucherApiDetails.AccountCode;
                voucherDetails.AccountName = VoucherApiDetails.AccountName;
                voucherDetails.Narration = VoucherApiDetails.Narration;
                voucherDetails.ReferenceNumber = voucher.ReferenceNo;
                voucherDetails.Debit = VoucherApiDetails.DrAmount;
                voucherDetails.Credit = VoucherApiDetails.CrAmount;
                voucherInfo.voucherDetails.Add(voucherDetails);
            }

            return voucherInfo;
        }
    }
}
