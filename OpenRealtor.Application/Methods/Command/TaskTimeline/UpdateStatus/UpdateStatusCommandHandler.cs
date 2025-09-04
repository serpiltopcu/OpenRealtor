using MediatR;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Helper;
using Shared.Interfaces;

namespace OpenRealtor.Application.Methods.Command.TaskTimeline.UpdateStatus
{
    public class UpdateStatusCommandHandler(IOpenRealtorContext context, ICurrentUserService currentUserService) : IRequestHandler<UpdateStatusCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(UpdateStatusCommand request, CancellationToken cancellationToken)
        {
            return await UpdateStatus(request, cancellationToken);
        }

        private async Task<DefaultResponse> UpdateStatus(UpdateStatusCommand request, CancellationToken cancellationToken)
        {
            var id = EncryptDecryptHelper.Decrypt(request.Id);
            if (id == null)
                return DefaultResponse.Failure("TaskIsNotFound");

            var task = await context.OfferContingencyDetails.FindAsync([id], cancellationToken: cancellationToken);

            if (task == null) return DefaultResponse.Failure("TaskIsNotFound");

            task.StatusKey = request.StatusKey;
            task.DmlDate = DateTime.UtcNow;
            task.DmlType = DmlTypeModel.Update;
            task.DmlUserId = currentUserService.GetUserId();

            await context.OfferContingencyDetailLogs.AddAsync(Domain.Entities.Offers.OfferContingencyDetail.AddLog(task), cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }
    }
}
