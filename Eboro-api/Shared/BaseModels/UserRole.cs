using System;
using System.Collections.Generic;

namespace Eboro_api.Shared.BaseModels;

public partial class UserRole
{
    public int IdUserRol { get; set; }

    public int UserId { get; set; }

    public int RolId { get; set; }

    public virtual Role Rol { get; set; } = null!;

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    public virtual User User { get; set; } = null!;
}
