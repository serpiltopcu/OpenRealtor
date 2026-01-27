using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Common.Interfaces
{
    public interface IOfferEmailDeduper
    {
        Task<bool> AlreadySent(string key, CancellationToken ct);
       // Task MarkSent(string key, CancellationToken ct);
    }
}
