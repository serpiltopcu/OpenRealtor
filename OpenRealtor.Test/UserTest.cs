using MediatR;
using Microsoft.Extensions.DependencyInjection;
using OpenRealtor.Application.Methods.Command.Users.Email.SendConfirmEmail;
using OpenRealtor.Application.Methods.Command.Users.Login;
using OpenRealtor.Application.Methods.Command.Users.Password.ForgotPassword;
using OpenRealtor.Application.Methods.Command.Users.Register;
using OpenRealtor.Application.Methods.Command.Users.SocialMedia.LoginWithProvider;
using OpenRealtor.Application.Methods.Command.Users.UpdateProfile;
using OpenRealtor.Application.Methods.Query.User.GetProfile;

namespace OpenRealtor.Test
{
    [Collection("UserTest")]
    public class UserTest
    {
        [Fact]
        public async Task Login_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new LoginCommand
            {
                Email = "serpiltopcuu@gmail.com",
                Password = "232"
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task Register_Should_Fail_When_Email_Exists()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new RegisterCommand
            {
                Email = "serpiltopcuu@gmail.com",
                Password = "232",
                Name = "test",
                PhoneNumber = "1234567890"
            };

            var result = await mediator.Send(dto);

            Assert.False(result.Success);
        }

        //[Fact]
        //public async Task Register_Should_success()
        //{
        //    using var scope = Testing.Provider.CreateScope();
        //    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        //    var dto = new RegisterCommand
        //    {
        //        Email = "test12@gmail.com",
        //        Password = "232",
        //        Name = "test",
        //        PhoneNumber = "1234567890"
        //    };

        //    var result = await mediator.Send(dto);

        //    Assert.True(result.Success);
        //}


        [Fact]
        public async Task GetProfile_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new GetProfileQuery();

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task UpdateProfile_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new UpdateProfileCommand()
            {
                PhoneNumber = "333222333",
                Address = "test adress",
                Email = "test10@mail.com",
                FirstName = "first",
                LastName = "last"
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task SendConfirmEmail_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new SendConfirmEmailCommand()
            {
                Email = "test10@mail.com"
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task LoginWithProvider_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new LoginWithProviderCommand()
            {
                 Code = "test10@mail.com",
                  Type ="Facebook"
            };

            var result = await mediator.Send(dto);

            Assert.False(result.Success);
        }


        [Fact]
        public async Task ForgotPassword_email_Should_false()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new ForgotPasswordCommand()
            {
                Type = "email",
                Email = "test@mail.com"
            };

            var result = await mediator.Send(dto);

            Assert.False(result.Success);
        }

        [Fact]
        public async Task ForgotPassword_email_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new ForgotPasswordCommand()
            {
                Type = "email",
                Email = "serpiltopcuu@gmail.com"
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task ForgotPassword_phone_Should_false()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new ForgotPasswordCommand()
            {
                Type = "phone",
                PhoneNumber = "123123123123"
            };

            var result = await mediator.Send(dto);

            Assert.False(result.Success);
        }

        [Fact]
        public async Task ForgotPassword_phone_Should_success()
        {
            using var scope = Testing.Provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var dto = new ForgotPasswordCommand()
            {
                Type = "phone",
                Email = "905312875361"
            };

            var result = await mediator.Send(dto);

            Assert.True(result.Success);
        }
    }
}