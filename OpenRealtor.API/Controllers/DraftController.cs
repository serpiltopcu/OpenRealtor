using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.Drafts.AddDraft;
using OpenRealtor.Application.Methods.Query.Drafts.Get;
using OpenRealtor.Application.Methods.Query.Drafts.GetList;

namespace OpenRealtor.API.Controllers
{
    public class DraftController : BaseController
    {
        /// <summary>
        /// get list
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] GetListQuery query) => Ok(await Mediator.Send(query));


        /// <summary>
        /// get draft data by day
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetDraft([FromQuery] GetQuery query) => Ok(await Mediator.Send(query));



        [HttpPost]
        public async Task<IActionResult> AddDraft([FromBody] AddDraftCommand command) => Ok(await Mediator.Send(command));
    }
}
