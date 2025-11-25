using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenRealtor.Application.Common.Dto.OfferMail.Rules;
using OpenRealtor.Application.Common.Interfaces;
using OpenRealtor.Domain.Interfaces;
using Shared.Dto.OfferModel;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRealtor.Application.Common.Services.OfferEmail
{
    public class OfferEmailBackgroundService(IServiceScopeFactory scopeFactory) : BackgroundService
    {
        private readonly OfferEmailRuleEngine _engine = new();

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var nowUtc = DateTime.UtcNow;

                // her gün 01:00 UTC'de çalıştır (istersen farklı zaman)
                if (nowUtc.Hour ==10 )
                {
                    using var scope = scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<IOpenRealtorContext>();
                    var sender = scope.ServiceProvider.GetRequiredService<IMailService>();
                    var deduper = scope.ServiceProvider.GetRequiredService<IOfferEmailDeduper>();

                    var offers = await db.Offers
                        .Include(a=>a.Buyer)
                        .Include(a=>a.Contingencies)
                        .ThenInclude(a=>a.OfferContingencyDetails)
                        .Where(o => o.AcceptedDate != null && o.StatusKey == OfferStatusKeyModel.Accepted)  
                        .ToListAsync(stoppingToken);

                    var messages = _engine.Evaluate(offers, nowUtc);

                    foreach (var msg in messages)
                    {
                        //if (await deduper.AlreadySent(msg.UniqueKey, stoppingToken))
                        //    continue;

                        await sender.SendMail([msg.To], msg.Subject, msg.HtmlBody);
                       // await deduper.MarkSent(msg.UniqueKey, stoppingToken);
                    }
                }

                await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
            }
        }
    }

}
