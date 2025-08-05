using Dapper;
using MamaBites_Api.Dtos.TestimonialPartDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.TestimonialPartRepository
{
    public class TestimonialPartRepository : ITestimonialPartRepository
    {
        private readonly Context _context;

        public TestimonialPartRepository(Context context)
        {
            _context = context;
        }
        public async Task<List<ResultTestimonialPartDto>> GetAllTestimonialPart()
        {
            string query = "Select * From TestimonialPart";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultTestimonialPartDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdTestimonialPartDto> GetTestimonialPart(int id)
        {
            string query = "Select * From TestimonialPart Where TPId=@tPId";
            var parameters = new DynamicParameters();
            parameters.Add("@tPId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdTestimonialPartDto>(query, parameters);
                return values;
            }
        }

        public async Task UpdateTestimonialPart(UpdateTestimonialPartDto testimonialPartDto)
        {
            string query = "Update TestimonialPart Set Title=@title,SubTitle=@subTitle,CustomerNumber=@cutomerNumber,NumberName=@numberName,ImgUrl=@imgUrl where TPId=@tPId";
            const int TPId = 1;
            var parameters = new DynamicParameters();
            parameters.Add("@title", testimonialPartDto.Title);
            parameters.Add("@subTitle", testimonialPartDto.SubTitle);
            parameters.Add("@cutomerNumber", testimonialPartDto.CustomerNumber);
            parameters.Add("@numberName", testimonialPartDto.NumberName);
            parameters.Add("@imgUrl", testimonialPartDto.ImgUrl);
            parameters.Add("@tPId", TPId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
