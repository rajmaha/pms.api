using PMS.Entity.DTO.Marketing;
using PMS.Repository;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PMS.Services.Mapping;

namespace PMS.Services.Services
{
    public class MarketingService : IMarketingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;
        private readonly IPMSConfiguration _pmsConfiguration;

        public MarketingService(IUnitOfWork unitOfWork, IUserService userService, IPMSConfiguration pmsConfiguration)
        {
            this._unitOfWork = unitOfWork;
            this._userService = userService;
            this._pmsConfiguration = pmsConfiguration;
        }

        public async Task<MarketingUserDto> AddUserInfo(MarketingUserDto dto)
        {
            string token = string.Empty;
            var user = await _userService.GetUserByLoginName(dto.Mobile);

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                //if (user is null)
                //{
                //    token = await _userService.CreateUser(null, dto.Mobile, dto.Email, _pmsConfiguration.ROLE_CLIENT, false);
                //    user = await _userService.GetUserByLoginName(dto.Mobile);
                //}

                var marketingUser = dto.ToEntity();
                //marketingUser.ApplicationUserId = user.ApplicationUserId;

                await _unitOfWork.MarketingUserRepository.Insert(marketingUser);
                await _unitOfWork.CommitAsync();

                dto = marketingUser.ToDto();
                dto.Token = token;

                return marketingUser.ToDto();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

    }
}
