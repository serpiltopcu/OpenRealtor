using MediatR;
using Microsoft.Extensions.DependencyInjection;
using OpenRealtor.Application.Methods.Command.Contact.AddContactRequest;
using OpenRealtor.Application.Methods.Command.Document.AddDocument;
using OpenRealtor.Application.Methods.Command.Document.DeleteDocument;
using OpenRealtor.Application.Methods.Command.Document.UpdateDocumentName;
using OpenRealtor.Application.Methods.Query.Documents.GetList;
using Shared.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Test
{
    [Collection("DocumentTest")]
    public class DocumentTest
    {
        [Fact]
        public async Task GetList_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new GetListQuery
            {
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task Add_Should_fail()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new AddDocumentCommand
            { 
                ContentType = "test",
             FileName = "test",
              TypeKey ="test",
               File = null
            };

            var result = await mediator.Send(dto);

            Assert.False(result.Success);
        }

        [Fact]
        public async Task Add_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new AddDocumentCommand
            {
                ContentType = "text/plain",
                FileName = "test.txt",
                TypeKey = "test",
                File = System.Text.Encoding.UTF8.GetBytes("Bu bir test dosyası içeriğidir.")
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }


        [Fact]
        public async Task UpdateDocumentName_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new UpdateDocumentNameCommand
            {
               
                FileName = "test.txt",
                 DocumentId = EncryptDecryptHelper.Encrypt(1)
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task DeleteDocument_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new DeleteDocumentCommand
            {
                Id = EncryptDecryptHelper.Encrypt(1)
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }
    }
}
