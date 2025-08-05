using Dapper;
using MamaBites_Api.Dtos.AboutPageSubFeatureDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.AboutPageSubFeatureRepository
{
    public class AboutPageSubFeatureRepository : IAboutPageSubFeatureRepository
    {
        private readonly Context _context;

        public AboutPageSubFeatureRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateAboutPageSubFeature(CreateAboutPageSubFeatureDto createAboutPageSubFeatureDto)
        {
            string query = "insert into AboutPage.SubFeature (Icon,Title,Description,IsActive) values (@icon,@title,@description,@isActive)";
            var parameters = new DynamicParameters();
            parameters.Add("@icon", createAboutPageSubFeatureDto.Icon);
            parameters.Add("@title", createAboutPageSubFeatureDto.Title);
            parameters.Add("@description", createAboutPageSubFeatureDto.Description);
            parameters.Add("@isActive", false);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteAboutPageSubFeature(int id)
        {
            string query = "Delete From AboutPage.SubFeature Where SubFeatureId=@subFeatureId";
            var parameters = new DynamicParameters();
            parameters.Add("subFeatureId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<GetByIdAboutPageSubFeatureDto> GetAboutPageSubFeature(int id)
        {
            string query = "Select * From AboutPage.SubFeature Where SubFeatureId=@subFeatureId";
            var parameters = new DynamicParameters();
            parameters.Add("@subFeatureId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdAboutPageSubFeatureDto>(query, parameters);
                return values;
            }
        }

        public async Task<List<ResultAboutPageSubFeatureDto>> GetAllAboutPageSubFeature()
        {
            string query = "Select * From AboutPage.SubFeature";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultAboutPageSubFeatureDto>(query);
                return values.ToList();
            }
        }

        public async Task IsActiveIsFalse(int id)
        {
            string query = "Update AboutPage.SubFeature Set IsActive=0 where SubFeatureId=@subFeatureId";
            var parameters = new DynamicParameters();
            parameters.Add("@subFeatureId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsActiveIsTrue(int id)
        {
            string query = "Update AboutPage.SubFeature Set IsActive=1 where SubFeatureId=@subFeatureId";
            var parameters = new DynamicParameters();
            parameters.Add("@subFeatureId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task UpdateAboutPageSubFeature(UpdateAboutPageSubFeatureDto updateAboutPageSubFeatureDto)
        {
            string query = "Update AboutPage.SubFeature Set Icon=@icon,Title=@title,Description=@description,IsActive=@isActive where SubFeatureId=@subFeatureId";
            var parameters = new DynamicParameters();
            parameters.Add("@icon", updateAboutPageSubFeatureDto.Icon);
            parameters.Add("@title", updateAboutPageSubFeatureDto.Title);
            parameters.Add("@description", updateAboutPageSubFeatureDto.Description);
            parameters.Add("@isActive", false);
            parameters.Add("@subFeatureId", updateAboutPageSubFeatureDto.SubFeatureId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
