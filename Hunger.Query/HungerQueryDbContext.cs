using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace Hunger.Query
{
    public class HungerQueryDbContext
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public int TenantId { get; }
        public int UserId { get; }
        public int OnboardRankId { get; }
        public HungerQueryDbContext(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            TenantId = Convert.ToInt32(_httpContextAccessor?.HttpContext?.User.Claims.FirstOrDefault(x => x.Type.Equals("TenantId"))?.Value);
            UserId = Convert.ToInt32(_httpContextAccessor?.HttpContext.User.Claims.FirstOrDefault(x => x.Type.Equals("UserId"))?.Value);
            var rankId = _httpContextAccessor?.HttpContext?.Request.Headers.FirstOrDefault(x => x.Key == "X-OnboardRankId");
            if (rankId is not null && rankId.HasValue)
                OnboardRankId = Convert.ToInt32(rankId.Value.Value.FirstOrDefault());
        }
        public SqlConnection CreateConnection()
            => new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        
        public async Task<IEnumerable<T>> QueryAsync<T>(string query, object? param = null, string tenantKey = "TenantId")
        {
            string concatKey = string.Empty;
            if (query.Contains("WHERE"))
                concatKey = " AND ";
            else
                concatKey = " WHERE ";
            DynamicParameters dbParams = PrepareParameters(param);

            query += $"{concatKey} {tenantKey}=@TenantId ";

            using (var db = CreateConnection())
            {
                return await db.QueryAsync<T>(query, dbParams);
            }
        }
        public async Task<T> QueryFirstAync<T>(string query, object? param = null)
        {
            DynamicParameters dbParams = PrepareParameters(param);

            using (var db = CreateConnection())
            {
                query += " and TenantId=@TenantId ";
                return await db.QueryFirstOrDefaultAsync<T>(query, dbParams);
            }
        }

        private DynamicParameters PrepareParameters(object? param)
        {
            var dbParams = new DynamicParameters();
            dbParams.Add("TenantId", TenantId);

            if(param != null)
            {
                Type type = param.GetType();
                foreach (var property in type.GetProperties())
                {
                    dbParams.Add(property.Name, property.GetValue(param));
                }
            }
            return dbParams;
        }
     
    }
}
