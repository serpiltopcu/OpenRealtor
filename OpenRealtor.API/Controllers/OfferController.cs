using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.Offer.AddOffer;
using OpenRealtor.Application.Methods.Command.Offer.AddOfferPdfDocument;
using OpenRealtor.Application.Methods.Command.Offer.AddOfferPdfDocumentFromForm;
using OpenRealtor.Application.Methods.Command.Offer.AddPreparation;
using OpenRealtor.Application.Methods.Command.Offer.DeleteOffer;
using OpenRealtor.Application.Methods.Command.Offer.UpdateOffer;
using OpenRealtor.Application.Methods.Command.Users.AddRating;
using OpenRealtor.Application.Methods.Query.Offer.CheckFirstOffer;
using OpenRealtor.Application.Methods.Query.Offer.CheckHasOfferPreparation;
using OpenRealtor.Application.Methods.Query.Offer.GetDetail;
using OpenRealtor.Application.Methods.Query.Offer.GetDocumentListByOfferId;
using OpenRealtor.Application.Methods.Query.Offer.GetList;
using OpenRealtor.Application.Methods.Query.Offer.GetPdfDocumentByOfferId;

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
        /// get detail by id
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetDetail([FromQuery] GetDetailQuery query) => Ok(await Mediator.Send(query));


        /// <summary>
        /// check user's a any preparation
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CheckHasOfferPreparation([FromQuery] CheckHasOfferPreparationQuery query) => Ok(await Mediator.Send(query));

        
        /// <summary>
        /// add step 0
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> AddPreparation([FromBody] AddPreparationCommand command) => Ok(await Mediator.Send(command));

        /// <summary>
        /// add offer
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddOffer([FromBody] AddOfferCommand command) => Ok(await Mediator.Send(command));

        /// <summary>
        /// update offer
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UpdateOffer([FromBody] UpsertOfferCommand command) => Ok(await Mediator.Send(command));

        /// <summary>
        /// Delete by id
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] DeleteOfferCommand command) => Ok(await Mediator.Send(command));

        /// <summary>
        /// add rating
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddRating([FromBody] AddRatingCommand command) => Ok(await Mediator.Send(command));


        /// <summary>
        /// add pdf document
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddOfferPdfDocument([FromBody] AddOfferPdfDocumentCommand command) => Ok(await Mediator.Send(command));

        /// <summary>
        /// multipart/form-data
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddOfferPdfDocumentFromForm([FromForm] AddOfferPdfDocumentFromFormCommand command) => Ok(await Mediator.Send(command));


        /// <summary>
        /// return pdf 
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetPdfDocumentByOfferId([FromQuery] GetPdfDocumentByOfferIdQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// CheckFirstOffer for user, it it return true, we show step 9 on offer page
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CheckFirstOffer([FromQuery] CheckFirstOfferQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// GetDocumentListByOfferId and userId
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetDocumentListByOfferId([FromQuery] GetDocumentListByOfferIdQuery query) => Ok(await Mediator.Send(query));
    }
}
