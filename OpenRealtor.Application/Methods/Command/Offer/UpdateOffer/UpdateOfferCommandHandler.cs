using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Dto;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.OfferModel;
using Shared.Helper;
using Shared.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Command.Offer.UpdateOffer
{
    public class UpdateOfferCommandHandler(
        IOpenRealtorContext context,
        ICurrentUserService currentUserService,
        IOfferService offerService
    ) : IRequestHandler<UpsertOfferCommand, DefaultResponse>
    {
        private readonly long _userId = currentUserService.GetUserId();

        public async Task<DefaultResponse> Handle(UpsertOfferCommand request, CancellationToken ct)
        {
            return await UpdateOfferHandle(request, ct);
        }

        private async Task<DefaultResponse> UpdateOfferHandle(UpsertOfferCommand request, CancellationToken ct)
        {
            // 0) Id kontrolü
            var offerId = EncryptDecryptHelper.Decrypt(request.Id);
            if (offerId is null)
                return DefaultResponse.Failure("Invalid offer id.");

            // 1) Tek transaction ve tek commit
            await using var tx = await context.Database.BeginTransactionAsync(ct);

            // 2) Tek seferde gerekli navigation'lar dahil
            var offer = await context.Offers
                .Include(a => a.Buyer)
                .Include(a => a.CoBuyer)
                .Include(a => a.Contingencies)
                .Include(a => a.EscalationClause)
                .Include(a => a.Documents)
                .FirstOrDefaultAsync(a => a.Id == offerId.Value, ct);

            if (offer == null)
                return DefaultResponse.Failure("Offer not found");

            // 3) Ortak güncellemeler (null-safe)
            await offerService.UpdateOffer(offer, request, ct);

            if (request.ContingencyData != null)
                await offerService.UpdateContingency(offer, request, ct);

            if (request.EscalationClause != null)
                await offerService.UpdateEscalationClause(offer, request, ct);

            if (request.Buyer != null)
            {
                await offerService.UpdateBuyer(offer, request, ct);
                await UpdateUserInfo(request.Buyer, ct); // mevcut kullanıcının profilini senkronla
            }

            if (request.CoBuyer != null)
                await offerService.UpdateCoBuyer(offer, request, ct);

            await offerService.UpdateDocument(offer, request, ct);

            if (request.PdfAttachment != null && request.PdfAttachment.Length > 0)
                await offerService.UpdatePdfAttachment(request.PdfAttachment, offerId.Value, ct);

            // 4) Persist
            await context.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            // 5) Yan etkiler (commit sonrası e-posta)
            try
            {
                if (request.PdfAttachment != null && request.PdfAttachment.Length > 0)
                {
                    // Buyer'a PDF (sender)
                    if (offer.Buyer != null)
                    {
                        await offerService.AddPdfMail(new Common.Dto.SendMailQueryModel
                        {
                            Buyer = new Common.Dto.SendMailInfoQueryModel
                            {
                                Name = $"{offer.Buyer.FirstName} {offer.Buyer.LastName}",
                                Email = offer.Buyer.Email
                            },
                            Pdf = request.PdfAttachment,
                            EmailType = EmailTypeModel.PdfSender,
                            Date = DateTime.UtcNow
                        }, ct);
                    }

                    // Co-buyer imza gerekliyse (WillBuyWithSomeoneElse true ise)
                    if (request.Buyer?.WillBuyWithSomeoneElse == true && request.CoBuyer != null)
                    {
                        await offerService.AddPdfMail(new Common.Dto.SendMailQueryModel
                        {
                            CoBuyer = new Common.Dto.SendMailInfoQueryModel
                            {
                                Name = $"{request.CoBuyer.FirstName} {request.CoBuyer.LastName}",
                                Email = request.CoBuyer.Email
                            },
                            Pdf = request.PdfAttachment,
                            EmailType = EmailTypeModel.PdfCoBuyerNeedSign,
                            OfferId = EncryptDecryptHelper.Encrypt(offerId.Value),
                            Date = DateTime.UtcNow
                        }, ct);
                    }

                    // İç kopya/receive
                    if (offer.Buyer != null)
                    {
                        await offerService.AddPdfMail(new Common.Dto.SendMailQueryModel
                        {
                            Buyer = new Common.Dto.SendMailInfoQueryModel
                            {
                                Name = $"{offer.Buyer.FirstName} {offer.Buyer.LastName}"
                            },
                            Pdf = request.PdfAttachment,
                            EmailType = EmailTypeModel.PdfReceive,
                            Date = DateTime.UtcNow
                        }, ct);
                    }
                }
            }
            catch
            {
                // Opsiyonel: logla. DB commit tamam — e-posta hatası akışı bozmasın.
            }

            return DefaultResponse.Successful();
        }

        private async Task<DefaultResponse> UpdateUserInfo(UpdateOfferBuyerModel info, CancellationToken ct)
        {
            var user = await context.Users.FirstAsync(a => a.Id == currentUserService.GetUserId(), ct);
            user.Address = info.Address;
            user.Name = info.FirstName;
            user.LastName = info.LastName;
            return DefaultResponse.Successful();
        }
    }
}
