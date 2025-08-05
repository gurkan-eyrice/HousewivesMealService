using Dapper;
using MamaBites_Api.Dtos.PSalerDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.PSalerRepository
{
    public class PSalerRepository : IPSalerRepository
    {
        private readonly Context _context;

        public PSalerRepository(Context context)
        {
            _context = context;
        }

        public async Task<List<ResultPSalerDto>> GetAllPSaler()
        {
            string query = "Select * From PSaler";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultPSalerDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdPSalerDto> GetPSaler(int id)
        {
            string query = "Select * From PSaler Where PSalerId=@pSalerId";
            var parameters = new DynamicParameters();
            parameters.Add("@pSalerId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdPSalerDto>(query, parameters);
                return values;
            }
        }

        public async Task UpdatePSaler(UpdatePSalerDto pSalerDto)
        {
            string query = "Update PSaler Set Title=@title,SubTitle=@subTitle where PSalerId=@pSalerId";
            var parameters = new DynamicParameters();
            parameters.Add("@title", pSalerDto.Title);
            parameters.Add("@subTitle", pSalerDto.SubTitle);
            parameters.Add("@pSalerId", pSalerDto.PSalerId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
