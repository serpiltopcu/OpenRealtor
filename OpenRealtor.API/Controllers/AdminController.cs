using MediatR;
using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.Admin.Offer.SendOfferEmail;
using OpenRealtor.Application.Methods.Command.Admin.Offer.UpdateOfferStatus;
using OpenRealtor.Application.Methods.Command.Admin.User.SendSpecialMail;
using OpenRealtor.Application.Methods.Query.Admin.Dashboard.GetDashboardStats;
using OpenRealtor.Application.Methods.Query.Admin.Offer.GetOfferList;
using OpenRealtor.Application.Methods.Query.Admin.User.GetUserList;

namespace OpenRealtor.API.Controllers
{
    public class AdminController : BaseController
    {
        /// <summary>
        /// get dashboard data
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetDashboardStats([FromQuery] GetDashboardStatsQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// return all offer list
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetOfferList([FromQuery] GetOfferListQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// get user list
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetUserList([FromQuery] GetUserListQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// update offer status
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UpdateOfferStatus([FromBody] UpdateOfferStatusCommand query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// send mail for offer
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SendOfferEmail([FromBody] SendOfferEmailCommand query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// send special mail to user
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SendSpecialEmail([FromBody] SendSpecialMailCommand query) => Ok(await Mediator.Send(query));


    }
}
