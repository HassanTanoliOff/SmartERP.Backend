using Microsoft.AspNetCore.Mvc;

namespace SmartERP.API.Controllers;

public class UserController : BaseController
{
    public UserController() { }

    [HttpPost("create")]
    public async Task CreateUser() { }
}
