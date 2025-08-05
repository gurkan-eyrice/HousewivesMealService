using Dapper;
using MamaBites_Api.Dtos.LogoDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.LogoRepository
{
    public class LogoRepository : ILogoRepository
    {
        private readonly Context _context;

        public LogoRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateLogo(CreateLogoDto createLogoDto)
        {
            string query = "insert into Logo (Url,IsActive) values (@url,@isActive)";
            var parameters = new DynamicParameters();
            parameters.Add("@url", createLogoDto.Url);
            parameters.Add("@isActive", true);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteLogo(int id)
        {
            string query = "Delete From Logo Where LogoId=@logoId";
            var parameters = new DynamicParameters();
            parameters.Add("logoId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultLogoDto>> GetAllLogo()
        {
            string query = "Select * From Logo";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultLogoDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdLogoDto> GetLogo(int id)
        {
            string query = "Select * From Logo Where LogoId=@logoId";
            var parameters = new DynamicParameters();
            parameters.Add("@logoId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdLogoDto>(query, parameters);
                return values;
            }
        }

        public async Task IsActiveIsFalse(int id)
        {
            string query = "Update Logo Set IsActive=0 where LogoId=@logoId";
            var parameters = new DynamicParameters();
            parameters.Add("@logoId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsActiveIsTrue(int id)
        {
            string query = "Update Logo Set IsActive=1 where LogoId=@logoId";
            var parameters = new DynamicParameters();
            parameters.Add("@logoId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task UpdateLogo(UpdateLogoDto updateLogoDto)
        {
            string query = "Update Logo Set Url=@url,IsActive=@isActive where LogoId=@logoId";
            var parameters = new DynamicParameters();
            parameters.Add("@url", updateLogoDto.Url);
            parameters.Add("@isActive", updateLogoDto.IsActive);
            parameters.Add("@logoId", updateLogoDto.LogoId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
