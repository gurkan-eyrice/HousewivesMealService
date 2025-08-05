using Dapper;
using MamaBites_Api.Dtos.PSingleImgDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.PSingleImgRepository
{
    public class PSingleImgRepository : IPSingleImgRepository
    {
        private readonly Context _context;

        public PSingleImgRepository(Context context)
        {
            _context = context;
        }

        public async Task CreatePSingleImg(CreatePSingleImgDto createPSingleImgDto)
        {
            string query = "insert into PropertySingleImg (Url,PSId) values (@url,@pSId)";
            var parameters = new DynamicParameters();
            parameters.Add("@url", createPSingleImgDto.Url);
            parameters.Add("@pSId", createPSingleImgDto.PSId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeletePSingleImg(int id)
        {
            string query = "Delete From PropertySingleImg Where PSImageId=@pSImageId";
            var parameters = new DynamicParameters();
            parameters.Add("pSImageId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultPSingleImgDto>> GetAllPSingleImg()
        {
            string query = "Select * From PropertySingleImg";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultPSingleImgDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdPSingleImgDto> GetPSingleImg(int id)
        {
            string query = "Select * From PropertySingleImg Where PSImageId=@pSImageId";
            var parameters = new DynamicParameters();
            parameters.Add("@pSImageId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdPSingleImgDto>(query, parameters);
                return values;
            }
        }

        public async Task<List<ResultPSingleImgDto>> GetPSingleImgByUser(int id)
        {
            string query = "Select * From PropertySingleImg Where PSId=@pSId";
            var parameters = new DynamicParameters();
            parameters.Add("@pSId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultPSingleImgDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task UpdatePSingleImg(UpdatePSingleImgDto updatePSingleImgDto)
        {
            string query = "Update PropertySingleImg Set Url=@url,PSId=@pSId where PSImageId=@pSImageId";
            var parameters = new DynamicParameters();
            parameters.Add("@url", updatePSingleImgDto.Url);
            parameters.Add("@pSId", updatePSingleImgDto.PSId);
            parameters.Add("@pSImageId", updatePSingleImgDto.PSImageId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
