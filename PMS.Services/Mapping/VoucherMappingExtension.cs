using PMS.Data.Migrations;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class VoucherMappingExtension
    {
        public static VoucherDto ToDto(this Voucher voucher)
        {
            if (voucher is null)
                return null;

            var voucherInfo = new VoucherDto();
            {
                voucherInfo.Id = voucher.Id;
                voucherInfo.FiscalYearId = voucher.FiscalYearId;
                voucherInfo.ReferenceNo = voucher.ReferenceNo;
                voucherInfo.VoucherNo = voucher.VoucherNo;
                voucherInfo.Amount = voucher.Amount;
                voucherInfo.Remarks = voucher.Remarks;
                voucherInfo.IsActive = voucher.IsActive;
                voucherInfo.PortfolioTransactionId = voucher.PortfolioTransactionId;
                voucherInfo.TransactionDate = voucher.TransactionDate;
                voucherInfo.JournalVoucherType = voucher.JournalVoucherType;
                voucherInfo.VoucherDetails = voucher.VoucherDetails.Select(v => v.ToDto()).ToList();

            }
            return voucherInfo;
        }

        public static Voucher ToEntity(this VoucherDto voucher)
        {
            if (voucher is null)
                return null;

            var voucherInfo = new Voucher();
            {
                voucherInfo.Id = voucher.Id;
                voucherInfo.FiscalYearId = voucher.FiscalYearId;
                voucherInfo.ReferenceNo = voucher.ReferenceNo;
                voucherInfo.VoucherNo = voucher.VoucherNo;
                voucherInfo.Amount = voucher.Amount;
                voucherInfo.Remarks = voucher.Remarks;
                voucherInfo.IsActive = voucher.IsActive;
                voucherInfo.TransactionDate = voucher.TransactionDate;
                voucherInfo.JournalVoucherType = voucher.JournalVoucherType;
                voucherInfo.ResponseVoucherId = voucher.ResponseVoucherId;
                voucherInfo.PortfolioTransactionId = voucher.PortfolioTransactionId;
                voucherInfo.VoucherDetails = voucher.VoucherDetails.Select(v => v.ToEntity()).ToList();

            }
            return voucherInfo;
        }


        public static VoucherDetails ToEntity(this VoucherDetailsDto voucherDetailsDto)
        {

            if (voucherDetailsDto is null)
                return null;

            var VoucherInfo = new VoucherDetails
            {
                Id = voucherDetailsDto.Id,
                VoucherId = voucherDetailsDto.VoucherId,
                AccountHeadId = voucherDetailsDto.AccountHeadId,
                DrAmount = voucherDetailsDto.DrAmount,
                CrAmount = voucherDetailsDto.CrAmount,
                Narration = voucherDetailsDto.Narration,
                FloorSheetImportId = voucherDetailsDto.FloorSheetImportId,
                ClientId = voucherDetailsDto.ClientId,
                BillNo = voucherDetailsDto.BillNo,
                IsActive = voucherDetailsDto.IsActive,
            };
            return VoucherInfo;
        }


        public static VoucherDetailsDto ToDto(this VoucherDetails voucheDetails)
        {

            if (voucheDetails is null)
                return null;

            var VoucherInfo = new VoucherDetailsDto
            {
                Id = voucheDetails.Id,
                VoucherId = voucheDetails.VoucherId,
                AccountHeadId = voucheDetails.AccountHeadId,
                DrAmount = voucheDetails.DrAmount,
                CrAmount = voucheDetails.CrAmount,
                Narration = voucheDetails.Narration,
                FloorSheetImportId = voucheDetails.FloorSheetImportId,
                ClientId = voucheDetails.ClientId,
                BillNo = voucheDetails.BillNo,
                IsActive = voucheDetails.IsActive,
            };
            return VoucherInfo;
        }

        public static VoucherDetailsDto ToNewObject(this VoucherDetailsDto voucherDetailDto)
        {

            if (voucherDetailDto is null)
                return null;

            var VoucherInfo = new VoucherDetailsDto
            {
                Id = voucherDetailDto.Id,
                VoucherId = voucherDetailDto.VoucherId,
                AccountHeadId = voucherDetailDto.AccountHeadId,
                DrAmount = voucherDetailDto.DrAmount,
                CrAmount = voucherDetailDto.CrAmount,
                Narration = voucherDetailDto.Narration,
                FloorSheetImportId = voucherDetailDto.FloorSheetImportId,
                ClientId = voucherDetailDto.ClientId,
                BillNo = voucherDetailDto.BillNo,
                IsActive = voucherDetailDto.IsActive,
                AccountCode=voucherDetailDto.AccountCode,
                AccountName=voucherDetailDto.AccountName
            };
            return VoucherInfo;
        }

    }
}
