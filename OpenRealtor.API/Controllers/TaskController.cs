using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Query.Task.GetList;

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
    }
}
