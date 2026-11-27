using System;
using System.Collections.Generic;

namespace Eboro_api.Shared.BaseModels;

public partial class RolePermission
{
    public int IdRolPermissions { get; set; }

    public int IdUserRol { get; set; }

    public int IdPermission { get; set; }

    public short State { get; set; }

    public virtual Permission IdPermissionNavigation { get; set; } = null!;

    public virtual UserRole IdUserRolNavigation { get; set; } = null!;
}
