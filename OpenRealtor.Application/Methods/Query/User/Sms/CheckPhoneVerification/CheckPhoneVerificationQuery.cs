using MediatR;
using Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Methods.Query.User.Sms.CheckPhoneVerification
{
    public class CheckPhoneVerificationQuery : IRequest<DefaultResponse<bool>>
    {
    }
}
