using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskTracker.API.Controllers
{
    public class UserController: ControllerBase
    {
        //Проверка на работу роли админ
        [HttpGet("admin-only")]
        [Authorize(Roles = "Admin")]
        public IActionResult OnlyForAdmin()
        {
            return Ok("Доступ разрешён только админам");
        }
        

    }
}
