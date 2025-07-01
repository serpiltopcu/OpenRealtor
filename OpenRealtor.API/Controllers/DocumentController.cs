using Microsoft.AspNetCore.Mvc;
using OpenRealtor.Application.Methods.Command.Contact.AddContactRequest;
using OpenRealtor.Application.Methods.Command.Document.DeleteDocument;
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
        /// delete by id
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] DeleteDocumentCommand command) => Ok(await Mediator.Send(command));
    }
}
