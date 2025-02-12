using Shared.Dto;
using Shared.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Common.Interfaces
{
    public interface ITokenService
    {
        TokenDto CreateToken(string userId, string name);
        bool ValidateToken(string token, CustomTokenOption tokenOption);
        void CreateUserTokenLog(long userId, TokenDto tokenDto);
    }
}
