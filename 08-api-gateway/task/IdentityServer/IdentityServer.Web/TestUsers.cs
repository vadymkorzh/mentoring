using System.Security.Claims;
using Duende.IdentityServer.Test;

namespace IdentityServer.Web;

public static class TestUsers
{
    public static List<TestUser> Users =>
    [
        new TestUser
        {
            SubjectId = "1",
            Username = "admin",
            Password = "Admin123!",
            Claims =
            [
                new Claim("name", "Alice Admin"),
                new Claim("role", Roles.Admin),
                .. Permissions.ByRole[Roles.Admin]
                .Select(permission => new Claim("permission", permission)),
            ],
        },
        new TestUser
        {
            SubjectId = "2",
            Username = "customer",
            Password = "Customer123!",
            Claims =
            [
                new Claim("name", "Bob Customer"),
                new Claim("role", Roles.StoreCustomer),
                .. Permissions.ByRole[Roles.StoreCustomer]
                .Select(permission => new Claim("permission", permission)),
            ],
        },
    ];
}
