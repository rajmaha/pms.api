using PMS.Entity.Entity;
using PMS.Repository;
using PMS.Services.Infrastructure;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IJournalEntryService
    {
       //  Task<JournalEntryDto> Insert(JournalEntry entity);
    }

    public class JournalEntryService : IJournalEntryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PortfolioTransactionDescriptionGenerator _particularsGenerator;

        public JournalEntryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _particularsGenerator = new PortfolioTransactionDescriptionGenerator(_unitOfWork);

        }
        //public async Task<JournalEntryDto> Insert(JournalEntry entity)
        //{
        //    entity.Particulars = await _particularsGenerator.GenerateDescription(entity);
        //    await _unitOfWork.JournalEntryRepository.Insert(entity);
        //    await _unitOfWork.SaveAsync();
        //    return new JournalEntryDto();
        //}
    }
}
