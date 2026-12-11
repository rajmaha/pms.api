using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
        public static class FormStatusMapping 
        {
        public static FormStatusDto ToFormStatusDto(this FormStatus formStatus)
        {
            
                if (formStatus == null)
                    return null;

                return new FormStatusDto
                {
                    Id = formStatus.Id,
                    StatusName = formStatus.StatusName,
                    StatusGroup = formStatus.StatusGroup,
                    IsActive = formStatus.IsActive
                   
                };
            
        }
        public static FormStatus ToEntityFormStatus(FormStatusDto formStatusDto)
        {
            if (formStatusDto == null)
                return null;
            var formStatusObj = new FormStatus
            {
                StatusName = formStatusDto.StatusName,
                StatusGroup = formStatusDto.StatusGroup,
                IsActive = formStatusDto.IsActive,
               
            };
            return formStatusObj;
        }
    }
}
