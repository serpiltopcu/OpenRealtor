using MediatR;
using Microsoft.Extensions.DependencyInjection;
using OpenRealtor.Application.Methods.Command.Contact.AddContactRequest;
using OpenRealtor.Application.Methods.Command.Users.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Test
{
    [Collection("ContactUsTest")]
    public class ContactUsTest
    {
        [Fact]
        public async Task ContactUs_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new AddContactRequestCommand
            {
                Email = "serpiltopcuu@gmail.com",
                 Message= "Message",
                  Name  = "Test Name",
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }
    }
}
