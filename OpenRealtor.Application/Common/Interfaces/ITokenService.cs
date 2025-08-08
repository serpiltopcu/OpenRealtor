using Shared.Dto;
using Shared.Dto.General;
using Shared.Dto.UserModels;

namespace OpenRealtor.Application.Common.Interfaces
{
    public interface ITokenService
    {
        TokenDto CreateToken(string userId, string name, string roleType= UserRoleTypeKeyModel.Customer);
        bool ValidateToken(string token, CustomTokenOption tokenOption);
        void CreateUserTokenLog(long userId, TokenDto tokenDto);
    }
}
