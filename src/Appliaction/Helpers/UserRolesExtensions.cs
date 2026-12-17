using Core.Entities;
using Core.Enums;

namespace Application.Helpers;

public static class UserRolesExtensions
{
    public static bool IsAdmin(this UserRoles role)
    {
        return role == UserRoles.Admin;
    }

    public static bool IsOfficer(this UserRoles role)
    {
        return role == UserRoles.HrOfficer
            || role == UserRoles.PurchaseOfficer
            || role == UserRoles.SalesOfficer
            || role == UserRoles.Accountant;
    }

    public static bool IsManager(this UserRoles role)
    {
        return role == UserRoles.InventoryManager || role == UserRoles.PurchaseManager;
    }

    public static bool IsEmployee(this UserRoles role)
    {
        return role == UserRoles.RegularEmployee || role == UserRoles.Intern;
    }
}
