using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.Users.Login;
using OpenRealtor.Application.Methods.Command.Users.Logout;
using OpenRealtor.Application.Methods.Command.Users.Register;

namespace OpenRealtor.API.Controllers
{
    public class UserController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginCommand command) => Ok(await Mediator.Send(command));

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)=> Ok(await Mediator.Send(command));
        
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout([FromBody] LogoutCommand command)=>Ok(await Mediator.Send(command));

    }
}
