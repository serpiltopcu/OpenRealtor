using MediatR;
using Microsoft.Extensions.DependencyInjection;
using OpenRealtor.Application.Methods.Command.Contact.AddContactRequest;
using OpenRealtor.Application.Methods.Command.Offer.AddOffer;
using OpenRealtor.Application.Methods.Command.Offer.AddPreparation;
using OpenRealtor.Application.Methods.Command.Offer.DeleteOffer;
using OpenRealtor.Application.Methods.Command.Users.AddRating;
using OpenRealtor.Application.Methods.Query.Offer.CheckHasOfferPreparation;
using OpenRealtor.Application.Methods.Query.Offer.GetDetail;
using OpenRealtor.Application.Methods.Query.Offer.GetList;
using OpenRealtor.Application.Methods.Query.Offer.GetPdfDocumentByOfferId;
using Shared.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Test
{
    [Collection("OfferTest")]
    public class OfferTest
    {
        [Fact]
        public async Task GetList_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new GetListQuery
            {
                Skip = 0,
                Take = 10
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task GetDetail_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new GetDetailQuery
            {
                Id = EncryptDecryptHelper.Encrypt(1)
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task CheckHasOfferPreparation_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new CheckHasOfferPreparationQuery
            {

            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }


        [Fact]
        public async Task AddPreparation_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new AddPreparationCommand
            {

            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task AddOffer_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new AddOfferCommand
            {
                AdditionalDeposit = 1000,
                ClosingDate = DateTime.Now.ToString(),
                ClosingTime = "17:00",
                DownPayment = 1000,
                InitialDeposit = 1000,
                OfferValidityDate = DateTime.Now.ToString(),
                OfferValidityTime = "17:00",
                PayOptionTypeKey = "1",
                PropertyAddress = "test adres",
                PSSignDate = DateTime.Now.ToString(),
                PurchasePrice = 1000,
                PropertyUsingTypeKey = "1",
                EscalationClause = new Application.Common.Dto.UpdateOfferEscalationClauseModel()
                {
                    IncrementAmount = 1000,
                    IsSelect = true,
                    MaximumOfferPrice = 1000,
                },
                Buyer = new Application.Common.Dto.UpdateOfferBuyerModel()
                {
                    Address = "test",
                    Email = "test@mail.com",
                    FirstName = "test",
                    LastName = "test",
                    PhoneNumber = "1112223344",
                    WillBuyWithSomeoneElse = true
                },
                CoBuyer = new Application.Common.Dto.UpdateOfferCoBuyerModel()
                {
                    Address = "cobuyer test",
                    Email = "cobuyer@mail.com",
                    FirstName = "cobuyer",
                    LastName = "co last",
                    PhoneNumber = "00000000",
                    IsSameAddressWithBuyer = true,
                },
                PreApprovalDocuments = new List<Application.Common.Dto.UpsertUserDocumentModel>() { new Application.Common.Dto.UpsertUserDocumentModel() { Id =  EncryptDecryptHelper.Encrypt(1),
                                 DocumentId =  EncryptDecryptHelper.Encrypt(1)
                                 } },
                ContingencyData = new Application.Common.Dto.UpdateOfferContingencyModel()
                {
                    Mortgage = new Application.Common.Dto.UpdateOfferContingencyInfoModel()
                    {
                        IsSelect = true,
                        FromDate = DateTime.Now.ToString(),
                        ToDate = DateTime.Now.ToString(),
                    },
                    Inspection = new Application.Common.Dto.UpdateOfferInspectionContingency()
                    {
                        IsSelect = false,
                    },
                    LeadPaint = new Application.Common.Dto.UpdateOfferLeadPaintContingency() { IsSelect = false, },
                    OtherContingency = new Application.Common.Dto.UpdateOfferOtherContingency() { IsSelect = false, },
                    Pest = new Application.Common.Dto.UpdateOfferContingencyInfoModel() { IsSelect = false },
                    Radon = new Application.Common.Dto.UpdateOfferContingencyInfoModel() { IsSelect = false },
                },
                PdfAttachment = System.Text.Encoding.UTF8.GetBytes("Bu bir test dosyası içeriğidir.")

            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }


        [Fact]
        public async Task DeleteOffer_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new DeleteOfferCommand
            {
                 Id = EncryptDecryptHelper.Encrypt(1)
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }


        [Fact]
        public async Task AddRating_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new AddRatingCommand
            {
                 Comment = "test comment",
                  Rating = 10
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task GetPdfDocumentByOfferId_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new GetPdfDocumentByOfferIdQuery
            {
                OfferId = EncryptDecryptHelper.Encrypt(11)
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }
    }
}
