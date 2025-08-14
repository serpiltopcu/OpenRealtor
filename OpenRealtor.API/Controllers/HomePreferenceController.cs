using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.HomePreference.AddHomePreference;
using OpenRealtor.Application.Methods.Command.HomePreference.DeleteHomePreference;
using OpenRealtor.Application.Methods.Command.HomePreference.UpdateHomePreference;
using OpenRealtor.Application.Methods.Command.Offer.AddOffer;
using OpenRealtor.Application.Methods.Query.HomePreference.GetDetail;
using OpenRealtor.Application.Methods.Query.HomePreference.GetList;

namespace OpenRealtor.API.Controllers
{
    
    public class HomePreferenceController : BaseController
    {
        /// <summary>
        /// AddHomePreferenceCommand
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddHomePreference([FromBody] AddHomePreferenceCommand command) => Ok(await Mediator.Send(command));

        /// <summary>
        /// Update
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateHomePreference([FromBody] UpdateHomePreferenceCommand command) => Ok(await Mediator.Send(command));


        /// <summary>
        /// delete by id
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] DeleteHomePreferenceCommand command) => Ok(await Mediator.Send(command));


        /// <summary>
        /// return  list
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] GetListQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// return  detail by id
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetDetail([FromQuery] GetDetailQuery query) => Ok(await Mediator.Send(query));

    }
}
