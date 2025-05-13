using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.Users.Login;
using OpenRealtor.Application.Methods.Command.Users.Logout;
using OpenRealtor.Application.Methods.Command.Users.Register;
using OpenRealtor.Application.Methods.Command.Users.Token.RefreshToken;
using OpenRealtor.Application.Methods.Command.Users.UpdateProfile;
using OpenRealtor.Application.Methods.Query.User.GetProfile;

namespace OpenRealtor.API.Controllers
{
    public class UserController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginCommand command) => Ok(await Mediator.Send(command));

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command) => Ok(await Mediator.Send(command));

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout([FromBody] LogoutCommand command) => Ok(await Mediator.Send(command));

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetProfile([FromQuery] GetProfileQuery query) => Ok(await Mediator.Send(query));

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileCommand command) => Ok(await Mediator.Send(command));

 
        [HttpPost]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command) => Ok(await Mediator.Send(command));

    }
}
