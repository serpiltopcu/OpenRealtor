using MediatR;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Helper;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Document.DeleteDocument
{
    public class DeleteDocumentCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<DeleteDocumentCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
        {
            return await DeleteDocument(request, cancellationToken);
        }

        private async Task<DefaultResponse> DeleteDocument(DeleteDocumentCommand request, CancellationToken cancellationToken)
        {
            var id = EncryptDecryptHelper.Decrypt(request.Id);
            if (id == null)
                return DefaultResponse.Failure("DocumentIsNotFound");

            var document = await context.UserDocuments.FindAsync([id], cancellationToken: cancellationToken);

            if (document == null) return DefaultResponse.Failure("DocumentIsNotFound");

            document.IsActive = false;
            document.DmlDate = DateTime.UtcNow;
            document.DmlType = DmlTypeModel.Delete;
            document.DmlUserId = currentUserService.GetUserId();

            await context.UserDocumentLogs.AddAsync(Domain.Entities.Users.UserDocument.AddLog(document), cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
            return DefaultResponse.Successful();
        }
    }
}
