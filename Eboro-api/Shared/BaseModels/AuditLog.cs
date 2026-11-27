using System;
using System.Collections.Generic;

namespace Eboro_api.Shared.BaseModels;

public partial class AuditLog
{
    public int AuditId { get; set; }

    public int UserId { get; set; }

    public string Action { get; set; } = null!;

    public string TbEntity { get; set; } = null!;

    public int EntityId { get; set; }

    public string PreviousData { get; set; } = null!;

    public string NewData { get; set; } = null!;

    public DateTime CreateAt { get; set; }

    public virtual User User { get; set; } = null!;
}
