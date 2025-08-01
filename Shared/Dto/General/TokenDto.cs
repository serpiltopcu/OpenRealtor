namespace Shared.Dto.General
{
    public class TokenDto
    {
        public string Token { get; set; }
        public DateTime TokenExpiration { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiration { get; set; }
        public string TokenCode { get; set; }
    }
}
