using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Dto;
using Shared.Dto.General;

namespace Shared.Interfaces
{
    internal interface IStreamRequestService
    {
      Task<DefaultResponse> POST(StreamRequestModel arg, CancellationToken cancellationToken, bool isAdt = false);
        Task<DefaultResponse> DELETE(StreamRequestModel arg, CancellationToken cancellationToken);
        Task<string> GET(StreamRequestModel arg, CancellationToken cancellationToken);
        Task<bool> POSTWithoutToken(StreamRequestModel arg, CancellationToken cancellationToken);
        Task<bool> PUT(StreamRequestModel arg);
        Task<DefaultResponse> AddLog(AddLogInfoRequestModel arg, CancellationToken cancellationToken);
    }
}
