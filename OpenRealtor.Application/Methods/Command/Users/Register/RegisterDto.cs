namespace OpenRealtor.Application.Methods.Command.Users.Register
{
    public class RegisterDto
    {
        public RegisterUserInfo User { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
    public class RegisterUserInfo
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}
