using Microsoft.Extensions.Configuration;
using PMS.Services.Interface;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public class RedisCacheService : ICacheService
    {
        private readonly IConnectionMultiplexer _multiplexer;

        public RedisCacheService(IConnectionMultiplexer multiplexer)
        {
            _multiplexer = multiplexer;
        }

        public async Task<string> Get(string key, int dbId = 0)
            => await _multiplexer.GetDatabase(dbId).StringGetAsync(key);

        public async Task<bool> Set(string key, string value, int dbId = 0)
            => await _multiplexer.GetDatabase(dbId).StringSetAsync(key, value);

        public async Task<bool> ExistsAsync(string key, int dbId = 0)
            => await _multiplexer.GetDatabase(dbId).KeyExistsAsync(key);

        public bool Exists(string key, int dbId = 0)
            => _multiplexer.GetDatabase(dbId).KeyExists(key);

        public async Task<bool> Remove(string key, int dbId = 0)
            => await _multiplexer.GetDatabase(dbId).KeyDeleteAsync(key);

    }
}
