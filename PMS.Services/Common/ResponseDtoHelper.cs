using PMS.Entity.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace PMS.Services.Common
{
    public interface IResponseDtoHelper<Dto> where Dto : class
    {
        ResponseDto<Dto> CreateFailResponseDto(HttpStatusCode errorCode, string message);
        ResponseDto<Dto> CreateSuccessResponseDto(Dto data);
    }

    public class ResponseDtoHelper<Dto> : IResponseDtoHelper<Dto> where Dto : class
    {
        public ResponseDto<Dto> CreateSuccessResponseDto(Dto data)
        {
            return new ResponseDto<Dto>
            {
                Status = true,
                Data = data,
                Error = null
            };
        }

        public ResponseDto<Dto> CreateFailResponseDto(HttpStatusCode errorCode, string message)
        {
            return new ResponseDto<Dto>
            {
                Status = false,
                Data = null,
                Error = new ErrorDto
                {
                    ErrorCode = (int)errorCode,
                    Message = message
                }
            };
        }
    }
}
