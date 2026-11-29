using Assignment2.SoftDeleteMultiTenant.Services.Interfaces;

namespace Assignment2.SoftDeleteMultiTenant.Services;

public class TenantProvider : ITenantProvider
{
    public int GetTenantId()
    {
        return 1;
    }
}