using System;
using System.Collections.Generic;

namespace Eboro_api.Shared.BaseModels;

public partial class Role
{
    public int RolId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
