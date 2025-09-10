namespace OpenRealtor.Application.Methods.Command.Users.Login
{
    public class LoginDto
    {
        public LoginUserInfo User { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
    public class LoginUserInfo
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string RoleType { get; set; }
    }

}
