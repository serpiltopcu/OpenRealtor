using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.Contact.AddContactRequest;
using OpenRealtor.Application.Methods.Command.Form.AddHomePreference;

namespace OpenRealtor.API.Controllers
{
    public class ContactUsController : BaseController
    {
        /// <summary>
        /// add contact request
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddContactRequest([FromBody] AddContactRequestCommand command) => Ok(await Mediator.Send(command));
    }
}
