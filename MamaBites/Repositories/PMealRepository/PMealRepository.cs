using Dapper;
using MamaBites_Api.Dtos.PMealDtos;
using MamaBites_Api.Dtos.TitleDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.PMealRepository
{
    public class PMealRepository : IPMealRepository
    {
        private readonly Context _context;

        public PMealRepository(Context context)
        {
            _context = context;
        }

        public async Task<List<ResultPMealDto>> GetAllPMeal()
        {
            string query = "Select * From PMeal";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultPMealDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdPMealDto> GetPMeal(int id)
        {
            string query = "Select * From PMeal Where PMealId=@pMealId";
            var parameters = new DynamicParameters();
            parameters.Add("@pMealId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdPMealDto>(query, parameters);
                return values;
            }
        }

        public async Task UpdatePMeal(UpdatePMealDto pMealDto)
        {
            string query = "Update PMeal Set Title=@title,SubTitle=@subTitle where PMealId=@pMealId";
            var parameters = new DynamicParameters();
            parameters.Add("@title", pMealDto.Title);
            parameters.Add("@subTitle", pMealDto.SubTitle);
            parameters.Add("@pMealId", pMealDto.PMealId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
