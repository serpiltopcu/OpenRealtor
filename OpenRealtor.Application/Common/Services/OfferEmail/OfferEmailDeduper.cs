using Microsoft.EntityFrameworkCore;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Common.Services.OfferEmail
{
    public class OfferEmailDeduper(IOpenRealtorContext context) : IOfferEmailDeduper
    {
        public async Task<bool> AlreadySent(string key, CancellationToken ct)
            => await context.EmailHistories.AnyAsync(a => a.UniqueKey == key, ct);

        public async Task MarkSent(string key, CancellationToken ct)
        {
            await context.EmailHistories.AddAsync(new Domain.Entities.Users.EmailHistory
            {
                SentDate = DateTime.Now,
                UniqueKey = key
            }, ct);
            await context.SaveChangesAsync(ct);
        }
    }
}
