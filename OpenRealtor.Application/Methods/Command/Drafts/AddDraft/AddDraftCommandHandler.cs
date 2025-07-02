using MediatR;
using Microsoft.EntityFrameworkCore;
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

namespace OpenRealtor.Application.Methods.Command.Drafts.AddDraft
{
    public class AddDraftCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<AddDraftCommand, DefaultResponse<string>>
    {
        private long _userId = currentUserService.GetUserId();
        public async Task<DefaultResponse<string>> Handle(AddDraftCommand request, CancellationToken cancellationToken)
        {
            return await AddDraftHandle(request, cancellationToken);
        }

        private async Task<DefaultResponse<string>> AddDraftHandle(AddDraftCommand request, CancellationToken cancellationToken)
        {
            if (request.DraftId == null)
            {
                var data = new Domain.Entities.Offers.Draft()
                {
                    UserId = _userId != 0 ? _userId : null,
                    CurrentStep = request.CurrentStep,
                    JsonData = request.JsonData,
                    IsActive = true,
                    DmlUserId = _userId,
                    DmlDate = DateTime.UtcNow,
                    DmlType = DmlTypeModel.Insert
                };
                await context.Drafts.AddAsync(data, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
                request.DraftId = EncryptDecryptHelper.Encrypt(data.Id);
            }
            else
            {
                var id = EncryptDecryptHelper.Decrypt(request.DraftId);
                var data = await context.Drafts.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
                if (data != null)
                {
                    data.DmlDate = DateTime.UtcNow;
                    data.CurrentStep = request.CurrentStep;
                    data.JsonData = request.JsonData;
                    data.UserId = _userId != 0 ? _userId : null;
                    data.DmlType = DmlTypeModel.Update;
                }
            }
            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse<string>.Successful(request.DraftId);
        }
    }
}
