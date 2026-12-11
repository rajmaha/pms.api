using Microsoft.AspNetCore.Mvc.Filters;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IVoucherDetailService
    {
        Task<VoucherDetails> UpdateVoucherDetail(int id, VoucherDetailsDto voucherDetailsDto);
        Task<bool> DeleteVoucherDetail(int voucherId);
        Task<VoucherDto> CreateVoucher(VoucherDto voucherDto);
    }
    public class VoucherDetailsService : IVoucherDetailService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IVoucherService _voucherService;
        private readonly IFiscalYearService _fiscalYearService;

        public VoucherDetailsService(IUnitOfWork unitOfWork, IVoucherService voucherService, IFiscalYearService fiscalYearService)
        {
            _unitOfWork = unitOfWork;
            _voucherService = voucherService;
            _fiscalYearService = fiscalYearService;
        }

        public async Task<VoucherDetails> UpdateVoucherDetail(int id, VoucherDetailsDto voucherDetailsDto)
        {
            var voucher = await _unitOfWork.VoucherDetailsRepository.GetById(id);
            if (voucher == null)
                return null;
            voucher.DrAmount = voucherDetailsDto.DrAmount;
            voucher.CrAmount = voucherDetailsDto.CrAmount;
            voucher.Narration = voucherDetailsDto.Narration;
            voucher.AccountHeadId = voucherDetailsDto.AccountHeadId;
            voucher.ClientId = voucherDetailsDto.ClientId;
            _unitOfWork.VoucherDetailsRepository.Update(voucher);
            await _unitOfWork.SaveAsync();
            return voucher;
        }

        public async Task<bool> DeleteVoucherDetail(int voucherId)
        {
            var voucher = (await _unitOfWork.VoucherDetailsRepository.SelectWhere(v => v.VoucherId == voucherId));
            if (voucher == null)
                return false;
            voucher.ToList().ForEach(vd => vd.IsActive = false);
            _unitOfWork.VoucherDetailsRepository.UpdateRange(voucher);
            await _unitOfWork.SaveAsync();
            return true;
        }

        public async Task<VoucherDto> CreateVoucher(VoucherDto voucherDto)
        {
            try
            {

                var outerTransaction = _unitOfWork.CurrentTransaction;
                if (outerTransaction is null)
                    await _unitOfWork.BeginTransactionAsync();
                var voucherApiDto = voucherDto.ToAPIDto();
                var apiData = await _voucherService.PostJVApi(voucherApiDto);
                voucherDto.ResponseVoucherId = apiData.d.voucherId;
                if (apiData.d.msgType != "success")
                {
                    await _unitOfWork.RollbackAsync();
                    throw new Exception(apiData.d.msg);
                }
                var voucherInfo = voucherDto.ToEntity();
                voucherInfo.CreatedDate = DateTime.Now;
                var fiscalYears = await _fiscalYearService.GetFiscalYear(voucherDto.TransactionDate);
                voucherInfo.FiscalYearId = fiscalYears.FirstOrDefault().Id;

                voucherDto.VoucherDetails.ForEach(vd => { vd.VoucherId = voucherInfo.Id; });
                decimal TotalDr = voucherDto.VoucherDetails.Sum(vd => vd.DrAmount);
                decimal TotalCr = voucherDto.VoucherDetails.Sum(vd => vd.CrAmount);
                if (TotalDr != TotalCr)
                {
                    throw new Exception("Total Dr and Cr Not matched");
                }

                foreach (var item in voucherInfo.VoucherDetails)
                {
                    item.CreatedDate = DateTime.Now;
                    item.Id = 0;
                    if (item.DrAmount > 0 && item.CrAmount > 0)
                        throw new Exception("Only Dr Or Cr amount can add at once");
                }
                await _unitOfWork.VoucherRepository.Insert(voucherInfo);

                await _unitOfWork.SaveAsync();
                if (outerTransaction is null)
                    await _unitOfWork.CommitAsync();
                return voucherInfo.ToDto();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

    }
}
