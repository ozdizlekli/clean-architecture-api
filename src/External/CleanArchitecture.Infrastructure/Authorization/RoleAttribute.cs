using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.Infrastructure.Authorization;

public class RoleAttribute : TypeFilterAttribute
{
    public RoleAttribute(string role) : base(typeof(RoleFilterAttribute))
    {
        Arguments = new object[] { role };
    }
}
