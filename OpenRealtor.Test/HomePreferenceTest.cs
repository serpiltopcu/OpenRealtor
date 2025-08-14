using MediatR;
using Microsoft.Extensions.DependencyInjection;
using OpenRealtor.Application.Methods.Command.HomePreference.AddHomePreference;
using OpenRealtor.Application.Methods.Command.HomePreference.DeleteHomePreference;
using OpenRealtor.Application.Methods.Command.Users.Login;
using OpenRealtor.Application.Methods.Query.HomePreference.GetList;
using Shared.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Test
{
    [Collection("HomePreferenceTest")]
    public class HomePreferenceTest
    {
        [Fact]
        public async Task AddHomePreference_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new AddHomePreferenceCommand
            {
                Email = "serpiltopcuu@gmail.com",
                BathroomCountKey = "1",
                BedroomCountKey = "1",
                BuyingTimeframeKey = "1",
                HomeTypeKeys = ["1"],
                IsProvidedRegister = true,
                MaxPrice = 1000,
                MinPrice = 1000,
                MustToHaveKeys = ["1"],
                Name = "Test",
                NiceToHaveKeys = ["1"],
                NewMustOptions = ["2"],
                PhoneNumber = "1234567890",
                WantToLiveInKeys = ["1"],
                ReferralSourceKey = "1",
                ReferralSourceOther = "test"
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task DeleteHomePreference_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new DeleteHomePreferenceCommand
            {
                Id = EncryptDecryptHelper.Encrypt(1)
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }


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

    }
}
