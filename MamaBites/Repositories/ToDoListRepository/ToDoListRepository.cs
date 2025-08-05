using Dapper;
using MamaBites_Api.Dtos.ToDoListDtos;
using MamaBites_Api.Models.DapperContext;

namespace MamaBites_Api.Repositories.ToDoListRepository
{
    public class ToDoListRepository : IToDoListRepository
    {
        private readonly Context _context;

        public ToDoListRepository(Context context)
        {
            _context = context;
        }

        public async Task CreateToDoList(CreateToDoListDto createToDoListDto)
        {
            string query = "insert into ToDoList (Description) values (@description)";
            var parameters = new DynamicParameters();
            parameters.Add("@description", createToDoListDto.Description);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task DeleteToDoList(int id)
        {
            string query = "Delete From ToDoList Where ToDoListId=@toDoListId";
            var parameters = new DynamicParameters();
            parameters.Add("toDoListId", id);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }

        public async Task<List<ResultToDoListDto>> GetAllToDoList()
        {
            string query = "Select * From ToDoList ORDER BY ToDoListId DESC";
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryAsync<ResultToDoListDto>(query);
                return values.ToList();
            }
        }

        public async Task<GetByIdToDoListDto> GetToDoList(int id)
        {
            string query = "Select * From ToDoList Where ToDoListId=@toDoListId";
            var parameters = new DynamicParameters();
            parameters.Add("@toDoListId", id);
            using (var connection = _context.CreateConnection())
            {
                var values = await connection.QueryFirstOrDefaultAsync<GetByIdToDoListDto>(query, parameters);
                return values;
            }
        }

        public async Task UpdateToDoList(UpdateToDoListDto updateToDoListDto)
        {
            string query = "Update ToDoList Set Description=@description where ToDoListId=@toDoListId";
            var parameters = new DynamicParameters();
            parameters.Add("@description", updateToDoListDto.Description);
            parameters.Add("@toDoListId", updateToDoListDto.ToDoListId);
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
            }
        }
    }
}
