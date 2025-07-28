namespace Shared.Dto
{
    public class CustomTokenOption
    {
        public List<String> Audience { get; set; }
        public string Issuer { get; set; }

        public int TokenExpiration { get; set; }

        public string SecurityKey { get; set; }
    }
}
