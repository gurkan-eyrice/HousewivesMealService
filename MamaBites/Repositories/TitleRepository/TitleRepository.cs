using Dapper;
using MamaBites_Api.Dtos.TitleDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.TitleRepository
{
    public class TitleRepository : ITitleRepository
    {
        private readonly Context _context;

        public TitleRepository(Context context)
        {
            _context = context;
        }

        public async Task<List<ResultTitleDto>> GetAllTitle()
        {
            string query = "Select * From Title";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultTitleDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdTitleDto> GetTitle(int id)
        {
            string query = "Select * From Title Where TitleId=@titleId";
            var parameters = new DynamicParameters();
            parameters.Add("@titleId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdTitleDto>(query, parameters);
                return values;
            }
        }

        public async Task UpdateTitle(UpdateTitleDto titleDto)
        {
            string query = "Update Title Set Title=@title,SubTitle=@subTitle,ImgUrl=@imgUrl where TitleId=@titleId";
            var parameters = new DynamicParameters();
            parameters.Add("@title", titleDto.Title);
            parameters.Add("@subTitle", titleDto.SubTitle);
            parameters.Add("@imgUrl", titleDto.ImgUrl);
            parameters.Add("@titleId", titleDto.TitleId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
