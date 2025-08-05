using Dapper;
using MamaBites_Api.Dtos.TestimonialDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.TestimonialRepository
{
    public class TestimonialRepository : ITestimonialRepository
    {
        private readonly Context _context;

        public TestimonialRepository(Context context)
        {
            _context = context;
        }
        public async Task CreateTestimonial(CreateTestimonialDto createTestimonialDto)
        {
            string query = "insert into Testimonial (Name,Occupation,Description,IsActive) values (@name,@occupation,@description,@isActive)";
            var parameters = new DynamicParameters();
            parameters.Add("@name", createTestimonialDto.Name);
            parameters.Add("@occupation", createTestimonialDto.Occupation);
            parameters.Add("@description", createTestimonialDto.Description);
            parameters.Add("@isActive", true);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteTestimonial(int id)
        {
            string query = "Delete From Testimonial Where TId=@tID";
            var parameters = new DynamicParameters();
            parameters.Add("tID", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultTestimonialDto>> GetAllTestimonial()
        {
            string query = "Select * From Testimonial";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultTestimonialDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdTestimonialDto> GetTestimonial(int id)
        {
            string query = "Select * From Testimonial Where TId=@tId";
            var parameters = new DynamicParameters();
            parameters.Add("@tId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdTestimonialDto>(query, parameters);
                return values;
            }
        }

        public async Task IsActiveIsFalse(int id)
        {
            string query = "Update Testimonial Set IsActive=0 where TId=@tId";
            var parameters = new DynamicParameters();
            parameters.Add("@tId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsActiveIsTrue(int id)
        {
            string query = "Update Testimonial Set IsActive=1 where TId=@tId";
            var parameters = new DynamicParameters();
            parameters.Add("@tId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task UpdateTestimonial(UpdateTestimonialDto updateTestimonialDto)
        {
            string query = "Update Testimonial Set Name=@name,Occupation=@occupation,Description=@description,IsActive=@isActive where TId=@tId";
            var parameters = new DynamicParameters();
            parameters.Add("@name", updateTestimonialDto.Name);
            parameters.Add("@occupation", updateTestimonialDto.Occupation);
            parameters.Add("@description", updateTestimonialDto.Description);
            parameters.Add("@isActive", updateTestimonialDto.IsActive);
            parameters.Add("@tId", updateTestimonialDto.TId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
