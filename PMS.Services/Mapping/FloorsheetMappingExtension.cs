using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class FloorsheetMappingExtension
    {
        public static OrderMappingDto ToOrderMappingDto(this FloorsheetImportDetail floorsheetImportDetail)
        {
            if (floorsheetImportDetail == null)
                return null;

            return new OrderMappingDto
            {
                FloorsheetImportDetailId = floorsheetImportDetail.Id,
                //DealerOrder = floorsheetImportDetail.OrderMapping?.DealerOrder?.ToDto(),
                FloorsheetImportDetail = floorsheetImportDetail.ToDtoForOrderMapping(),
                PortfolioAccountId = floorsheetImportDetail.OrderMapping?.PortfolioAccountId??0,
                PortfolioAccount = floorsheetImportDetail.OrderMapping?.PortfolioAccount.ToDTO()
            };
        }

        public static OrderMappingDto ToDto(this OrderMapping orderMapping)
        {
            if (orderMapping == null)
                return null;

            return new OrderMappingDto
            {
                FloorsheetImportDetailId = orderMapping.FloorsheetImportDetailId,
                FloorsheetImportDetail = orderMapping.FloorsheetImportDetail.ToDtoForOrderMapping(),
                PortfolioAccountId = orderMapping.PortfolioAccountId,
                PortfolioAccount = orderMapping.PortfolioAccount.ToDTO(),
                DealerOrderId = orderMapping.DealerOrderId,
                Id = orderMapping.Id
            };
        }

    }
}
