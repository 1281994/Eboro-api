using System;
using System.Collections.Generic;

namespace Eboro_api.Shared.BaseModels;

public partial class UserDevice
{
    public int IdDevice { get; set; }

    public int UserId { get; set; }

    public string DeviceId { get; set; } = null!;

    public string MobileToken { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime LastUpdated { get; set; }

    public virtual User User { get; set; } = null!;
}
