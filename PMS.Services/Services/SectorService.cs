using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Repository;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface ISectorService
    {
        public Task<SectorDto> GetSector(int id);
        Task<IEnumerable<SectorDto>> GetSectorAll();
        Task<IEnumerable<SectorDto>> GetSectorCompanyList(int id);
        public Task<SectorDto> PostSector(SectorDto sectorDto);
        public Task<SectorDto> UpdateSector(int id, SectorDto sectorDto);
    }

    public class SectorService : ISectorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SectorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        //Get by id....
        public async Task<SectorDto> GetSector(int id)
        {
            var sector = await _unitOfWork.SectorRepository.GetById(id);
            if (sector is null)
                return null;
            return sector.ToDto();
        }

        public async Task<IEnumerable<SectorDto>> GetSectorCompanyList(int id)
        {
            var sector = await _unitOfWork.SectorRepository.SelectWhereInclude(new string[] { "Companies" }, s => s.SectorId == id);

            return sector.Select(s => s.ToDto());
        }

        //Get All
        public async Task<IEnumerable<SectorDto>> GetSectorAll()
        {
            var sectorList = await _unitOfWork.SectorRepository.GetAll();

            return sectorList.Select(s => s.ToDto());
        }

        //post
        public async Task<SectorDto> PostSector(SectorDto sectorDto)
        {
            var sector =sectorDto.ToEntity();
            sector.CreatedDate = DateTime.Now;
            await _unitOfWork.SectorRepository.Insert(sector);
            await _unitOfWork.SaveAsync();
            return sector.ToDto();
        }

        //update
        public async Task<SectorDto> UpdateSector(int id, SectorDto sectorDto)
        {
            var sector = await _unitOfWork.SectorRepository.GetById(id);
            if (sector is null)
                return null;

            sector.SectorName = sectorDto.SectorName;
            sector.NepseSectorId = sectorDto.NepseSectorId;
            sector.ChangedDate = DateTime.Now;

            _unitOfWork.SectorRepository.Update(sector);
            await _unitOfWork.SaveAsync();
            return sector.ToDto();
        }
    }
}
