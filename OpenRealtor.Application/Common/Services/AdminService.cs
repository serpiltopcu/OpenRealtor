using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto.UserModels;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Common.Services
{
    public  class AdminService(ICurrentUserService currentUserService, IOpenRealtorContext context): IAdminService
    {
        public  bool IsAdmin()
        {
            return context.Users.Any(a=>a.Id == currentUserService.GetUserId() && a.IsActive && a.RoleTypeKey == UserRoleTypeKeyModel.Admin);
        }
    }
}
