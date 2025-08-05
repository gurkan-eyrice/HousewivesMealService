using Dapper;
using MamaBites_Api.Dtos.FooterDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.FooterRepository
{
    public class FooterRepository : IFooterRepository
    {
        private readonly Context _context;

        public FooterRepository(Context context)
        {
            _context = context;
        }

        public async Task<List<ResultFooterDto>> GetAllFooter()
        {
            string query = "Select * From Footer";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultFooterDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdFooterDto> GetFooter(int id)
        {
            string query = "Select * From Footer Where FooterId=@footerId";
            var parameters = new DynamicParameters();
            parameters.Add("@footerId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdFooterDto>(query, parameters);
                return values;
            }
        }

        public async Task UpdateFooter(UpdateFooterDto updateFooterDto)
        {
            string query = "Update Footer Set Address=@address,PhoneNumber=@phoneNumber,TelNumber=@telNumber,Mail=@mail,LocationUrl=@locationUrl where FooterId=@footerId";
            var parameters = new DynamicParameters();
            parameters.Add("@address", updateFooterDto.Address);
            parameters.Add("@phoneNumber", updateFooterDto.PhoneNumber);
            parameters.Add("@telNumber", updateFooterDto.TelNumber);
            parameters.Add("@mail", updateFooterDto.Mail);
            parameters.Add("@locationUrl", updateFooterDto.LocationUrl);
            parameters.Add("@footerId", updateFooterDto.FooterId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
