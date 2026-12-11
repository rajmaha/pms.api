using Microsoft.EntityFrameworkCore;
using PMS.Entity.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Infrastructure
{
    public static class PaginationExtensionMethod
    {
        public static async Task<PagedObject<T>> PageAsync<T>(this IQueryable<T> query, int pageSize, int pageNumber)
        {
            pageSize = (pageSize > 0 && pageSize <= 500)
                        ? pageSize
                        : 15;
            pageNumber = (pageNumber > 0) ? pageNumber : 1;
            var contents = await query.Skip(pageSize * (pageNumber - 1))
                     .Take(pageSize)
                     .ToListAsync();
            return new PagedObject<T>(contents, (int)Math.Ceiling(query.Count() / (float)pageSize), pageNumber);
        }

        public static PagedObject<T> Page<T>(this IEnumerable<T> query, int pageSize, int pageNumber)
        {
            pageSize = (pageSize > 0) ? pageSize : 15;
            pageNumber = (pageNumber > 0) ? pageNumber : 1;
            var contents = query.Skip(pageSize * (pageNumber - 1))
                     .Take(pageSize);
            return new PagedObject<T>(contents.ToList(), (int)Math.Ceiling(query.Count() / (float)pageSize), pageNumber);
        }
    }
}
