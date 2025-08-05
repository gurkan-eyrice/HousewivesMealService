using Dapper;
using MamaBites_Api.Dtos.AmenitiesSubDtos;
using MamaBites_Api.Dtos.MealDtos;
using MamaBites_Api.Models.DapperContext;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace MamaBites_Api.Repositories.MealRepository
{
    public class MealRepository : IMealRepository
    {
        private readonly Context _context;
        private readonly IConfiguration _configuration;

        public MealRepository(Context context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task CreateMeal(CreateMealDto createMealDto)
        {
            string query = "insert into Meal (Url,Name,IsActive,IsPopular) values (@url,@name,@isActive,@isPopular)";
            var parameters = new DynamicParameters();
            parameters.Add("@url", createMealDto.Url);
            parameters.Add("@name", createMealDto.Name);
            parameters.Add("@isActive", false);
            parameters.Add("@isPopular", createMealDto.IsPopular);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteMeal(int id)
        {
            string query = "Delete From Meal Where MealId=@mealId";
            var parameters = new DynamicParameters();
            parameters.Add("mealId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultMealDto>> GetAllMeal()
        {
            string query = "Select * From Meal";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultMealDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdMealDto> GetMeal(int id)
        {
            string query = "Select * From Meal Where MealId=@mealId";
            var parameters = new DynamicParameters();
            parameters.Add("@mealId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdMealDto>(query, parameters);
                return values;
            }
        }

        public async Task IsActiveIsFalse(int id)
        {
            string query = "Update Meal Set IsActive=0 where MealId=@mealId";
            var parameters = new DynamicParameters();
            parameters.Add("@mealId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsActiveIsTrue(int id)
        {
            string query = "Update Meal Set IsActive=1 where MealId=@mealId";
            var parameters = new DynamicParameters();
            parameters.Add("@mealId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsPopularIsFalse(int id)
        {
            string query = "Update Meal Set IsPopular=0 where MealId=@mealId";
            var parameters = new DynamicParameters();
            parameters.Add("@mealId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsPopularIsTrue(int id)
        {
            string query = "Update Meal Set IsPopular=1 where MealId=@mealId";
            var parameters = new DynamicParameters();
            parameters.Add("@mealId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task UpdateMeal(UpdateMealDto updateMealDto)
        {
            string query = "Update Meal Set Url=@url,Name=@name,IsActive=@isActive,IsPopular=@isPopular where MealId=@mealId";
            var parameters = new DynamicParameters();
            parameters.Add("@url", updateMealDto.Url);
            parameters.Add("@name", updateMealDto.Name);
            parameters.Add("@isActive", false);
            parameters.Add("@isPopular", updateMealDto.IsPopular);
            parameters.Add("@mealId", updateMealDto.MealId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultMealWithAmenitiesDto>> GetMealsWithAmenitiesAsync()
        {
            var sql = @"SELECT m.MealId, m.Url, m.Name, m.IsActive, m.IsPopular, a.AmenitiesSubId, a.AmenitiesSubName, a.MealId FROM Meal m LEFT JOIN AmenitiesSub a ON m.MealId = a.MealId";

            using (var connection = _context.CreateConnection())
            {
                var mealDictionary = new Dictionary<int, ResultMealWithAmenitiesDto>();

                var result = await connection.QueryAsync<ResultMealWithAmenitiesDto, ResultAmenitiesSubDto, ResultMealWithAmenitiesDto>(
                    sql,
                    (meal, amenity) =>
                    {
                        if (!mealDictionary.TryGetValue(meal.MealId, out var currentMeal))
                        {
                            currentMeal = meal;
                            currentMeal.AmenitiesSub = new List<ResultAmenitiesSubDto>();
                            mealDictionary.Add(currentMeal.MealId, currentMeal);
                        }

                        if (amenity != null && amenity.AmenitiesSubId != 0)
                        {
                            currentMeal.AmenitiesSub.Add(amenity);
                        }

                        return currentMeal;
                    },
                    splitOn: "AmenitiesSubId"
                );

                return mealDictionary.Values.ToList();
            }
        }

        public async Task<PagedResult<T>> GetPagedAsync<T>(
   string sql,
        int page,
        int pageSize,
   object parameters = null)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("connection")))
            {
                await connection.OpenAsync();

                // Toplam kayıt sayısını al
                string countSql = $"SELECT COUNT(*) FROM ({sql}) AS CountQuery";
                int totalCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);

                // Sayfalama için OFFSET ve FETCH ekle
                string pagedSql = $@"
            {sql}
            ORDER BY (SELECT NULL) -- Sıralama şart
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                var pagedParameters = new DynamicParameters(parameters);
                pagedParameters.Add("Offset", (page - 1) * pageSize);
                pagedParameters.Add("PageSize", pageSize);

                var items = await connection.QueryAsync<T>(pagedSql, pagedParameters);

                return new PagedResult<T>
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageSize = pageSize,
                    CurrentPage = page
                };
            }
        }
    }
}
