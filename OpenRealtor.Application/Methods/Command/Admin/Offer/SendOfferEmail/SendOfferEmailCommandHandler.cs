using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Application.Common.Services;
using OpenRealtor.Application.Methods.Command.Admin.Offer.UpdateOfferStatus;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Helper;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Admin.Offer.SendOfferEmail
{
    public class SendOfferEmailCommandHandler(IOpenRealtorContext context, IAdminService adminService, IOfferService offerService) : IRequestHandler<SendOfferEmailCommand, DefaultResponse>
    {
        public async Task<DefaultResponse> Handle(SendOfferEmailCommand request, CancellationToken cancellationToken)
        {
            return await SendOfferEmail(request, cancellationToken);
        }

        private async Task<DefaultResponse> SendOfferEmail(SendOfferEmailCommand request, CancellationToken cancellationToken)
        {
            if (!adminService.IsAdmin())
                return DefaultResponse.Failure("YouAreNotAdmin");

            var offer = await context.Offers
                .Include(a => a.Buyer)
                .Include(a => a.CoBuyer)
                .Include(a => a.Documents)
                .ThenInclude(a => a.Document)
                .FirstOrDefaultAsync(a => a.Id == request.OfferId, cancellationToken);

            if (offer == null) return DefaultResponse.Failure("OfferIsNotFound");

            await offerService.AddPdfMail(new Common.Dto.SendMailQueryModel()
            {
                Buyer = new Common.Dto.SendMailInfoQueryModel()
                {
                    Email = offer.Buyer.Email,
                    Name = $"{offer.Buyer.FirstName} {offer.Buyer.LastName}"
                },
                CoBuyer = new Common.Dto.SendMailInfoQueryModel()
                {
                    Email = offer.CoBuyer?.Email,
                    Name = $"{offer.CoBuyer?.FirstName} {offer.CoBuyer?.LastName}"
                },
                EmailType = request.TypeKey,
                Pdf = GetPdfByMailType(request.TypeKey, offer),
                OfferId = EncryptDecryptHelper.Encrypt(request.OfferId),
                Date = offer.DmlDate ?? offer.CreatedDate,
                Address = offer.PropertyAddress,
                AttachmentName = offerService.CreateAttachmentName(offer.Buyer.FirstName, offer.Buyer.LastName, offer.PropertyAddress)
            }, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return DefaultResponse.Successful();
        }

        private byte[] GetPdfByMailType(string type, Domain.Entities.Offers.Offer offer)
        {
            switch (type)
            {
                case EmailTypeModel.CompletedPdfSender:
                    return offer.Documents.FirstOrDefault(a => a.IsActive && a.TypeKey == DocumentTypeKeyModel.CoBuyerPdfDocument)?.Document?.File;
                default:
                    return offer.Documents.FirstOrDefault(a => a.IsActive && a.TypeKey == DocumentTypeKeyModel.CoBuyerPdfDocument)?.Document?.File;
            }

        }

    }
}
