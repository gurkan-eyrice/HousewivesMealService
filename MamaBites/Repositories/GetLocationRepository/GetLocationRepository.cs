using Dapper;
using MamaBites_Api.Dtos.LocationDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.GetLocationRepository
{
    public class GetLocationRepository : IGetLocationRepository
    {
        private readonly Context _context;

        public GetLocationRepository(Context context)
        {
            _context = context;
        }

        public async Task<List<ResultCityDto>> GetAllCities()
        {
            string query = "SELECT * FROM sehir ORDER BY sehir_key";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultCityDto>(query);
                return values.ToList();
            }
        }

        public async Task<List<ResultDistrictDto>> GetDistrictsByCityKeyAsync(int cityKey)
        {
            string query = @"SELECT * FROM ilce WHERE ilce_sehirkey = @CityKey ORDER BY ilce_key;";

            var parameters = new DynamicParameters();
            parameters.Add("@CityKey", cityKey);

            using (var connection = _context.CreateConnection())
            {
                var districts = await connection.QueryAsync<ResultDistrictDto>(query, parameters);
                return districts.ToList();
            }
        }

        public async Task<List<ResultNeighbourhoodDto>> GetNeighbourhoodsByDistrictKeyAsync(int districtKey)
        {
            string query = "SELECT * FROM mahalle WHERE mahalle_ilcekey = @DistrictKey ORDER BY mahalle_key;";

            var parameters = new DynamicParameters();
            parameters.Add("@DistrictKey", districtKey);

            using (var connection = _context.CreateConnection())
            {
                var neighbourhoods = await connection.QueryAsync<ResultNeighbourhoodDto>(query, parameters);
                return neighbourhoods.ToList();
            }
        }

    }
}
