using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.TaskTimeline.UpdateStatus;
using OpenRealtor.Application.Methods.Query.TaskTimeline.GetList;

namespace OpenRealtor.API.Controllers
{
    public class TaskController : BaseController
    {
        /// <summary>
        /// return list
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] GetListQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// update status
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateStatusCommand query) => Ok(await Mediator.Send(query));
    }
}
