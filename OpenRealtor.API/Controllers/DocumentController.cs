using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.Document.AddDocument;
using OpenRealtor.Application.Methods.Command.Document.DeleteDocument;
using OpenRealtor.Application.Methods.Command.Document.UpdateDocumentName;
using OpenRealtor.Application.Methods.Query.Documents.GetAllList;
using OpenRealtor.Application.Methods.Query.Documents.GetList;

namespace OpenRealtor.API.Controllers
{
    public class DocumentController : BaseController
    {
        /// <summary>
        /// return list
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] GetListQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// return all list for dashboard- document list
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllList([FromQuery] GetAllListQuery query) => Ok(await Mediator.Send(query));

        /// <summary>
        /// add new document
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddDocumentCommand command) => Ok(await Mediator.Send(command));

        /// <summary>
        /// UpdateDocumentName
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UpdateDocumentName([FromBody] UpdateDocumentNameCommand command) => Ok(await Mediator.Send(command));

        /// <summary>
        /// delete by id
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] DeleteDocumentCommand command) => Ok(await Mediator.Send(command));
    }
}
