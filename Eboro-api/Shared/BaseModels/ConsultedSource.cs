using System;
using System.Collections.Generic;

namespace Eboro_api.Shared.BaseModels;

public partial class ConsultedSource
{
    public int ConsultedSourceId { get; set; }

    public string Source { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<Questions> Questions { get; set; } = new List<Questions>();
}

