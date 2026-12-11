using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public interface IPortfolioProductMapping
    {
        PortfolioProductDto GetPortfiloProductDto(PortfolioProduct portfolioProduct);
        PortfolioProduct GetPortfiloProduct(PortfolioProductDto portfolioProductDto);
    }

    public class PortfolioProductMapping : IPortfolioProductMapping
    {
        public PortfolioProduct GetPortfiloProduct(PortfolioProductDto portfolioProductDto)
        {
            if (portfolioProductDto == null)
                return null;

            return new PortfolioProduct
            {
                Id = portfolioProductDto.Id,
                Bond = portfolioProductDto.Bond,
                Cash = portfolioProductDto.Cash,
                FixedDeposit = portfolioProductDto.FixedDeposit,
                HurdleRate = portfolioProductDto.HurdleRate,
                MinimunInvestmentAmount = portfolioProductDto.MinimunInvestmentAmount,
                MinimunInvestmentMonth = portfolioProductDto.MinimunInvestmentMonth,
                ProductAlias = portfolioProductDto.ProductAlias,
                ProductName = portfolioProductDto.ProductName,
                Stock = portfolioProductDto.Stock,
                Tbills = portfolioProductDto.Tbills,
                Discretionary = portfolioProductDto.Discretionary,
                AccountTypeId = portfolioProductDto.AccountTypeId
            };
        }

        public PortfolioProductDto GetPortfiloProductDto(PortfolioProduct portfolioProduct)
        {
            if (portfolioProduct == null)
                return null;

            return new PortfolioProductDto
            {
                Id = portfolioProduct.Id,
                Bond = portfolioProduct.Bond,
                Cash = portfolioProduct.Cash,
                FixedDeposit = portfolioProduct.FixedDeposit,
                HurdleRate = portfolioProduct.HurdleRate,
                MinimunInvestmentAmount = portfolioProduct.MinimunInvestmentAmount,
                MinimunInvestmentMonth = portfolioProduct.MinimunInvestmentMonth,
                ProductAlias = portfolioProduct.ProductAlias,
                ProductName = portfolioProduct.ProductName,
                Stock = portfolioProduct.Stock,
                Tbills = portfolioProduct.Tbills,
                Discretionary = portfolioProduct.Discretionary,
                AccountTypeId = portfolioProduct.AccountTypeId??0
            };
        }
    }
}
