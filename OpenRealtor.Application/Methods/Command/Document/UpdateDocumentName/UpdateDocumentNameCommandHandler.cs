using MediatR;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Document.UpdateDocumentName
{
    internal class UpdateDocumentNameCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<UpdateDocumentNameCommand, DefaultResponse>
    {
        private readonly long _userId = currentUserService.GetUserId();
        public async Task<DefaultResponse> Handle(UpdateDocumentNameCommand request, CancellationToken cancellationToken)
        {
            return await UpdateFileNameHandle(request, cancellationToken);
        }

        private async Task<DefaultResponse> UpdateFileNameHandle(UpdateDocumentNameCommand request, CancellationToken cancellationToken)
        {
            long? id = EncryptDecryptHelper.Decrypt(request.DocumentId);

            if (id == null)
                return DefaultResponse.Failure("DocumentIsNotFound!");

            var doc = await context.UserDocuments.FindAsync(id,cancellationToken);

            if (doc == null)
                return DefaultResponse.Failure("DocumentIsNotFound!");

            doc.FileName = request.FileName;
            doc.DmlDate = DateTime.UtcNow;
            doc.DmlUserId = _userId;
            doc.DmlType = DmlTypeModel.Update;

            await context.UserDocumentLogs.AddAsync(UserDocument.AddLog(doc), cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }
    }
}
