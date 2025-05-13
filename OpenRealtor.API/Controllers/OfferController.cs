using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.Offer.AddOffer;
using OpenRealtor.Application.Methods.Command.Offer.UpdateOffer;
using OpenRealtor.Application.Methods.Command.Users.UpdateProfile;
using OpenRealtor.Application.Methods.Query.Offer.GetList;
using OpenRealtor.Application.Methods.Query.User.GetProfile;

namespace OpenRealtor.API.Controllers
{

    /// <summary>
    /// Offers
    /// </summary>
    [Authorize]
    public class OfferController : BaseController
    {
        /// <summary>
        /// return offer list
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] GetListQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// add offer
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> AddOffer([FromBody] AddOfferCommand command) => Ok(await Mediator.Send(command));

        /// <summary>
        /// update offer
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UpdateOffer([FromBody] UpdateOfferCommand command) => Ok(await Mediator.Send(command));
    }
}
