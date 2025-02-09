using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OpenRealtor.Domain.Interfaces;

namespace OpenRealtor.Persistence.Services;

public class IOpenRealtorContextFactory(IHelperService helperService) : DesignTimeDbContextFactoryBase<OpenRealtorContext>
{
    protected override OpenRealtorContext CreateNewInstance(DbContextOptions<OpenRealtorContext> options)
    {
        return new OpenRealtorContext(options, helperService);
    }
}
