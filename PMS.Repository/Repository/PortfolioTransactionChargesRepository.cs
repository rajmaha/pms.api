using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using PMS.Data;
using PMS.Data.Migrations;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Model;
using PMS.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Repository.Repository
{
    public class PortfolioTransactionChargesRepository : Repository<PortfolioTransactionCharge>, IPortfolioTransactionChargesRepository
    {
        private readonly PMSContext _context;
        public PortfolioTransactionChargesRepository(PMSContext context) : base(context)
        {

            _context = context;
        }

        public IQueryable<ChargeCalculationDto> GetChargeRateDetail(ChargeCalculationDto chargeCalculationDto)
        {
            var query = from ChargeRate in _context.ChargeRate
                        join ChargeGroup in _context.ChargeGroup
                        on ChargeRate.ChargeGroupId equals ChargeGroup.Id
                        join ChargeTransactionType in _context.ChargeTransactionType
                        on ChargeGroup.Id equals ChargeTransactionType.ChargeGroupId
                        join Charge in _context.Charge
                        on ChargeRate.ChargeId equals Charge.ChargeId
                        join ChargeClientType in _context.ChargeClientType
                        on ChargeGroup.Id equals ChargeClientType.ChargeGroupId
                        join ChargePortfolioProduct in _context.ChargePortfolioProduct
                        on ChargeGroup.Id equals ChargePortfolioProduct.ChargeGroupId
                        where  ChargeGroup.IsActive && ChargeRate.IsActive 
                            && (chargeCalculationDto.TotalAmount >= ChargeRate.FromAmount && (chargeCalculationDto.TotalAmount <= ChargeRate.ToAmount || ChargeRate.ToAmount == 0)) 
                            && (ChargeRate.ChargeId == chargeCalculationDto.ChargeId || chargeCalculationDto.ChargeId == 0) 
                            && ChargeClientType.IsActive 
                            && ChargeTransactionType.IsActive 
                            && ChargePortfolioProduct.IsActive 
                            && Charge.IsActive
                            && ChargeTransactionType.TransactionTypeId == chargeCalculationDto.TransactionTypeId 
                            && ChargePortfolioProduct.PortfolioProductId == chargeCalculationDto.PortfolioProductId 
                            && ChargeClientType.ClientType == chargeCalculationDto.ClientType 
                            && ChargeGroup.EffectiveDate < chargeCalculationDto.ChargeFrom
                        orderby ChargeGroup.EffectiveDate descending
                        select new ChargeCalculationDto
                        {
                            PortfolioProductId = ChargePortfolioProduct.PortfolioProductId,
                            ClientType = ChargeClientType.ClientType,
                            ChargeId = ChargeRate.ChargeId,
                            ChargeName = Charge.ChargeName,
                            TotalAmount = chargeCalculationDto.TotalAmount,
                            PortfolioAccountId = chargeCalculationDto.PortfolioAccountId,
                            AmountForCharge = chargeCalculationDto.AmountForCharge,
                            ChargeRate = ChargeRate.Rate,
                            ChargeRateId = ChargeRate.Id,
                            TransactionTypeId = ChargeTransactionType.TransactionTypeId
                        };
                return query;
        }


        public IEnumerable<ChargeGroup> Filter(ChargeFilterModel chargeFilter)
        {
            var query= _context.ChargeGroup.Join(_context.ChargeRate.Include(ct => ct.Charge).Where(cr => cr.IsActive && (cr.ChargeId == chargeFilter.ChargeId || chargeFilter.ChargeId == 0) && (chargeFilter.AmountFrom >= cr.FromAmount || chargeFilter.AmountFrom == 0) && (chargeFilter.AmountTo <= cr.ToAmount || chargeFilter.AmountTo == 0)),
                    cg => cg.Id,
                    cr => cr.ChargeGroupId,
                    (cg, cr) => new { cg, cr })
                .Join(_context.ChargeTransactionType.Include(ct=>ct.TransactionType).Where(ct => ct.IsActive && (ct.TransactionTypeId == chargeFilter.TransactionTypeId || chargeFilter.TransactionTypeId == 0)),
                    cg => cg.cg.Id,
                    ct => ct.ChargeGroupId,
                    (cg, ct) => new { cg.cg, cg.cr, ct })
                .Join(_context.ChargeClientType.Where(cc => cc.ChargeGroupId == cc.ChargeGroup.Id && cc.IsActive && (cc.ClientType == chargeFilter.ClientType || chargeFilter.ClientType == null)),
                    cg => cg.cg.Id,
                    cc => cc.ChargeGroupId,
                    (cg, cc) => new { cg.cg, cg.cr, cg.ct, cc })
                .Join(_context.ChargePortfolioProduct.Include(ct => ct.PortfolioProduct).Where(cp => cp.IsActive && (cp.PortfolioProductId == chargeFilter.PortfolioProductId || chargeFilter.PortfolioProductId == 0)),
                    cg => cg.cg.Id,
                    cp => cp.ChargeGroupId,
                    (cg, cp) => new { cg.cg, cg.cr, cg.ct, cg.cc, cp })
                .ToList();

            var result = query.Select(cg =>
            {
                var chargeGroup = new ChargeGroup();
                chargeGroup = cg.cg;
                chargeGroup.ChargeRates.Add(cg.cr);
                chargeGroup.ChargeTransactionTypes.Add(cg.ct);
                chargeGroup.ChargeClientTypes.Add(cg.cc);
                chargeGroup.ChargePortfolioProducts.Add(cg.cp);
                return chargeGroup;
            });




            //var query = from ChargeGroup in _context.ChargeGroup
            //            join ChargeRate in _context.ChargeRate
            //            on ChargeGroup.Id equals ChargeRate.ChargeGroupId
            //            join ChargeTransactionType in _context.ChargeTransactionType.Include(x=>x.TransactionType)
            //            on ChargeGroup.Id equals ChargeTransactionType.ChargeGroupId
            //            join Charge in _context.Charge
            //            on ChargeRate.ChargeId equals Charge.ChargeId
            //            join ChargeClientType in _context.ChargeClientType
            //            on ChargeGroup.Id equals ChargeClientType.ChargeGroupId
            //            join ChargePortfolioProduct in _context.ChargePortfolioProduct
            //            on ChargeGroup.Id equals ChargePortfolioProduct.ChargeGroupId
            //            join PortfolioProduct in _context.PortfiloProduct
            //            on ChargePortfolioProduct.PortfolioProductId equals PortfolioProduct.Id
            //            //join TransactionType in _context.TransactionType
            //            //on ChargeTransactionType.TransactionTypeId equals TransactionType.Id
            //            where ChargeGroup.IsActive && ChargeRate.IsActive && (ChargeRate.ChargeId == chargeFilter.ChargeId || chargeFilter.ChargeId == 0) && (chargeFilter.AmountFrom >= ChargeRate.FromAmount || chargeFilter.AmountFrom == 0) && (chargeFilter.AmountTo <= ChargeRate.ToAmount || chargeFilter.AmountTo == 0) && ChargeTransactionType.IsActive && (ChargeTransactionType.TransactionTypeId == chargeFilter.TransactionTypeId || chargeFilter.TransactionTypeId == 0) && ChargeClientType.IsActive && (ChargeClientType.ClientType == chargeFilter.ClientType || chargeFilter.ClientType == null) && ChargePortfolioProduct.IsActive && (ChargePortfolioProduct.PortfolioProductId == chargeFilter.PortfolioProductId || chargeFilter.PortfolioProductId == 0)
            //            select new ChargeGroup
            //            {
            //                Id = ChargeGroup.Id,
            //                ChargeRates = ChargeGroup.ChargeRates,
            //                EffectiveDate = ChargeGroup.EffectiveDate,
            //                ChargeClientTypes = ChargeGroup.ChargeClientTypes,
            //                ChargePortfolioProducts = ChargeGroup.ChargePortfolioProducts,
            //                ChargeTransactionTypes = ChargeGroup.ChargeTransactionTypes,

            //            };

            //select new { ChargeGroup, ChargeClientType, ChargeRate, Charge, ChargePortfolioProduct, PortfolioProduct, TransactionType, ChargeTransactionType };

            //            var final = query.ToList().Select(cg =>
            //{
            //    var chargeGroup = new ChargeGroup();
            //    chargeGroup = cg.ChargeGroup;
            //    chargeGroup.ChargeRates.Add(cg.ChargeRate);
            //    chargeGroup.ChargeTransactionTypes.Add(cg.ChargeTransactionType);
            //    chargeGroup.ChargeClientTypes.Add(cg.ChargeClientType);
            //    chargeGroup.ChargePortfolioProducts.Add(cg.ChargePortfolioProduct);
            //    chargeGroup.ChargeTransactionTypes.
            //    return chargeGroup;
            //});


            //var query = _context.ChargeGroup.Where(x => x.ChargeRates.Count > 0 && x.ChargePortfolioProducts.Count > 0 && x.ChargeTransactionTypes.Count > 0).Include(cg => cg.ChargeRates.Where(cr => cr.IsActive && (cr.ChargeId == chargeFilter.ChargeId || chargeFilter.ChargeId == 0) && (chargeFilter.AmountFrom >= cr.FromAmount || chargeFilter.AmountFrom == 0) && (chargeFilter.AmountTo <= cr.ToAmount || chargeFilter.AmountTo == 0)))
            //             .ThenInclude(c => c.Charge)
            //             .Include(cg => cg.ChargeTransactionTypes.Where(ct => ct.IsActive && (ct.TransactionTypeId == chargeFilter.TransactionTypeId || chargeFilter.TransactionTypeId == 0)))
            //             .ThenInclude(tr => tr.TransactionType)
            //             .Include(cg => cg.ChargeClientTypes.Where(cc => cc.IsActive && (cc.ClientType == chargeFilter.ClientType|| chargeFilter.ClientType==null ))).Where(cg => cg.ChargeClientTypes.Count() > 0)
            //             .Include(cg => cg.ChargePortfolioProducts.Where(cp => cp.IsActive && (cp.PortfolioProductId == chargeFilter.PortfolioProductId || chargeFilter.PortfolioProductId == 0)))
            //             .ThenInclude(pp => pp.PortfolioProduct)
            //             .Select(cg => cg);
             return result.Distinct();
        }

        public IQueryable<ExpiredChargeReport> ExpiredChargeReports(ExpiredChargeFilter expiredChargeFilter)
        {
            var queryLhs = _context.PortfolioTransactionCharges.Where(pt => pt.ChargeRate.ChargeId == expiredChargeFilter.ChargeId || expiredChargeFilter.ChargeId == 0 && pt.ExpirationDate != null)
                .Include(x => x.PortfolioTransaction.PortfolioAccount.Client.Customer).Where(x => x.PortfolioTransaction.PortfolioAccount.Client.Id == expiredChargeFilter.ClientId || expiredChargeFilter.ClientId == 0)
                .Include(x => x.PortfolioTransaction.PortfolioAccount.PortfolioProduct).Where(x => x.PortfolioTransaction.PortfolioAccount.PortfolioProductId == expiredChargeFilter.PortfolioProductId || expiredChargeFilter.PortfolioProductId == 0)
                .GroupBy(p => new
                {
                    p.ChargeRate.ChargeId,
                    p.ChargeRate.Charge.ChargeName,
                    p.PortfolioTransaction.PortfolioAccount.PortfolioProduct.ProductName,
                    productId = p.PortfolioTransaction.PortfolioAccount.PortfolioProduct.Id,
                    p.PortfolioTransaction.PortfolioAccount.ClientId
                })
                .Select(e => new ExpiredChargeReport
                {
                    ClientId = e.Key.ClientId,
                    ClientName = e.Key.ProductName,
                    ProductId = e.Key.productId,
                    ProductName = e.Key.ProductName,
                    ChargeId = e.Key.ChargeId,
                    ChargeName = e.Key.ChargeName,
                    ExpirationDate = e.Max(x => x.ExpirationDate)
                });

            var query = from entity in queryLhs.Where(e => e.ExpirationDate >= expiredChargeFilter.DateFrom && e.ExpirationDate <= expiredChargeFilter.DateTo)
                        select new ExpiredChargeReport
                        {
                            ClientId = entity.ClientId,
                            ClientName = entity.ClientName,
                            ProductId = entity.ProductId,
                            ProductName = entity.ProductName,
                            ChargeId = entity.ChargeId,
                            ChargeName = entity.ChargeName,
                            ExpirationDate = entity.ExpirationDate,
                            RemainingDays = entity.ExpirationDate.HasValue ? (entity.ExpirationDate.Value - DateTime.Now).Days < 0 ? 0 : (entity.ExpirationDate.Value - DateTime.Now).Days : 0,
                        };
            return query;
        }
    }
}
