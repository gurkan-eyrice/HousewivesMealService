using Dapper;
using MamaBites_Api.Dtos.PSingleAmenitiesDtos;
using MamaBites_Api.Dtos.PSingleDtos;
using MamaBites_Api.Dtos.PSingleImgDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.DashBoardRepository
{
    public class DashBoardRepository : IDashBoardRepository
    {
        private readonly Context _context;

        public DashBoardRepository(Context context)
        {
            _context = context;
        }

        public int ActiveSalerCount()
        {
            string query = "Select Count(*) From [User] where Role=2 AND IsActive=1";
            using (var connection = _context.CreateConnection())
            {
                var values = connection.QueryFirstOrDefault<int>(query);
                return values;
            }
        }

        public int ActiveCustomerCount()
        {
            string query = "Select Count(*) From [User] where Role=3 AND IsActive=1";
            using (var connection = _context.CreateConnection())
            {
                var values = connection.QueryFirstOrDefault<int>(query);
                return values;
            }
        }

        public int ActiveBranchCount()
        {
            string query = "Select Count(*) From [User] where Role=4 AND IsActive=1";
            using (var connection = _context.CreateConnection())
            {
                var values = connection.QueryFirstOrDefault<int>(query);
                return values;
            }
        }

        public int TotalPSCount()
        {
            string query = "Select Count(*) From PropertySingle";
            using (var connection = _context.CreateConnection())
            {
                var values = connection.QueryFirstOrDefault<int>(query);
                return values;
            }
        }

        public int TotalOrderCountDaily()
        {
            string query = "Select Count(*) From [Order] WHERE CAST(CreatedDate AS DATE) = CAST(GETDATE() AS DATE)";
            using (var connection = _context.CreateConnection())
            {
                var values = connection.QueryFirstOrDefault<int>(query);
                return values;
            }
        }

        public decimal TotalOrderPriceDaily()
        {
            string query = @"SELECT SUM(CAST(ps.Price AS DECIMAL(18,2))) FROM [Order] o JOIN PropertySingle ps ON o.PSingleId = ps.PSId WHERE CAST(o.CreatedDate AS DATE) = CAST(GETDATE() AS DATE)";
            using (var connection = _context.CreateConnection())
            {
                var values = connection.QueryFirstOrDefault<decimal?>(query);
                return values ?? 0;
            }
        }

        public string BestMealHasPS()
        {
            string query = @"SELECT TOP 1 m.Name FROM PropertySingle ps JOIN Meal m ON ps.MealId = m.MealId GROUP BY ps.MealId, m.Name ORDER BY COUNT(ps.MealId) DESC";
            using (var connection = _context.CreateConnection())
            {
                var values = connection.QueryFirstOrDefault<string>(query);
                return values ?? "Henüz veri yok";
            }
        }

        public string LeastMealHasPS()
        {
            string query = @"SELECT TOP 1 m.Name FROM PropertySingle ps JOIN Meal m ON ps.MealId = m.MealId GROUP BY ps.MealId, m.Name ORDER BY COUNT(ps.MealId) ASC";
            using (var connection = _context.CreateConnection())
            {
                var values = connection.QueryFirstOrDefault<string>(query);
                return values ?? "Henüz veri yok";
            }
        }

        public string BestSellingMealToday()
        {
            string query = @"SELECT TOP 1 m.Name FROM [Order] o JOIN PropertySingle ps ON o.PSingleId = ps.PSId JOIN Meal m ON ps.MealId = m.MealId WHERE CAST(o.CreatedDate AS DATE) = CAST(GETDATE() AS DATE) GROUP BY m.Name ORDER BY COUNT(*) DESC";

            using (var connection = _context.CreateConnection())
            {
                var value = connection.QueryFirstOrDefault<string>(query);
                return value ?? "Bugün hiç satış yapılmadı";
            }
        }

        public string LeastSellingMealToday()
        {
            string query = @"SELECT TOP 1 m.Name FROM [Order] o JOIN PropertySingle ps ON o.PSingleId = ps.PSId JOIN Meal m ON ps.MealId = m.MealId WHERE CAST(o.CreatedDate AS DATE) = CAST(GETDATE() AS DATE) GROUP BY m.Name ORDER BY COUNT(*) ASC";

            using (var connection = _context.CreateConnection())
            {
                var value = connection.QueryFirstOrDefault<string>(query);
                return value ?? "Bugün hiç satış yapılmadı";
            }
        }

        public string BestSellingDealerToday()
        {
            string query = @"SELECT TOP 1 u.Name + ' ' + u.Surname AS FullName FROM [Order] o JOIN [User] u ON o.DealerId = u.UserId WHERE CAST(o.CreatedDate AS DATE) = CAST(GETDATE() AS DATE) GROUP BY u.Name, u.Surname ORDER BY COUNT(*) DESC";

            using (var connection = _context.CreateConnection())
            {
                var value = connection.QueryFirstOrDefault<string>(query);
                return value ?? "Bugün satış yapan kullanıcı yok";
            }
        }

        public string BestSellingPropertySingleToday()
        {
            string query = @"SELECT TOP 1 ps.Name FROM [Order] o JOIN PropertySingle ps ON o.PSingleId = ps.PSId WHERE CAST(o.CreatedDate AS DATE) = CAST(GETDATE() AS DATE) GROUP BY ps.Name ORDER BY COUNT(o.PSingleId) DESC";

            using (var connection = _context.CreateConnection())
            {
                var value = connection.QueryFirstOrDefault<string>(query);
                return value ?? "Bugün sipariş yok";
            }
        }

        public async Task<List<ResultPSingleWithImagesDto>> GetLast5PSingleAsync()
        {
            string query = @"SELECT ps.PSId, ps.Name, ps.Description1, ps.Description2, ps.Price, ps.VideoUrl, ps.MealId, u.UserName, m.Name AS MealName, ps.IsActive, psi.PSImageId, psi.Url, pa.AmenitiesId, pa.AmenitiesName FROM (SELECT TOP 5 * FROM PropertySingle ORDER BY PSId DESC) ps JOIN [User] u ON ps.UserId = u.UserId JOIN Meal m ON ps.MealId = m.MealId LEFT JOIN PropertySingleImg psi ON ps.PSId = psi.PSId LEFT JOIN PropertySingleAmenities pa ON ps.PSId = pa.PSId ORDER BY ps.PSId DESC";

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
                    splitOn: "PSImageId,AmenitiesId"
                );

                return result.Distinct().ToList();
            }
        }

    }
}
