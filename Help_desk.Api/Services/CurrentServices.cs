namespace Help_desk.Api.Services;

public class CurrentUser(IHttpContextAccessor accessor)
{
    public int UserId => Read("sub");
    public int TenantId => Read("tenantId");
    public bool IsEmployee => accessor.HttpContext?.User.IsInRole("Employee") ?? false;

    private int Read(string claim) =>
        int.TryParse(accessor.HttpContext?.User.FindFirst(claim)?.Value, out var id) ? id : 0;
}