// This program will attemp to model a real world permission system.
// Austen Hernandez
// 7.1.26
public class Program
{
    public static void Main()
    {
        Permissions normalUser = Permissions.Read | Permissions.Write;
        Permissions adminUser = 
            Permissions.Read | 
            Permissions.Write | 
            Permissions.Delete |
            Permissions.Publish |
            Permissions.Admin;
        Console.WriteLine($"Admin permssions: {adminUser}");
        Console.WriteLine($"Normal user permissions: {normalUser}");
        Console.WriteLine("");

        CheckPermission(normalUser, Permissions.Delete);

        CheckPermission(adminUser, Permissions.Publish);

        CheckPermission(normalUser, Permissions.Read);

        DeletePermission(ref adminUser, Permissions.Admin);

        DeletePermission(ref normalUser, Permissions.Write);

        AddPermission(ref normalUser, Permissions.Delete);

        CheckPermission(normalUser, Permissions.Write);

        CheckPermission(normalUser, Permissions.Delete);

    }

    // Checks for admin or user then displays whether the admin or user has permission
    public static void CheckPermission(Permissions userPermissions, Permissions requiredPermissions)
    {
        if ((int)userPermissions >= 16)
        {
            Console.WriteLine($"Checking admin permissions...");
            if ((userPermissions & requiredPermissions) == requiredPermissions)
            {
                Console.WriteLine($"Admin has access to '{requiredPermissions}'.");
                Console.WriteLine("");
            }
            else
            {
                Console.WriteLine($"Access denied for '{requiredPermissions}'.");
                Console.WriteLine("");
            }
        }
        else if ((int)userPermissions < 16)
        {
            Console.WriteLine($"Checking user permissions...");
            if ((userPermissions & requiredPermissions) == requiredPermissions)
            {
                Console.WriteLine($"User has access to '{requiredPermissions}'.");
            }
            else
            {
                Console.WriteLine($"Access denied for '{requiredPermissions}'.");
                Console.WriteLine("");
            }
        }

    }

    // Checks for admin or user, lets user delete any permission, admin cannot delete admin permissions.
    public static void DeletePermission(ref Permissions userPermissions, Permissions deletePermission)
    {
        if ((int)userPermissions >= 16)
        {
            if (deletePermission == Permissions.Admin)
            {
                Console.WriteLine("Admin can't remove admin permissions.");
                Console.WriteLine("");
            }
            else
            {
                userPermissions = ~userPermissions & deletePermission;
                Console.WriteLine($"'{deletePermission}' removed from admin permissions.");
                Console.WriteLine("");
            }
        }
        else if ((int)userPermissions < 16)
        {
            userPermissions = ~userPermissions & deletePermission;
            Console.WriteLine($"'{deletePermission}' removed from user permissions.");
            Console.WriteLine("");
        }
    }

    // Checks for admin or user, allows admin to add any permission but the user cannot add admin permission.
    public static void AddPermission(ref Permissions userPermissions, Permissions addPermission)
    {
        if((int)userPermissions >= 16)
        {
            userPermissions = userPermissions | addPermission;
            Console.WriteLine($"Added '{addPermission}' to admin.");
        }
        else if ((int)userPermissions < 16)
        {
            if (addPermission == Permissions.Admin)
            {
                Console.WriteLine("Normal users cant have admin permissions.");
                Console.WriteLine("");
            }
            else
            {
                userPermissions |= addPermission; // Same As: userPermissions = userPermissions | addPermission;
                Console.WriteLine($"Added '{addPermission}' to user.");
                
            }
        }
    }
}



[Flags]
public enum Permissions
{
    None = 0,
    Read = 1,
    Write = 2,
    Delete = 4,
    Publish = 8,
    Admin = 16
}