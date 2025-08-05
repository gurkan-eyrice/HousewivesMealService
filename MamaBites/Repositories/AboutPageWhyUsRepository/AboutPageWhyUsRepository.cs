using Dapper;
using MamaBites_Api.Dtos.AboutPageWhyUsDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.AboutPageWhyUsRepository
{
    public class AboutPageWhyUsRepository : IAboutPageWhyUsRepository
    {
        private readonly Context _context;

        public AboutPageWhyUsRepository(Context context)
        {
            _context = context;
        }

        public async Task<GetByIdAboutPageWhyUsDto> GetAboutPageWhyUs(int id)
        {
            string query = "Select * From AboutPage.WhyUs Where WhyUsId=@whyUsId";
            var parameters = new DynamicParameters();
            parameters.Add("@whyUsId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdAboutPageWhyUsDto>(query, parameters);
                return values;
            }
        }

        public async Task<List<ResultAboutPageWhyUsDto>> GetAllAboutPageWhyUs()
        {
            string query = "Select * From AboutPage.WhyUs";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultAboutPageWhyUsDto>(query);
                return values.ToList();
            }
        }

        public async Task UpdateAboutPageWhyUs(UpdateAboutPageWhyUsDto updateAboutPageWhyUsDto)
        {
            string query = "Update AboutPage.WhyUs Set Title=@title,SubTitle=@subTitle,Description1=@description1,ImgUrl=@imgUrl where WhyUsId=@whyUsId";
            const int WhyUsId = 1;
            var parameters = new DynamicParameters();
            parameters.Add("@title", updateAboutPageWhyUsDto.Title);
            parameters.Add("@subTitle", updateAboutPageWhyUsDto.SubTitle);
            parameters.Add("@description1", updateAboutPageWhyUsDto.Description1);
            parameters.Add("@imgUrl", updateAboutPageWhyUsDto.ImgUrl);
            parameters.Add("@whyUsId", WhyUsId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
