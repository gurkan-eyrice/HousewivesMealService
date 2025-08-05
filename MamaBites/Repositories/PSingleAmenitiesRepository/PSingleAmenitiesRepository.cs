using Dapper;
using MamaBites_Api.Dtos.PSingleAmenitiesDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.PSingleAmenitiesRepository
{
    public class PSingleAmenitiesRepository : IPSingleAmenitiesRepository
    {
        private readonly Context _context;

        public PSingleAmenitiesRepository(Context context)
        {
            _context = context;
        }
        public async Task CreatePSingleAmenities(CreatePSingleAmenitiesDto createPSingleAmenitiesDto)
        {
            string query = "insert into PropertySingleAmenities (AmenitiesName,PSId) values (@amenitiesName,@pSId)";
            var parameters = new DynamicParameters();
            parameters.Add("@amenitiesName", createPSingleAmenitiesDto.AmenitiesName);
            parameters.Add("@pSId", createPSingleAmenitiesDto.PSId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeletePSingleAmenities(int id)
        {
            string query = "Delete From PropertySingleAmenities Where AmenitiesId=@amenitiesId";
            var parameters = new DynamicParameters();
            parameters.Add("amenitiesId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultPSingleAmenitiesDto>> GetAllPSingleAmenities()
        {
            string query = "Select * From PropertySingleAmenities";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultPSingleAmenitiesDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdPSingleAmenitiesDto> GetPSingleAmenities(int id)
        {
            string query = "Select * From PropertySingleAmenities Where AmenitiesId=@amenitiesId";
            var parameters = new DynamicParameters();
            parameters.Add("@amenitiesId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdPSingleAmenitiesDto>(query, parameters);
                return values;
            }
        }

        public async Task<List<ResultPSingleAmenitiesDto>> GetPSingleAmenitiesWithPS(int id)
        {
            string query = "Select * From PropertySingleAmenities Where PSId=@pSId";
            var parameters = new DynamicParameters();
            parameters.Add("@pSId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultPSingleAmenitiesDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task UpdatePSingleAmenities(UpdatePSingleAmenitiesDto updatePSingleAmenitiesDto)
        {
            string query = "Update PropertySingleAmenities Set AmenitiesName=@amenitiesName,PSId=@pSId where AmenitiesId=@amenitiesId";
            var parameters = new DynamicParameters();
            parameters.Add("@amenitiesName", updatePSingleAmenitiesDto.AmenitiesName);
            parameters.Add("@pSId", updatePSingleAmenitiesDto.PSId);
            parameters.Add("@amenitiesId", updatePSingleAmenitiesDto.AmenitiesId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
