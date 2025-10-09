using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.ReferAFriend;
using OpenRealtor.Application.Methods.Command.Users.Email.ConfirmEmail;
using OpenRealtor.Application.Methods.Command.Users.Email.SendConfirmEmail;
using OpenRealtor.Application.Methods.Command.Users.Login;
using OpenRealtor.Application.Methods.Command.Users.Logout;
using OpenRealtor.Application.Methods.Command.Users.Password.ForgotPassword;
using OpenRealtor.Application.Methods.Command.Users.Password.ResetPassword;
using OpenRealtor.Application.Methods.Command.Users.Register;
using OpenRealtor.Application.Methods.Command.Users.Sms.AddPhoneVerification;
using OpenRealtor.Application.Methods.Command.Users.SocialMedia.LoginWithProvider;
using OpenRealtor.Application.Methods.Command.Users.Token.RefreshToken;
using OpenRealtor.Application.Methods.Command.Users.UpdateProfile;
using OpenRealtor.Application.Methods.Query.User.CheckResetPasswordToken;
using OpenRealtor.Application.Methods.Query.User.GetProfile;
using OpenRealtor.Application.Methods.Query.User.Sms.CheckPhoneVerification;

namespace OpenRealtor.API.Controllers
{
    public class UserController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginCommand command) => Ok(await Mediator.Send(command));

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command) => Ok(await Mediator.Send(command));

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Logout([FromQuery] LogoutCommand command) => Ok(await Mediator.Send(command));

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetProfile([FromQuery] GetProfileQuery query) => Ok(await Mediator.Send(query));

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> CheckPhoneVerification([FromQuery] CheckPhoneVerificationQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// check reset password token
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CheckResetPasswordToken([FromQuery] CheckResetPasswordTokenQuery query) => Ok(await Mediator.Send(query));

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileCommand command) => Ok(await Mediator.Send(command));

        [HttpPost]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command) => Ok(await Mediator.Send(command));

        [HttpPost]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailCommand command) => Ok(await Mediator.Send(command));


        [HttpPost]
        public async Task<IActionResult> SendConfirmEmail([FromBody] SendConfirmEmailCommand command) => Ok(await Mediator.Send(command));

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddPhoneVerification([FromBody] AddPhoneVerificationCommand command) => Ok(await Mediator.Send(command));


        [HttpPost]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command) => Ok(await Mediator.Send(command));

        [HttpPost]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command) => Ok(await Mediator.Send(command));

        [HttpPost]
        public async Task<IActionResult> LoginWithProvider([FromBody] LoginWithProviderCommand command) => Ok(await Mediator.Send(command));

        /// <summary>
        /// ReferAFriend
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> ReferAFriend([FromBody] ReferAFriendCommand command) => Ok(await Mediator.Send(command));
    }
}
