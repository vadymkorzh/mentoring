namespace IdentityServer.Web;

public static class Roles
{
    public const string Manager = "Manager";
    public const string StoreCustomer = "Store customer";
}

public static class Permissions
{
    public const string Read = "Read";
    public const string Create = "Create";
    public const string Update = "Update";
    public const string Delete = "Delete";

    public static readonly IReadOnlyDictionary<string, string[]> ByRole = new Dictionary<string, string[]>
    {
        [Roles.Manager] = [Read, Create, Update, Delete],
        [Roles.StoreCustomer] = [Read],
    };
}
