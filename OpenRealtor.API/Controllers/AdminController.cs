using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.Admin.HomePreference.DeleteHomePreference;
using OpenRealtor.Application.Methods.Command.Admin.Offer.SendOfferEmail;
using OpenRealtor.Application.Methods.Command.Admin.Offer.UpdateOfferStatus;
using OpenRealtor.Application.Methods.Command.Admin.User.SendSpecialMail;
using OpenRealtor.Application.Methods.Query.Admin.Dashboard.GetDashboardStats;
using OpenRealtor.Application.Methods.Query.Admin.Feedback;
using OpenRealtor.Application.Methods.Query.Admin.HomePreference.GetHomePreferenceList;
using OpenRealtor.Application.Methods.Query.Admin.Offer.GetDocumentListByOfferId;
using OpenRealtor.Application.Methods.Query.Admin.Offer.GetOfferList;
using OpenRealtor.Application.Methods.Query.Admin.Offer.GetPdfData;
using OpenRealtor.Application.Methods.Query.Admin.ReferAFriend;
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
        /// GetDocumentListByOfferId and userId
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetDocumentListByOfferId([FromQuery] GetDocumentListByOfferIdQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// Retrieves a list of home preferences based on the specified query parameters.
        /// </summary>
        /// <remarks>This method processes the query asynchronously and uses the mediator pattern to
        /// handle the request. Ensure that the <paramref name="query"/> parameter is properly populated before calling
        /// this method.</remarks>
        /// <param name="query">The query parameters used to filter and retrieve the home preferences. Cannot be null.</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of home preferences that match the query parameters. The
        /// result is wrapped in an HTTP 200 OK response.</returns>
        [HttpGet]
        public async Task<IActionResult> GetHomePreferenceList([FromQuery] GetHomePreferenceListQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// get user list
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetUserList([FromQuery] GetUserListQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// return offer pdf data
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetPdfData([FromQuery] GetPdfDataQuery query) => Ok(await Mediator.Send(query));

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

        /// <summary>
        /// DeleteHomePreference
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> DeleteHomePreference([FromBody] DeleteHomePreferenceCommand query) => Ok(await Mediator.Send(query));

        #region Other
        /// <summary>
        /// return refer a friend list
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetReferAFriendList([FromQuery] GetReferAFriendQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// return feedback list
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetFeedBackList([FromQuery] GetFeedBackQuery query) => Ok(await Mediator.Send(query));
        #endregion


    }
}
