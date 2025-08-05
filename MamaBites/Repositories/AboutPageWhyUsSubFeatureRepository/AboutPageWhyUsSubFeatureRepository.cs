using Dapper;
using MamaBites_Api.Dtos.AboutPageWhyUsSubFeatureDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.AboutPageWhyUsSubFeatureRepository
{
    public class AboutPageWhyUsSubFeatureRepository : IAboutPageWhyUsSubFeatureRepository
    {
        private readonly Context _context;

        public AboutPageWhyUsSubFeatureRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateAboutPageWhyUsSubFeature(CreateAboutPageWhyUsSubFeatureDto createAboutPageWhyUsSubFeatureDto)
        {
            string query = "insert into AboutPage.WhyUsSubFeature (Description,IsActive) values (@description,@isActive)";
            var parameters = new DynamicParameters();
            parameters.Add("@description", createAboutPageWhyUsSubFeatureDto.Description);
            parameters.Add("@isActive", false);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteAboutPageWhyUsSubFeature(int id)
        {
            string query = "Delete From AboutPage.WhyUsSubFeature Where WhyUsSubFeatureId=@whyUsSubFeatureId";
            var parameters = new DynamicParameters();
            parameters.Add("whyUsSubFeatureId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<GetByIdAboutPageWhyUsSubFeatureDto> GetAboutPageWhyUsSubFeature(int id)
        {
            string query = "Select * From AboutPage.WhyUsSubFeature Where WhyUsSubFeatureId=@whyUsSubFeatureId";
            var parameters = new DynamicParameters();
            parameters.Add("@whyUsSubFeatureId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdAboutPageWhyUsSubFeatureDto>(query, parameters);
                return values;
            }
        }

        public async Task<List<ResultAboutPageWhyUsSubFeatureDto>> GetAllAboutPageWhyUsSubFeature()
        {
            string query = "Select * From AboutPage.WhyUsSubFeature";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultAboutPageWhyUsSubFeatureDto>(query);
                return values.ToList();
            }
        }

        public async Task IsActiveIsFalse(int id)
        {
            string query = "Update AboutPage.WhyUsSubFeature Set IsActive=0 where WhyUsSubFeatureId=@whyUsSubFeatureId";
            var parameters = new DynamicParameters();
            parameters.Add("@whyUsSubFeatureId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsActiveIsTrue(int id)
        {
            string query = "Update AboutPage.WhyUsSubFeature Set IsActive=1 where WhyUsSubFeatureId=@whyUsSubFeatureId";
            var parameters = new DynamicParameters();
            parameters.Add("@whyUsSubFeatureId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task UpdateAboutPageWhyUsSubFeature(UpdateAboutPageWhyUsSubFeatureDto updateAboutPageWhyUsSubFeatureDto)
        {
            string query = "Update AboutPage.WhyUsSubFeature Set Description=@description,IsActive=@isActive where WhyUsSubFeatureId=@whyUsSubFeatureId";
            var parameters = new DynamicParameters();
            parameters.Add("@description", updateAboutPageWhyUsSubFeatureDto.Description);
            parameters.Add("@isActive", false);
            parameters.Add("@whyUsSubFeatureId", updateAboutPageWhyUsSubFeatureDto.WhyUsSubFeatureId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
