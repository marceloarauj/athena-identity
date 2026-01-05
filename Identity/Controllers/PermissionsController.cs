using AthenaUnionLibrary.ApiResponse;
using Identity.Application.Applications;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Identity.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermissionController(PermissionApplication permissionApplication) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var teste = AthenaApiResponse<string>.Ok("Permission Service is running");
            return Ok(teste);
        }
    }
}