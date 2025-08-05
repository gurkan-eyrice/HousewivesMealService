using Dapper;
using MamaBites_Api.Dtos.AboutPageAboutUsDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.AboutPageAboutUsRepository
{
    public class AboutPageAboutUsRepository : IAboutPageAboutUsRepository
    {
        private readonly Context _context;

        public AboutPageAboutUsRepository(Context context)
        {
            _context = context;
        }

        public async Task<GetByIdAboutPageAboutUsDto> GetAboutPageAboutUs(int id)
        {
            string query = "Select * From AboutPage.AboutUs Where AboutUsId=@aboutUsId";
            var parameters = new DynamicParameters();
            parameters.Add("@aboutUsId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdAboutPageAboutUsDto>(query, parameters);
                return values;
            }
        }

        public async Task<List<ResultAboutPageAboutUsDto>> GetAllAboutPageAboutUs()
        {
            string query = "Select * From AboutPage.AboutUs";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultAboutPageAboutUsDto>(query);
                return values.ToList();
            }
        }

        public async Task UpdateAboutPageAboutUs(UpdateAboutPageAboutUsDto updateAboutPageAboutUsDto)
        {
            string query = "Update AboutPage.AboutUs Set Title=@title,SubTitle=@subTitle,Description1=@description1,Description2=@description2,ImgUrl=@imgUrl,VideoUrl=@videoUrl where AboutUsId=@aboutUsId";
            var parameters = new DynamicParameters();
            parameters.Add("@title", updateAboutPageAboutUsDto.Title);
            parameters.Add("@subTitle", updateAboutPageAboutUsDto.SubTitle);
            parameters.Add("@description1", updateAboutPageAboutUsDto.Description1);
            parameters.Add("@description2", updateAboutPageAboutUsDto.Description2);
            parameters.Add("@imgUrl", updateAboutPageAboutUsDto.ImgUrl);
            parameters.Add("@videoUrl", updateAboutPageAboutUsDto.VideoUrl);
            parameters.Add("@aboutUsId", updateAboutPageAboutUsDto.AboutUsId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }


    }
}
