using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using System.Text;
using System.Text.Json;
//using Microsoft.Extensions.Caching.Memory;
using UserService.DAL;
using UserService.Interface;

namespace UserService.Service
{
    public class UserService : IUserService
    {
        private readonly ApplicationDBContext _applicationDBContext;
        private readonly IDistributedCache _cache;
        private readonly ILogger<UserService> _logger;

        public UserService(ApplicationDBContext applicationDBContext, IDistributedCache cache, ILogger<UserService> logger)
        {
            _applicationDBContext = applicationDBContext;
            _cache = cache;
            _logger = logger;
        }
        public async Task AddAsync(User user)
        {
            await _applicationDBContext.Users.AddAsync(user);
            await _applicationDBContext.SaveChangesAsync();
        }

        public async Task DeleteAllAsync(User user)
        {
            _applicationDBContext.Users.Remove(user);
            await _applicationDBContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all users from the database or cache.");
            var cacheKey = "usersKey";
            var jsonContent = _cache.Get(cacheKey);
            if (jsonContent != null)
            {
                var byteContent = Encoding.UTF8.GetString(jsonContent);
                if (!string.IsNullOrEmpty(byteContent))
                {
                    _logger.LogInformation("Users fetched from cache.");
                    return JsonSerializer.Deserialize<IEnumerable<User>>(jsonContent) ?? Enumerable.Empty<User>();
                }
            }

            var userList = await _applicationDBContext.Users.ToListAsync();

            // 3. Configure cache lifespan parameters
            var cacheOptions = new DistributedCacheEntryOptions
            {
                // Fixed lifetime from the exact moment it is cached
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),

                // Sliding expiration (extends if accessed before timeframe closes)
                SlidingExpiration = TimeSpan.FromMinutes(2)
            };
            _logger.LogInformation("Caching users data.");
            _cache.Set(cacheKey, Encoding.UTF8.GetBytes(JsonSerializer.Serialize(userList)), cacheOptions);

            //IEnumerable<User>? userList = new List<User>();
            //if(!_cache.TryGetValue(cacheKey, out userList))
            //{
            //    userList = await _applicationDBContext.Users.ToListAsync();

            //    //// Set cache options.
            //    //var cacheEntryOptions = new MemoryCacheEntryOptions()
            //    //    .SetAbsoluteExpiration(TimeSpan.FromMinutes(10))
            //    //    // Keep in cache for this time, reset time if accessed.
            //    //    .SetSlidingExpiration(TimeSpan.FromMinutes(5));

            //    _memoryCache.Set(cacheKey, userList);
            //}
            return userList;
        }

        public async Task<User> GetByIdAsync(int id)
        {
            var getUser = await _applicationDBContext.Users.FindAsync(id);
            if (getUser == null)
            {
                throw new ArgumentNullException("User is not found");
            }
            return getUser;
        }

        public async Task UpdateAsync(User user)
        {
            var givenUser = await _applicationDBContext.Users.FindAsync(user.Id);
            if (givenUser != null)
            {
                givenUser.Name = user.Name;
                givenUser.Email = user.Email;
                givenUser.Mobile = user.Mobile;
            }
            await _applicationDBContext.SaveChangesAsync();
        }
    }
}
