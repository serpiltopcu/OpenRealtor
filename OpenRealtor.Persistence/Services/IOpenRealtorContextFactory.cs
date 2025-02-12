using Microsoft.EntityFrameworkCore;

namespace OpenRealtor.Persistence.Services;

public class IOpenRealtorContextFactory : DesignTimeDbContextFactoryBase<OpenRealtorContext>
{
    protected override OpenRealtorContext CreateNewInstance(DbContextOptions<OpenRealtorContext> options)
    {
        return new OpenRealtorContext(options);
    }
}
