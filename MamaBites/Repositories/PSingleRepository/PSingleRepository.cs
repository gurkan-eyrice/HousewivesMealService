using Dapper;
using MamaBites_Api.Dtos.PSingleAmenitiesDtos;
using MamaBites_Api.Dtos.PSingleDtos;
using MamaBites_Api.Dtos.PSingleImgDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.PSingleRepository
{
    public class PSingleRepository : IPSingleRepository
    {
        private readonly Context _context;

        public PSingleRepository(Context context)
        {
            _context = context;
        }

        public async Task<int> CreatePSingle(CreatePSingleDto createPSingleDto)
        {
            string query = "insert into PropertySingle (Name,Description1,Description2,Price,VideoUrl,UserId,MealId,IsActive) values (@name,@description1,@description2,@price,@videoUrl,@userId,@mealId,@isActive); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            var parameters = new DynamicParameters();
            parameters.Add("@name", createPSingleDto.Name);
            parameters.Add("@description1", createPSingleDto.Description1);
            parameters.Add("@description2", createPSingleDto.Description2);
            parameters.Add("@price", createPSingleDto.Price);
            parameters.Add("@videoUrl", createPSingleDto.VideoUrl);
            parameters.Add("@userId", createPSingleDto.UserId);
            parameters.Add("@mealId", createPSingleDto.MealId);
            parameters.Add("@isActive", true);
            using (var connection = _context.CreateConnection())
            {
                int newId = await connection.ExecuteScalarAsync<int>(query, parameters);
                return newId;
            }
        }

        public async Task<int> DeletePSingle(int id)
        {
            string query = "SELECT PSId FROM PropertySingle WHERE PSId = @pSId; DELETE FROM PropertySingle WHERE PSId = @pSId;";
            var parameters = new DynamicParameters();
            parameters.Add("pSId", id);

            using (var connection = _context.CreateConnection())
            {
                // Öncelikle silinecek öğenin ID'sini alıyoruz
                int deletedId = await connection.ExecuteScalarAsync<int>(query, parameters);
                return deletedId; // Silinen ID'yi geri döndürüyoruz
            }
        }

        public async Task<List<ResultPSingleDto>> GetAllPSingle()
        {
            string query = "Select * From PropertySingle";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultPSingleDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdPSingleDto> GetPSingle(int id)
        {
            string query = "Select * From PropertySingle Where PSId=@pSId";
            var parameters = new DynamicParameters();
            parameters.Add("@pSId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdPSingleDto>(query, parameters);
                return values;
            }
        }

        public async Task<GetByIdPSingleWithUserEmailDto> GetPSingleWithEmail(int id)
        {
            string query = @"SELECT ps.PSId, ps.Name, ps.Description1, ps.Description2, ps.Price, ps.VideoUrl, ps.UserId, ps.MealId, ps.IsActive,u.Email FROM PropertySingle ps INNER JOIN [User] u ON ps.UserId = u.UserId WHERE ps.PSId = @pSId";

            var parameters = new DynamicParameters();
            parameters.Add("@pSId", id);

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdPSingleWithUserEmailDto>(query, parameters);
                return values;
            }
        }

        public async Task<GetByIdPSingleWithUserCityDto> GetPSingleWithUserCity(int id)
        {
            string query = @"SELECT ps.PSId, ps.Name, ps.Description1, ps.Description2, ps.Price, ps.VideoUrl, ps.UserId, ps.MealId, ps.IsActive,u.City FROM PropertySingle ps INNER JOIN [User] u ON ps.UserId = u.UserId WHERE ps.PSId = @pSId";

            var parameters = new DynamicParameters();
            parameters.Add("@pSId", id);

            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdPSingleWithUserCityDto>(query, parameters);
                return values;
            }
        }

        public async Task<List<ResultPSingleWithImagesDto>> GetPSingleByMealAsync(int id)
        {
            string query = "SELECT ps.PSId, ps.Name, ps.Description1, ps.Description2, ps.Price, ps.VideoUrl, ps.MealId,  u.UserName, u.ImgUrl, m.Name AS MealName, ps.IsActive, psi.PSImageId, psi.Url, pa.AmenitiesId, pa.AmenitiesName FROM PropertySingle ps JOIN [User] u ON ps.UserId = u.UserId JOIN Meal m ON ps.MealId = m.MealId LEFT JOIN PropertySingleImg psi ON ps.PSId = psi.PSId LEFT JOIN PropertySingleAmenities pa ON ps.PSId = pa.PSId WHERE ps.MealId = @MealId";

            var parameters = new DynamicParameters();
            parameters.Add("@MealId", id);

            using (var connection = _context.CreateConnection())
            {
                var propertyDictionary = new Dictionary<int, ResultPSingleWithImagesDto>();

                var result = await connection.QueryAsync<ResultPSingleWithImagesDto, ResultPSingleImgDto, ResultPSingleAmenitiesDto, ResultPSingleWithImagesDto>(
                    query,
                    (property, image, amenity) =>
                    {
                        if (!propertyDictionary.TryGetValue(property.PSId, out var existingProperty))
                        {
                            existingProperty = property;
                            existingProperty.Images = new List<ResultPSingleImgDto>();
                            existingProperty.Amenities = new List<ResultPSingleAmenitiesDto>();
                            propertyDictionary[property.PSId] = existingProperty;
                        }

                        if (image != null && !existingProperty.Images.Any(i => i.PSImageId == image.PSImageId))
                        {
                            existingProperty.Images.Add(image);
                        }

                        if (amenity != null && !existingProperty.Amenities.Any(a => a.AmenitiesId == amenity.AmenitiesId))
                        {
                            existingProperty.Amenities.Add(amenity);
                        }

                        return existingProperty;
                    },
                    parameters,
                    splitOn: "PSImageId,AmenitiesId"
                );

                return result.Distinct().ToList();
            }
        }

        public async Task<List<ResultPSingleWithUserCityDto>> GetPSingleByUserCityAsync(int id)
        {
            string query = "SELECT ps.PSId, ps.Name, ps.Description1, ps.Description2, ps.Price, ps.VideoUrl, ps.MealId,  u.UserName, u.ImgUrl, u.City, m.Name AS MealName, ps.IsActive, psi.PSImageId, psi.Url, pa.AmenitiesId, pa.AmenitiesName FROM PropertySingle ps JOIN [User] u ON ps.UserId = u.UserId JOIN Meal m ON ps.MealId = m.MealId LEFT JOIN PropertySingleImg psi ON ps.PSId = psi.PSId LEFT JOIN PropertySingleAmenities pa ON ps.PSId = pa.PSId WHERE ps.MealId = @MealId";

            var parameters = new DynamicParameters();
            parameters.Add("@MealId", id);

            using (var connection = _context.CreateConnection())
            {
                var propertyDictionary = new Dictionary<int, ResultPSingleWithUserCityDto>();

                var result = await connection.QueryAsync<ResultPSingleWithUserCityDto, ResultPSingleImgDto, ResultPSingleAmenitiesDto, ResultPSingleWithUserCityDto>(
                    query,
                    (property, image, amenity) =>
                    {
                        if (!propertyDictionary.TryGetValue(property.PSId, out var existingProperty))
                        {
                            existingProperty = property;
                            existingProperty.Images = new List<ResultPSingleImgDto>();
                            existingProperty.Amenities = new List<ResultPSingleAmenitiesDto>();
                            propertyDictionary[property.PSId] = existingProperty;
                        }

                        if (image != null && !existingProperty.Images.Any(i => i.PSImageId == image.PSImageId))
                        {
                            existingProperty.Images.Add(image);
                        }

                        if (amenity != null && !existingProperty.Amenities.Any(a => a.AmenitiesId == amenity.AmenitiesId))
                        {
                            existingProperty.Amenities.Add(amenity);
                        }

                        return existingProperty;
                    },
                    parameters,
                    splitOn: "PSImageId,AmenitiesId"
                );

                return result.Distinct().ToList();
            }
        }

        public async Task<List<ResultPSingleWithMealUserByUserDto>> GetPSingleByUserAsync(int id)
        {
            string query = "SELECT ps.PSId,ps.Name,ps.Description1,ps.Description2,ps.Price,ps.VideoUrl,u.UserName,m.Name AS MealName,ps.IsActive FROM PropertySingle ps JOIN [User] u ON ps.UserId = u.UserId JOIN Meal m ON ps.MealId = m.MealId WHERE ps.UserId = @UserId;";
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultPSingleWithMealUserByUserDto>(query, parameters);
                return values.ToList();
            }
        }

        public async Task<List<ResultPSingleWithImagesDto>> GetPSingleWithImagesAsync(int id)
        {
            string query = "SELECT ps.PSId, ps.Name, ps.Description1, ps.Description2, ps.Price, ps.VideoUrl, ps.MealId,  u.UserName, m.Name AS MealName, ps.IsActive, psi.PSImageId, psi.Url, pa.AmenitiesId, pa.AmenitiesName FROM PropertySingle ps JOIN [User] u ON ps.UserId = u.UserId JOIN Meal m ON ps.MealId = m.MealId LEFT JOIN PropertySingleImg psi ON ps.PSId = psi.PSId LEFT JOIN PropertySingleAmenities pa ON ps.PSId = pa.PSId WHERE ps.UserId = @UserId";

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", id);

            using (var connection = _context.CreateConnection())
            {
                var propertyDictionary = new Dictionary<int, ResultPSingleWithImagesDto>();

                var result = await connection.QueryAsync<ResultPSingleWithImagesDto, ResultPSingleImgDto, ResultPSingleAmenitiesDto, ResultPSingleWithImagesDto>(
                    query,
                    (property, image, amenity) =>
                    {
                        if (!propertyDictionary.TryGetValue(property.PSId, out var existingProperty))
                        {
                            existingProperty = property;
                            existingProperty.Images = new List<ResultPSingleImgDto>();
                            existingProperty.Amenities = new List<ResultPSingleAmenitiesDto>();
                            propertyDictionary[property.PSId] = existingProperty;
                        }

                        if (image != null && !existingProperty.Images.Any(i => i.PSImageId == image.PSImageId))
                        {
                            existingProperty.Images.Add(image);
                        }

                        if (amenity != null && !existingProperty.Amenities.Any(a => a.AmenitiesId == amenity.AmenitiesId))
                        {
                            existingProperty.Amenities.Add(amenity);
                        }

                        return existingProperty;
                    },
                    parameters,
                    splitOn: "PSImageId,AmenitiesId"
                );

                return result.Distinct().ToList();
            }
        }

        public async Task IsActiveIsFalse(int id)
        {
            string query = "Update PropertySingle Set IsActive=0 where PSId=@pSId";
            var parameters = new DynamicParameters();
            parameters.Add("@pSId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task IsActiveIsTrue(int id)
        {
            string query = "Update PropertySingle Set IsActive=1 where PSId=@pSId";
            var parameters = new DynamicParameters();
            parameters.Add("@pSId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task UpdatePSingle(UpdatePSingleDto updatePSingleDto)
        {
            string query = "Update PropertySingle Set Name=@name,Description1=@description1,Description2=@description2,Price=@price,VideoUrl=@videoUrl,UserId=@userId,MealId=@mealId,IsActive=@isActive where PSId=@pSId";
            var parameters = new DynamicParameters();
            parameters.Add("@name", updatePSingleDto.Name);
            parameters.Add("@description1", updatePSingleDto.Description1);
            parameters.Add("@description2", updatePSingleDto.Description2);
            parameters.Add("@price", updatePSingleDto.Price);
            parameters.Add("@videoUrl", updatePSingleDto.VideoUrl);
            parameters.Add("@userId", updatePSingleDto.UserId);
            parameters.Add("@mealId", updatePSingleDto.MealId);
            parameters.Add("@isActive", updatePSingleDto.IsActive);
            parameters.Add("@pSId", updatePSingleDto.PSId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
