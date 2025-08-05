using Dapper;
using MamaBites_Api.Dtos.WhoWeAreDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.WhoWeAreRepository
{
    public class WhoWeAreRepository : IWhoWeAreRepository
    {
        private readonly Context _context;
        public WhoWeAreRepository(Context context)
        {
            _context = context;
        }
        public async Task<List<ResultWhoWeAreDto>> GetAllWhoWeAre()
        {
            string query = "Select * From WhoWeAre";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultWhoWeAreDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdWhoWeAreDto> GetWhoWeAre(int id)
        {
            string query = "Select * From WhoWeAre Where WhoWeAreID=@whoWeAreID";
            var parameters = new DynamicParameters();
            parameters.Add("@whoWeAreID", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdWhoWeAreDto>(query, parameters);
                return values;
            }
        }

        public async Task UpdateWhoWeAre(UpdateWhoWeAreDto updateWhoWeAreDto)
        {
            string query = "Update WhoWeAre Set Title=@title,Subtitle=@subTitle,Description1=@description1,Description2=@description2,ImgUrl=@imgUrl where WhoWeAreID=@whoWeAreID";
            const int WhoWeAreId = 1;
            var parameters = new DynamicParameters();
            parameters.Add("@title", updateWhoWeAreDto.Title);
            parameters.Add("@subTitle", updateWhoWeAreDto.Subtitle);
            parameters.Add("@description1", updateWhoWeAreDto.Description1);
            parameters.Add("@description2", updateWhoWeAreDto.Description2);
            parameters.Add("@imgUrl", updateWhoWeAreDto.ImgUrl);
            parameters.Add("@whoWeAreID", WhoWeAreId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
