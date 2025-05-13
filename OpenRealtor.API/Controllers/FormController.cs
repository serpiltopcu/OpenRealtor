using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.Form.AddHomePreference;
using OpenRealtor.Application.Methods.Command.Offer.AddOffer;

namespace OpenRealtor.API.Controllers
{
    public class FormController : BaseController
    {
        /// <summary>
        /// AddHomePreferenceCommand
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddHomePreference([FromBody] AddHomePreferenceCommand command) => Ok(await Mediator.Send(command));

    }
}
