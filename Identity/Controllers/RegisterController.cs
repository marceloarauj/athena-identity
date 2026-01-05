using Identity.Application.Dto.Input;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        [HttpPost]
        public IActionResult User(UserRegisterDto user)
        {

            return null;
        }

    }
}
