using Dapper;
using MamaBites_Api.Dtos.AmenitiesSubDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.AmenitiesSubRepository
{
    public class AmenitiesSubRepository : IAmenitiesSubRepository
    {
        private readonly Context _context;

        public AmenitiesSubRepository(Context context)
        {
            _context = context;
        }
        public async Task CreateAmenitiesSub(CreateAmenitiesSubDto createAmenitiesSubDto)
        {
            string query = "insert into AmenitiesSub (AmenitiesSubName,MealId) values (@amenitiesSubName,@mealId)";
            var parameters = new DynamicParameters();
            parameters.Add("@amenitiesSubName", createAmenitiesSubDto.AmenitiesSubName);
            parameters.Add("@mealId", createAmenitiesSubDto.MealId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteAmenitiesSub(int id)
        {
            string query = "Delete From AmenitiesSub Where AmenitiesSubId=@amenitiesSubId";
            var parameters = new DynamicParameters();
            parameters.Add("amenitiesSubId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteAmenitiesByMealIdAsync(int mealId)
        {
            string query = "DELETE FROM AmenitiesSub WHERE MealId = @mealId";
            var parameters = new DynamicParameters();
            parameters.Add("mealId", mealId);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }


        public async Task<List<ResultAmenitiesSubDto>> GetAllAmenitiesSub()
        {
            string query = "Select * From AmenitiesSub";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultAmenitiesSubDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdAmenitiesSubDto> GetAmenitiesSub(int id)
        {
            string query = "Select * From AmenitiesSub Where AmenitiesSubId=@amenitiesSubId";
            var parameters = new DynamicParameters();
            parameters.Add("@amenitiesSubId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdAmenitiesSubDto>(query, parameters);
                return values;
            }
        }

        public async Task UpdateAmenitiesSub(UpdateAmenitiesSubDto updateAmenitiesSubDto)
        {
            string query = "Update AmenitiesSub Set AmenitiesSubName=@amenitiesSubName,MealId=@mealId where AmenitiesSubId=@amenitiesSubId";
            var parameters = new DynamicParameters();
            parameters.Add("@amenitiesSubName", updateAmenitiesSubDto.AmenitiesSubName);
            parameters.Add("@mealId", updateAmenitiesSubDto.MealId);
            parameters.Add("@amenitiesSubId", updateAmenitiesSubDto.AmenitiesSubId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultAmenitiesSubDto>> GetAmenitiesSubWithMealId(int id)
        {
            string query = "Select * From AmenitiesSub Where MealId=@mealId";
            var parameters = new DynamicParameters();
            parameters.Add("@mealId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultAmenitiesSubDto>(query, parameters);
                return values.ToList();
            }
        }
    }
}
