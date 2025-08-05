using Dapper;
using MamaBites_Api.Dtos.AboutPageTotalNumbersDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.AboutPageTotalNumbersRepository
{
    public class AboutPageTotalNumbersRepository : IAboutPageTotalNumbersRepository
    {
        private readonly Context _context;

        public AboutPageTotalNumbersRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateAboutPageTotalNumbers(CreateAboutPageTotalNumbersDto createAboutPageTotalNumbersDto)
        {
            string query = "insert into AboutPage.TotalNumbers (Name1,Number1,IsActive) values (@name1,@number1,@isActive)";
            var parameters = new DynamicParameters();
            parameters.Add("@name1", createAboutPageTotalNumbersDto.Name1);
            parameters.Add("@number1", createAboutPageTotalNumbersDto.Number1);
            parameters.Add("@isActive", false);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteAboutPageTotalNumbers(int id)
        {
            string query = "Delete From AboutPage.TotalNumbers Where TotalNumbersId=@totalNumbersId";
            var parameters = new DynamicParameters();
            parameters.Add("totalNumbersId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<GetByIdAboutPageTotalNumbersDto> GetAboutPageTotalNumbers(int id)
        {
            string query = "Select * From AboutPage.TotalNumbers Where TotalNumbersId=@totalNumbersId";
            var parameters = new DynamicParameters();
            parameters.Add("@totalNumbersId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdAboutPageTotalNumbersDto>(query, parameters);
                return values;
            }
        }

        public async Task<List<ResultAboutPageTotalNumbersDto>> GetAllAboutPageTotalNumbers()
        {
            string query = "Select * From AboutPage.TotalNumbers";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultAboutPageTotalNumbersDto>(query);
                return values.ToList();
            }
        }

        public async Task IsActiveIsFalse(int id)
        {
            string query = "Update AboutPage.TotalNumbers Set IsActive=0 where TotalNumbersId=@totalNumbersId";
            var parameters = new DynamicParameters();
            parameters.Add("@totalNumbersId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsActiveIsTrue(int id)
        {
            string query = "Update AboutPage.TotalNumbers Set IsActive=1 where TotalNumbersId=@totalNumbersId";
            var parameters = new DynamicParameters();
            parameters.Add("@totalNumbersId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task UpdateAboutPageTotalNumbers(UpdateAboutPageTotalNumbersDto updateAboutPageTotalNumbersDto)
        {
            string query = "Update AboutPage.TotalNumbers Set Name1=@name1,Number1=@number1,IsActive=@isActive where TotalNumbersId=@totalNumbersId";
            var parameters = new DynamicParameters();
            parameters.Add("@name1", updateAboutPageTotalNumbersDto.Name1);
            parameters.Add("@number1", updateAboutPageTotalNumbersDto.Number1);
            parameters.Add("@isActive", false);
            parameters.Add("@totalNumbersId", updateAboutPageTotalNumbersDto.TotalNumbersId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
