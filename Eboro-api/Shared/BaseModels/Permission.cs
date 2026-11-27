using System;
using System.Collections.Generic;

namespace Eboro_api.Shared.BaseModels;

public partial class Permission
{
    public int IdPermission { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
