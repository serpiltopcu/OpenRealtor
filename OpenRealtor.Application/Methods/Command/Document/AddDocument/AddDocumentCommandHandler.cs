using MediatR;
using OpenRealtor.Domain.Entities.Users;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.Document.AddDocument
{
    public class AddDocumentCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<AddDocumentCommand, DefaultResponse<string>>
    {
        private readonly long _userId = currentUserService.GetUserId();
        public async Task<DefaultResponse<string>> Handle(AddDocumentCommand request, CancellationToken cancellationToken)
        {
            return await AddDocumentHandle(request, cancellationToken);
        }

        private async Task<DefaultResponse<string>> AddDocumentHandle(AddDocumentCommand request, CancellationToken cancellationToken)
        {

            if (request.File == null || request.File.Length == 0)
                return DefaultResponse<string>.Failure("");

            var newDoc = new UserDocument()
            {
                ContentType = request.ContentType,
                CreatedByUserId = _userId,
                File = request.File,
                FileName = request.FileName,
                DocumentTypeKey = request.TypeKey,
                CreatedDate = DateTime.Now,
                DmlType = DmlTypeModel.Insert,
                IsActive = true,
                UserId = _userId
            };

            await context.UserDocuments.AddAsync(newDoc, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            await context.UserDocumentLogs.AddAsync(UserDocument.AddLog(newDoc), cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse<string>.Successful(EncryptDecryptHelper.Encrypt(newDoc.Id));
        }
    }
}
