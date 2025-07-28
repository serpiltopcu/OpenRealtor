namespace Shared.Dto.General
{
    public class TokenDto
    {
        public string Token { get; set; }
        public string TokenCode { get; set; }
        public DateTime TokenExpiration { get; set; }
    }
}
