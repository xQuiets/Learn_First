using LearnEmployees.Data;
using LearnEmployees.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace LearnEmployees.Controllers
{
    [Route("api/[controller]")] //задает базовый url, конт-имя кл.. 
    [ApiController] //апиконтр. включ функц. проверки модели и json
    public class UsersController : ControllerBase //базовый класс для апи   
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory; //запрашивает чтобы при каждом запросе
        public UsersController(IDbContextFactory<AppDbContext> contextFactory)//создавать новое подключение
        {
            _contextFactory = contextFactory;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        [ProducesDefaultResponseType]
        //акш-статус, иенуребл-коллекцию можно перебрать циклом, имя метода, взять id из строки запроса?
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetUsers([FromQuery] string? idUser)//обр. гет-запрса
        {
            // 1. Проверка на некорректный параметр (если передан не int, а строка)
            if (!string.IsNullOrWhiteSpace(idUser) && !int.TryParse(idUser, out _))//перед. строку в число и выд ошибку правильную
                return BadRequest(new ErrorResponse { Error = "Некорректный параметр idUser" });//400
            try
            {
                using var context = await _contextFactory.CreateDbContextAsync();//новый экзм. подключ.
                // 2. Формируем запрос
                var query = context.UserSystems.AsQueryable();//сработает после tolistasync
                // 3. Фильтрация (если idUser передан)
                if (!string.IsNullOrWhiteSpace(idUser))
                {
                    int id = int.Parse(idUser); //проверка на число
                    query = query.Where(u => u.IdUserSystem == id);
                }
                var users = await query.ToListAsync(); //выполн. запрос
                // 4. преобразование в DTO
                var result = users.Select(u => new UserDTO
                {
                    Id = u.IdUserSystem, //врем. имя
                    Login = u.Login,
                    FirstName = u.FirstName,
                    LastName = u.LastName
                }).ToList();
                return Ok(result);
            }
            catch (Exception)
            {
                // 5. Обработка ошибки БД
                return StatusCode(500, new ErrorResponse { Error = "Ошибка подключения к базе данных" });
            }
        }
    }
}