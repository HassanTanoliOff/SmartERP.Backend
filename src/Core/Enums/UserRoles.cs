namespace Core.Enums;

public enum UserRoles
{
    Anonymous = 0,

    // Manages users, roles, settings, audit log; access to
    // all modules; can approve purchase orders.
    SuperAdmin = 1,
    Admin = 2,

    // Manages categories, products, warehouses, stock,
    // adjustments, transfers.
    InventoryManager = 3,

    // Manages suppliers; creates and edits purchase
    // orders; records goods receipts.
    PurchaseOfficer = 4,

    // Approves or rejects purchase orders
    PurchaseManager = 5,

    // Manages customers and sales orders; generates
    // invoices.
    SalesOfficer = 6,

    // Records payments; views financial reports.
    Accountant = 7,

    // Manages departments, employees, and
    // attendance.
    HrOfficer = 8,

    RegularEmployee = 9,
    Intern = 10,
    Temp = 11,
}
