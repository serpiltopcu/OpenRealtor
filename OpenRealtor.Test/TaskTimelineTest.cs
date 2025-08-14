using MediatR;
using Microsoft.Extensions.DependencyInjection;
using OpenRealtor.Application.Methods.Command.Contact.AddContactRequest;
using OpenRealtor.Application.Methods.Command.TaskTimeline.UpdateStatus;
using OpenRealtor.Application.Methods.Query.TaskTimeline.GetList;
using Shared.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Test
{
    [Collection("TaskTimelineTest")]
    public class TaskTimelineTest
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
        public async Task UpdateStatus_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new UpdateStatusCommand
            {
                Id = EncryptDecryptHelper.Encrypt(1),
                 StatusKey = "test"
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }
    }
}
