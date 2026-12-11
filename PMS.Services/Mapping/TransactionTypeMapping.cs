using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public interface ITransactionTypeMapping
    {
        TransactionType GetTransactionType(TransactionTypeDto transactionTypeDto);
        TransactionTypeDto GetTransactionTypeDto(TransactionType transactionType);
    }

    public class TransactionTypeMapping : ITransactionTypeMapping
    {
        public TransactionTypeDto GetTransactionTypeDto(TransactionType transactionType)
        {
            if (transactionType == null)
                return null;

            return new TransactionTypeDto
            {
                Id = transactionType.Id,
                Name = transactionType.TransactionName,
                TransactionMethod = transactionType.TransactionMethod,
                TransactionNature = transactionType.TransactionNature
            };
        }

        public TransactionType GetTransactionType(TransactionTypeDto transactionTypeDto)
        {
            if (transactionTypeDto == null)
                return null;

            return new TransactionType
            {
                Id = transactionTypeDto.Id,
                TransactionName = transactionTypeDto.Name,
                TransactionMethod = transactionTypeDto.TransactionMethod,
                TransactionNature = transactionTypeDto.TransactionNature
            };
        }
    }
}
