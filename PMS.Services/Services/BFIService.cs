using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Repository;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IBFIService
    {
        Task<IEnumerable<BFIDto>> GetAllBFI();
        Task<BFIDto> GetBFIById(int id);
        Task<IEnumerable<BfiDetailDto>> GetInvestmentDetails(int? id);
        Task<BFIDto> SaveBfiDto(BFIDto bfiDto);
        Task<BFIDto> UpdateBfi(int id, BFIDto bfiDto);
    }

    public class BFIService : IBFIService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BFIService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        //get by id....
        public async Task<BFIDto> GetBFIById(int id)
        {
            var includes = new string[]
            {
                nameof(BFI.Bank),
                nameof(BFI.BankAssessmentParameters),
                nameof(BFI.BfiBankAccounts)

            };

            var bfi = (await _unitOfWork.BFIRepository.SelectWhereInclude(includes, bfi => bfi.Id == id)).FirstOrDefault();
            return bfi.ToDto();
        }

        //get all....
        public async Task<IEnumerable<BFIDto>> GetAllBFI()
        {
            var includes = new string[]
            {
                nameof(BFI.Bank),
                nameof(BFI.BankAssessmentParameters),
                nameof(BFI.BfiBankAccounts),
                $"{nameof(BFI.Bank)}.{nameof(Bank.Branches)}"

            };
            var bfiList = await _unitOfWork.BFIRepository.GetAllInclude(includes);
            return bfiList.Select(bfi => bfi.ToDto());
        }

        //post....
        public async Task<BFIDto> SaveBfiDto(BFIDto bfiDto)
        {
            var bfi = bfiDto.ToEntity();
            await _unitOfWork.BFIRepository.Insert(bfi);
            await _unitOfWork.SaveAsync();

            return bfi.ToDto();
        }

        //update....
        public async Task<BFIDto> UpdateBfi(int id, BFIDto bfiDto)
        {
            var bfi = await _unitOfWork.BFIRepository.GetById(id);
            if (bfi == null)
            {
                return null;
            }

            bfi.BankId = bfiDto.BankId;

            _unitOfWork.BFIRepository.Update(bfi);
            await _unitOfWork.SaveAsync();
            return bfi.ToDto();
        }

        public async Task<IEnumerable<BfiDetailDto>> GetInvestmentDetails(int? id)
        {
            var includes = new string[]
            {
                nameof(BFI.BfiFixedDepositAccounts),
                nameof(BFI.Bank),
                nameof(BFI.FDLimits)
            };

            var bfiData = await _unitOfWork.BFIRepository.SelectWhereInclude(includes, b => (id == null || b.Id == id));

            var bfiDetailDto = bfiData.Select(b => new BfiDetailDto
            {
                BfiId = b.Id,
                BFI = b.Bank.ToDto(),
                FDLimit = b.FDLimits.OrderByDescending(f => f.CreatedDate).Select(f => f.Amount).FirstOrDefault(),
                FDLimitDate = b.FDLimits.OrderByDescending(f => f.CreatedDate).Select(f => f.CreatedDate).FirstOrDefault(),
                TotalInvestmentAmount = b.BfiFixedDepositAccounts.Sum(fa => fa.InvestmentAmount)
            });

            return bfiDetailDto;
        }

    }
}
